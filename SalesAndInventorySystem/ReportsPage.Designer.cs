namespace SalesInventory.UI
{
    partial class ReportsPage
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        #region Component Designer generated code

        private void InitializeComponent()
        {
            tlpRoot = new TableLayoutPanel();
            flpFilters = new FlowLayoutPanel();
            lblReport = new Label();
            cmbReport = new ComboBox();
            lblFrom = new Label();
            dtpFrom = new DateTimePicker();
            lblTo = new Label();
            dtpTo = new DateTimePicker();
            lblCashier = new Label();
            cmbCashier = new ComboBox();
            tlpMiddle = new TableLayoutPanel();
            pnlChart = new Panel();
            chart = new BarChartPanel();
            dgvReport = new DataGridView();
            flpButtons = new FlowLayoutPanel();
            btnGenerate = new Button();
            btnExport = new Button();
            btnClear = new Button();
            tlpRoot.SuspendLayout();
            flpFilters.SuspendLayout();
            tlpMiddle.SuspendLayout();
            pnlChart.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvReport).BeginInit();
            flpButtons.SuspendLayout();
            SuspendLayout();
            // 
            // tlpRoot
            // 
            tlpRoot.ColumnCount = 1;
            tlpRoot.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpRoot.Controls.Add(flpFilters, 0, 0);
            tlpRoot.Controls.Add(tlpMiddle, 0, 1);
            tlpRoot.Controls.Add(flpButtons, 0, 2);
            tlpRoot.Dock = DockStyle.Fill;
            tlpRoot.Location = new Point(20, 23);
            tlpRoot.Name = "tlpRoot";
            tlpRoot.RowCount = 3;
            tlpRoot.RowStyles.Add(new RowStyle(SizeType.Absolute, 63F));
            tlpRoot.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpRoot.RowStyles.Add(new RowStyle(SizeType.Absolute, 73F));
            tlpRoot.Size = new Size(1171, 319);
            tlpRoot.TabIndex = 0;
            // 
            // flpFilters
            // 
            flpFilters.Controls.Add(lblReport);
            flpFilters.Controls.Add(cmbReport);
            flpFilters.Controls.Add(lblFrom);
            flpFilters.Controls.Add(dtpFrom);
            flpFilters.Controls.Add(lblTo);
            flpFilters.Controls.Add(dtpTo);
            flpFilters.Controls.Add(lblCashier);
            flpFilters.Controls.Add(cmbCashier);
            flpFilters.Dock = DockStyle.Fill;
            flpFilters.Location = new Point(3, 3);
            flpFilters.Name = "flpFilters";
            flpFilters.Size = new Size(1165, 57);
            flpFilters.TabIndex = 0;
            flpFilters.WrapContents = false;
            // 
            // lblReport
            // 
            lblReport.Location = new Point(3, 0);
            lblReport.Name = "lblReport";
            lblReport.Size = new Size(100, 26);
            lblReport.TabIndex = 0;
            // 
            // cmbReport
            // 
            cmbReport.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbReport.Font = new Font("Segoe UI", 10F);
            cmbReport.Location = new Point(106, 7);
            cmbReport.Margin = new Padding(0, 7, 14, 7);
            cmbReport.Name = "cmbReport";
            cmbReport.Size = new Size(220, 25);
            cmbReport.TabIndex = 1;
            // 
            // lblFrom
            // 
            lblFrom.Location = new Point(343, 0);
            lblFrom.Name = "lblFrom";
            lblFrom.Size = new Size(100, 26);
            lblFrom.TabIndex = 2;
            // 
            // dtpFrom
            // 
            dtpFrom.Font = new Font("Segoe UI", 10F);
            dtpFrom.Format = DateTimePickerFormat.Short;
            dtpFrom.Location = new Point(446, 7);
            dtpFrom.Margin = new Padding(0, 7, 14, 7);
            dtpFrom.Name = "dtpFrom";
            dtpFrom.Size = new Size(120, 25);
            dtpFrom.TabIndex = 3;
            // 
            // lblTo
            // 
            lblTo.Location = new Point(583, 0);
            lblTo.Name = "lblTo";
            lblTo.Size = new Size(100, 26);
            lblTo.TabIndex = 4;
            // 
            // dtpTo
            // 
            dtpTo.Font = new Font("Segoe UI", 10F);
            dtpTo.Format = DateTimePickerFormat.Short;
            dtpTo.Location = new Point(686, 7);
            dtpTo.Margin = new Padding(0, 7, 14, 7);
            dtpTo.Name = "dtpTo";
            dtpTo.Size = new Size(120, 25);
            dtpTo.TabIndex = 5;
            // 
            // lblCashier
            // 
            lblCashier.Location = new Point(823, 0);
            lblCashier.Name = "lblCashier";
            lblCashier.Size = new Size(100, 26);
            lblCashier.TabIndex = 6;
            // 
            // cmbCashier
            // 
            cmbCashier.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbCashier.Font = new Font("Segoe UI", 10F);
            cmbCashier.Location = new Point(926, 7);
            cmbCashier.Margin = new Padding(0, 7, 14, 7);
            cmbCashier.Name = "cmbCashier";
            cmbCashier.Size = new Size(180, 25);
            cmbCashier.TabIndex = 7;
            // 
            // tlpMiddle
            // 
            tlpMiddle.ColumnCount = 2;
            tlpMiddle.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 40F));
            tlpMiddle.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 60F));
            tlpMiddle.Controls.Add(pnlChart, 0, 0);
            tlpMiddle.Controls.Add(dgvReport, 1, 0);
            tlpMiddle.Dock = DockStyle.Fill;
            tlpMiddle.Location = new Point(3, 66);
            tlpMiddle.Name = "tlpMiddle";
            tlpMiddle.RowCount = 1;
            tlpMiddle.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpMiddle.Size = new Size(1165, 177);
            tlpMiddle.TabIndex = 1;
            // 
            // pnlChart
            // 
            pnlChart.BackColor = Color.White;
            pnlChart.BorderStyle = BorderStyle.FixedSingle;
            pnlChart.Controls.Add(chart);
            pnlChart.Dock = DockStyle.Fill;
            pnlChart.Location = new Point(0, 0);
            pnlChart.Margin = new Padding(0, 0, 10, 0);
            pnlChart.Name = "pnlChart";
            pnlChart.Size = new Size(456, 177);
            pnlChart.TabIndex = 0;
            // 
            // chart
            // 
            chart.BackColor = Color.White;
            chart.Dock = DockStyle.Fill;
            chart.Location = new Point(0, 0);
            chart.Name = "chart";
            chart.Size = new Size(454, 175);
            chart.TabIndex = 0;
            // 
            // dgvReport
            // 
            dgvReport.AllowUserToAddRows = false;
            dgvReport.AllowUserToDeleteRows = false;
            dgvReport.AllowUserToResizeRows = false;
            dgvReport.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvReport.Dock = DockStyle.Fill;
            dgvReport.Location = new Point(469, 3);
            dgvReport.MultiSelect = false;
            dgvReport.Name = "dgvReport";
            dgvReport.ReadOnly = true;
            dgvReport.RowHeadersVisible = false;
            dgvReport.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvReport.Size = new Size(693, 171);
            dgvReport.TabIndex = 1;
            // 
            // flpButtons
            // 
            flpButtons.Controls.Add(btnGenerate);
            flpButtons.Controls.Add(btnExport);
            flpButtons.Controls.Add(btnClear);
            flpButtons.Dock = DockStyle.Fill;
            flpButtons.Location = new Point(3, 249);
            flpButtons.Name = "flpButtons";
            flpButtons.Padding = new Padding(0, 11, 0, 0);
            flpButtons.Size = new Size(1165, 67);
            flpButtons.TabIndex = 2;
            flpButtons.WrapContents = false;
            // 
            // btnGenerate
            // 
            btnGenerate.Location = new Point(3, 14);
            btnGenerate.Name = "btnGenerate";
            btnGenerate.Size = new Size(75, 26);
            btnGenerate.TabIndex = 0;
            btnGenerate.Click += btnGenerate_Click;
            // 
            // btnExport
            // 
            btnExport.Location = new Point(84, 14);
            btnExport.Name = "btnExport";
            btnExport.Size = new Size(75, 26);
            btnExport.TabIndex = 1;
            btnExport.Click += btnExport_Click;
            // 
            // btnClear
            // 
            btnClear.Location = new Point(165, 14);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(75, 26);
            btnClear.TabIndex = 2;
            btnClear.Click += btnClear_Click;
            // 
            // ReportsPage
            // 
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(tlpRoot);
            Name = "ReportsPage";
            Padding = new Padding(20, 23, 20, 23);
            Size = new Size(1211, 365);
            tlpRoot.ResumeLayout(false);
            flpFilters.ResumeLayout(false);
            tlpMiddle.ResumeLayout(false);
            pnlChart.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvReport).EndInit();
            flpButtons.ResumeLayout(false);
            ResumeLayout(false);
        }

        private static void ConfigureLabel(System.Windows.Forms.Label l, string name, string text, System.Drawing.Font font, System.Drawing.Color color)
        {
            l.AutoSize = true; l.Name = name; l.Text = text; l.Font = font; l.ForeColor = color;
            l.Margin = new System.Windows.Forms.Padding(0, 10, 8, 0);
        }

        private static void ConfigureButton(System.Windows.Forms.Button b, string name, string text,
            System.Drawing.Color back, System.Drawing.Color fore, int w, System.Drawing.Font font)
        {
            b.Name = name; b.Text = text; b.BackColor = back; b.ForeColor = fore; b.Font = font;
            b.FlatStyle = System.Windows.Forms.FlatStyle.Flat; b.FlatAppearance.BorderSize = 0;
            b.Cursor = System.Windows.Forms.Cursors.Hand; b.UseVisualStyleBackColor = false;
            b.Size = new System.Drawing.Size(w, 40); b.Margin = new System.Windows.Forms.Padding(0, 0, 10, 0);
        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel tlpRoot;
        private System.Windows.Forms.FlowLayoutPanel flpFilters;
        private System.Windows.Forms.Label lblReport;
        private System.Windows.Forms.ComboBox cmbReport;
        private System.Windows.Forms.Label lblFrom;
        private System.Windows.Forms.DateTimePicker dtpFrom;
        private System.Windows.Forms.Label lblTo;
        private System.Windows.Forms.DateTimePicker dtpTo;
        private System.Windows.Forms.Label lblCashier;
        private System.Windows.Forms.ComboBox cmbCashier;
        private System.Windows.Forms.TableLayoutPanel tlpMiddle;
        private System.Windows.Forms.Panel pnlChart;
        private BarChartPanel chart;
        private System.Windows.Forms.DataGridView dgvReport;
        private System.Windows.Forms.FlowLayoutPanel flpButtons;
        private System.Windows.Forms.Button btnGenerate;
        private System.Windows.Forms.Button btnExport;
        private System.Windows.Forms.Button btnClear;
    }
}
