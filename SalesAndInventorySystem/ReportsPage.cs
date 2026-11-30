namespace SalesInventory.UI;

/// <summary>Reports &amp; Analytics: Sales Revenue and Stock on Hand. Filters on top, chart left, results right.</summary>
public partial class ReportsPage : BasePage
{
    private readonly ReportController _ctl = new();
    private ReportResult _result;

    public override string PageTitle => "Reports & Analytics";

    public ReportsPage()
    {
        InitializeComponent();
        if (Ui.InDesigner) return;   // keep the Visual Studio designer from hitting the database

        StyleGrid(dgvReport);
        dtpFrom.Value = DateTime.Today.AddDays(-30);
        dtpTo.Value = DateTime.Today;

        cmbReport.DisplayMember = "Name";
        cmbReport.DataSource = _ctl.Available();

        var cashiers = _ctl.Cashiers();
        cashiers.Insert(0, new User { UserId = 0, FullName = "All cashiers" });
        cmbCashier.DisplayMember = "FullName";
        cmbCashier.DataSource = cashiers;

        cmbReport.SelectedIndexChanged += (s, e) => UpdateFilters();
        UpdateFilters();
    }

    private static void StyleGrid(DataGridView g)
    {
        g.BackgroundColor = Color.White;
        g.BorderStyle = BorderStyle.FixedSingle;
        g.GridColor = Theme.Light;
        g.Font = Theme.Base;
        g.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
        g.EnableHeadersVisualStyles = false;
        g.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
        g.ColumnHeadersHeight = 38;
        g.RowTemplate.Height = 32;
        g.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(203, 213, 225);
        g.ColumnHeadersDefaultCellStyle.ForeColor = Theme.Navy;
        g.ColumnHeadersDefaultCellStyle.Font = Theme.Bold;
        g.ColumnHeadersDefaultCellStyle.SelectionBackColor = Color.FromArgb(203, 213, 225);
        g.DefaultCellStyle.SelectionBackColor = Color.FromArgb(191, 219, 254);
        g.DefaultCellStyle.SelectionForeColor = Theme.Navy;
        g.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(248, 250, 252);
    }

    /// <summary>The date range and cashier only matter for Sales Revenue; Stock on Hand is a snapshot of today.</summary>
    private void UpdateFilters()
    {
        var def = cmbReport.SelectedItem as ReportDef;
        var isSales = def?.UsesCashier == true;
        lblCashier.Visible = cmbCashier.Visible = isSales;
        lblFrom.Visible = dtpFrom.Visible = lblTo.Visible = dtpTo.Visible = isSales;
    }

    private void btnGenerate_Click(object sender, EventArgs e) => Ui.Guard(() =>
    {
        var def = cmbReport.SelectedItem as ReportDef ?? throw new BusinessRuleException("Choose a report type.");
        if (def.NeedsAdminCredential)
        {
            using var a = new AuthorizationForm("This report needs Administrator verification.", Roles.Administrator);
            if (a.ShowDialog(this) != DialogResult.OK) return;
        }
        var cashier = cmbCashier.SelectedItem as User;
        int? cashierId = def.UsesCashier && cashier != null && cashier.UserId > 0 ? cashier.UserId : null;
        _result = _ctl.Run(def, dtpFrom.Value, dtpTo.Value, cashierId);
        dgvReport.DataSource = _result.Table;
        chart.SetData(_result.Table, def.LabelCol, def.ValueCol, def.Name + " - " + def.ValueCol);
    });

    private void btnExport_Click(object sender, EventArgs e) => Ui.Guard(() =>
    {
        if (_result == null) throw new BusinessRuleException("Generate a report first.");
        using var dlg = new SaveFileDialog
        {
            Filter = "CSV spreadsheet|*.csv",
            FileName = _result.Def.Name.Replace(' ', '_') + "_" + DateTime.Today.ToString("yyyyMMdd") + ".csv"
        };
        if (dlg.ShowDialog(this) != DialogResult.OK) return;
        _ctl.ExportCsv(_result.Table, dlg.FileName);
        Ui.Info("Report exported to:\n" + dlg.FileName);
    });

    private void btnClear_Click(object sender, EventArgs e)
    {
        _result = null;
        dgvReport.DataSource = null;
        chart.SetData(null, "", "", "");
    }
}
