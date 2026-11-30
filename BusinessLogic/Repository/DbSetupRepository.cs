using Microsoft.Data.Sqlite;
using SalesInventory.BusinessLogic.Controller;
using SalesInventory.Model;

namespace SalesInventory.BusinessLogic.Repository;

/// <summary>
/// Creates the SQLite database file if needed and runs the scripts of the DB
/// project in order: Table -> View -> PostScript. SQLite creates the file on
/// first open, so unlike the SQL Server version there is no master database or
/// CREATE DATABASE step. Every script is idempotent, so this is safe on each start.
/// </summary>
public static class DbSetup
{
    private static readonly string[] Folders = { "Table", "View", "PostScript" };

    public static void EnsureDatabase(string scriptRoot)
    {
        EnsureDataFolderExists();

        using var con = Db.Open();
        foreach (var folder in Folders)
        {
            var dir = Path.Combine(scriptRoot, folder);
            if (!Directory.Exists(dir)) throw new DirectoryNotFoundException("Database script folder not found: " + dir);

            foreach (var file in Directory.GetFiles(dir, "*.sql").OrderBy(f => f, StringComparer.OrdinalIgnoreCase))
                RunScript(con, file);
        }

        SeedDefaultUsers();
    }

    /// <summary>SQLite will not create a missing directory for the database file.</summary>
    private static void EnsureDataFolderExists()
    {
        var source = new SqliteConnectionStringBuilder(Db.ConnectionString).DataSource;
        if (string.IsNullOrWhiteSpace(source)) return;
        if (source.StartsWith("file:", StringComparison.OrdinalIgnoreCase)) return;
        if (source.Equals(":memory:", StringComparison.OrdinalIgnoreCase)) return;

        var folder = Path.GetDirectoryName(source);
        if (!string.IsNullOrEmpty(folder)) Directory.CreateDirectory(folder);
    }

    private static void RunScript(SqliteConnection con, string file)
    {
        var text = File.ReadAllText(file);
        if (string.IsNullOrWhiteSpace(text)) return;

        try
        {
            // SQLite has no GO batches: the whole file runs as one command.
            using var cmd = con.CreateCommand();
            cmd.CommandText = text;
            cmd.ExecuteNonQuery();
        }
        catch (SqliteException ex)
        {
            throw new InvalidOperationException($"Script {Path.GetFileName(file)} failed: {ex.Message}", ex);
        }
    }

    /// <summary>Demo accounts so the system can be used right after the first run. Change these passwords!</summary>
    private static void SeedDefaultUsers()
    {
        if (UserRepository.Count() > 0) return;
        void Add(string user, string email, string name, string role, string pw) =>
            UserRepository.Save(new User { Username = user, Email = email, FullName = name, Role = role, IsActive = true }, PasswordHasher.Hash(pw));

        Add("admin", "admin@school.local", "System Administrator", Roles.Administrator, "Admin@1234");
        Add("manager", "manager@school.local", "Store Manager", Roles.StoreManager, "Manager@1234");
        Add("cashier", "cashier@school.local", "Cashier One", Roles.Cashier, "Cashier@1234");
        Add("inventory", "inventory@school.local", "Inventory Specialist", Roles.InventoryStaff, "Inventory@1234");
    }
}
