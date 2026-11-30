using System.Data;
using System.Globalization;
using System.Text.Json;
using Microsoft.Data.Sqlite;
using SalesInventory.Model;

namespace SalesInventory.BusinessLogic.Repository;

/// <summary>
/// Thin ADO.NET helper over SQLite.
///
/// SQLite has no stored procedures, so the "dbo.spXxx" names that repositories
/// pass to <see cref="Query(string, SqliteParameter[])"/> are resolved by
/// <see cref="Procs"/>, which holds the SQLite equivalent of each one. Call
/// sites across the repository layer are therefore unchanged from the SQL
/// Server version of this project.
/// </summary>
public static class Db
{
    private static readonly string DefaultDataSource =
        Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                      "SalesInventory", "SalesInventory.db");

    private static string _cs;

    /// <summary>
    /// Order: SALESINV_CONNSTR environment variable, then dbconfig.json next to
    /// the .exe, then a per-user database file. dbconfig.json may hold either a
    /// full connection string or a bare file path.
    /// </summary>
    public static string ConnectionString
    {
        get
        {
            if (_cs != null) return _cs;

            var env = Environment.GetEnvironmentVariable("SALESINV_CONNSTR");
            if (!string.IsNullOrWhiteSpace(env)) return _cs = env;

            var file = Path.Combine(AppContext.BaseDirectory, "dbconfig.json");
            if (File.Exists(file))
            {
                using var doc = JsonDocument.Parse(File.ReadAllText(file));
                if (doc.RootElement.TryGetProperty("ConnectionString", out var v) && !string.IsNullOrWhiteSpace(v.GetString()))
                {
                    var configured = Environment.ExpandEnvironmentVariables(v.GetString());
                    return _cs = configured.Contains('=')
                        ? configured
                        : new SqliteConnectionStringBuilder { DataSource = Resolve(configured) }.ConnectionString;
                }
            }

            var folder = Path.GetDirectoryName(DefaultDataSource);
            if (!string.IsNullOrEmpty(folder)) Directory.CreateDirectory(folder);
            return _cs = new SqliteConnectionStringBuilder { DataSource = DefaultDataSource }.ConnectionString;
        }
        set => _cs = value;
    }

    /// <summary>A configured value may be an absolute path, or a relative one anchored next to the .exe.</summary>
    private static string Resolve(string dataSource) =>
        Path.IsPathRooted(dataSource)
            ? dataSource
            : Path.Combine(AppContext.BaseDirectory, dataSource);

    /// <summary>Opens a connection with the pragmas every session needs: enforced foreign keys and a busy timeout.</summary>
    public static SqliteConnection Open()
    {
        var c = new SqliteConnection(ConnectionString);
        c.Open();
        using var cmd = c.CreateCommand();
        cmd.CommandText = "PRAGMA foreign_keys = ON; PRAGMA busy_timeout = 5000;";
        cmd.ExecuteNonQuery();
        return c;
    }

    /// <summary>
    /// Builds a parameter, normalising the two .NET types SQLite would otherwise
    /// store awkwardly: decimal is written as TEXT by Microsoft.Data.Sqlite (it
    /// must be REAL to sum and sort correctly) and DateTime needs a fixed,
    /// sortable 'yyyy-MM-dd HH:mm:ss' form so TEXT range comparisons work.
    /// </summary>
    public static SqliteParameter P(string name, object value) => new SqliteParameter(name, Normalize(value));

    /// <summary>Normalises a .NET value before it is bound; shared with <see cref="Procs"/>.</summary>
    internal static object Normalize(object value)
    {
        if (value is bool flag) return flag ? 1L : 0L;
        if (value is DateTime stamp) return stamp.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture);
        if (value is decimal money) return Math.Round((double)money, 2, MidpointRounding.AwayFromZero);
        if (value is float single) return (double)single;
        return value ?? DBNull.Value;
    }

    public static DataTable Query(string proc, params SqliteParameter[] ps) => Query(null, null, proc, ps);

    /// <summary>Runs a procedure through <see cref="Procs"/> and returns its result set (empty when the procedure returns none).</summary>
    public static DataTable Query(SqliteConnection con, SqliteTransaction tx, string proc, params SqliteParameter[] ps)
    {
        var own = con == null;
        try
        {
            if (own) con = Open();

            var args = new Dictionary<string, object>(StringComparer.OrdinalIgnoreCase);
            if (ps != null)
                foreach (var p in ps)
                    if (p != null)
                        args[p.ParameterName] = p.Value ?? DBNull.Value;

            return Procs.Run(con, tx, proc, args);
        }
        finally
        {
            if (own) con?.Dispose();
        }
    }

    /// <summary>
    /// Executes a SQLite script and returns the last result set that has columns.
    /// Microsoft.Data.Sqlite steps straight past statements that produce no rows,
    /// so "INSERT ...; SELECT ..." yields just the SELECT.
    /// </summary>
    internal static DataTable RunSql(SqliteConnection con, SqliteTransaction tx, string sql, IReadOnlyDictionary<string, object> args)
    {
        using var cmd = con.CreateCommand();
        if (tx != null) cmd.Transaction = tx;
        cmd.CommandText = sql;
        foreach (var kv in args)
            cmd.Parameters.AddWithValue(kv.Key, kv.Value);

        using var reader = cmd.ExecuteReader();

        DataTable result = null;
        do
        {
            if (reader.FieldCount == 0) continue;

            // DataTable rejects duplicate column names, which a reader happily returns.
            var dt = new DataTable();
            var used = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            for (var i = 0; i < reader.FieldCount; i++)
            {
                var name = reader.GetName(i);
                if (string.IsNullOrEmpty(name)) name = "Column" + (i + 1);
                if (!used.Add(name)) name = name + "_" + i;
                dt.Columns.Add(name, typeof(object));
            }

            while (reader.Read())
            {
                var row = dt.NewRow();
                for (var i = 0; i < dt.Columns.Count; i++)
                    row[i] = reader.IsDBNull(i) ? DBNull.Value : reader.GetValue(i);
                dt.Rows.Add(row);
            }
            result = dt;
        } while (reader.NextResult());

        return result ?? new DataTable();
    }

    /// <summary>
    /// Reads a column as <typeparamref name="T"/>. SQLite has no date or decimal
    /// types, so TEXT dates are parsed with the invariant culture and REAL money
    /// is rounded to the two decimals the original schema declared.
    /// </summary>
    public static T Val<T>(DataRow r, string col)
    {
        if (!r.Table.Columns.Contains(col)) return default;
        var v = r[col];
        if (v == null || v == DBNull.Value) return default;

        var t = Nullable.GetUnderlyingType(typeof(T)) ?? typeof(T);

        if (t == typeof(DateTime))
        {
            switch (v)
            {
                case DateTime stamp: return (T)(object)stamp;
                case string text when DateTime.TryParse(text, CultureInfo.InvariantCulture, DateTimeStyles.None, out var parsed):
                    return (T)(object)parsed;
                default: return default;
            }
        }

        if (t == typeof(bool))
        {
            switch (v)
            {
                case bool flag: return (T)(object)flag;
                case string text:
                    if (bool.TryParse(text, out var parsed)) return (T)(object)parsed;
                    if (long.TryParse(text, NumberStyles.Integer, CultureInfo.InvariantCulture, out var numeric))
                        return (T)(object)(numeric != 0);
                    return (T)(object)false;
                default:
                    return (T)(object)(Convert.ToDouble(v, CultureInfo.InvariantCulture) != 0);
            }
        }

        if (t == typeof(decimal))
        {
            // Every DECIMAL column in this schema is (*,2) money or a 2dp percentage;
            // REAL storage carries floating point noise that would otherwise show.
            var money = Convert.ToDecimal(v, CultureInfo.InvariantCulture);
            return (T)(object)Math.Round(money, 2, MidpointRounding.AwayFromZero);
        }

        return (T)Convert.ChangeType(v, t, CultureInfo.InvariantCulture);
    }
}
