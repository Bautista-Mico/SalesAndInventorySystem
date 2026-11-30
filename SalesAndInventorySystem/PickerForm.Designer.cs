namespace SalesInventory.UI
{
    partial class PickerForm
    {
        /// <summary>Required designer variable.</summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>Clean up any resources being used.</summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>Required method for Designer support - do not modify the contents of this method with the code editor.</summary>
        private void InitializeComponent()
        {
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            tlpMain = new TableLayoutPanel();
            dgvPicker = new DataGridView();
            flpButtons = new FlowLayoutPanel();
            btnSelect = new Button();
            btnCancel = new Button();
            tlpMain.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvPicker).BeginInit();
            flpButtons.SuspendLayout();
            SuspendLayout();
            // 
            // tlpMain
            // 
            tlpMain.BackColor = Color.AntiqueWhite;
            tlpMain.ColumnCount = 1;
            tlpMain.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpMain.Controls.Add(dgvPicker, 0, 0);
            tlpMain.Controls.Add(flpButtons, 0, 1);
            tlpMain.Dock = DockStyle.Fill;
            tlpMain.Location = new Point(0, 0);
            tlpMain.Name = "tlpMain";
            tlpMain.Padding = new Padding(12);
            tlpMain.RowCount = 2;
            tlpMain.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpMain.RowStyles.Add(new RowStyle(SizeType.Absolute, 56F));
            tlpMain.Size = new Size(820, 480);
            tlpMain.TabIndex = 0;
            // 
            // dgvPicker
            // 
            dgvPicker.AllowUserToAddRows = false;
            dgvPicker.AllowUserToDeleteRows = false;
            dgvPicker.AllowUserToResizeRows = false;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(248, 250, 252);
            dgvPicker.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            dgvPicker.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvPicker.BackgroundColor = Color.White;
            dgvPicker.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.FromArgb(203, 213, 225);
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            dataGridViewCellStyle2.ForeColor = Color.FromArgb(30, 41, 59);
            dataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(203, 213, 225);
            dataGridViewCellStyle2.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.True;
            dgvPicker.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            dgvPicker.ColumnHeadersHeight = 38;
            dgvPicker.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = SystemColors.Window;
            dataGridViewCellStyle3.Font = new Font("Segoe UI", 10F);
            dataGridViewCellStyle3.ForeColor = SystemColors.ControlText;
            dataGridViewCellStyle3.SelectionBackColor = Color.FromArgb(191, 219, 254);
            dataGridViewCellStyle3.SelectionForeColor = Color.FromArgb(30, 41, 59);
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.False;
            dgvPicker.DefaultCellStyle = dataGridViewCellStyle3;
            dgvPicker.Dock = DockStyle.Fill;
            dgvPicker.EnableHeadersVisualStyles = false;
            dgvPicker.Font = new Font("Segoe UI", 10F);
            dgvPicker.GridColor = Color.FromArgb(226, 232, 240);
            dgvPicker.Location = new Point(15, 15);
            dgvPicker.MultiSelect = false;
            dgvPicker.Name = "dgvPicker";
            dgvPicker.ReadOnly = true;
            dgvPicker.RowHeadersVisible = false;
            dgvPicker.RowTemplate.Height = 32;
            dgvPicker.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvPicker.Size = new Size(790, 394);
            dgvPicker.TabIndex = 0;
            // 
            // flpButtons
            // 
            flpButtons.BackColor = Color.Transparent;
            flpButtons.Controls.Add(btnSelect);
            flpButtons.Controls.Add(btnCancel);
            flpButtons.Dock = DockStyle.Fill;
            flpButtons.Location = new Point(15, 415);
            flpButtons.Name = "flpButtons";
            flpButtons.Padding = new Padding(0, 2, 0, 2);
            flpButtons.Size = new Size(790, 50);
            flpButtons.TabIndex = 1;
            flpButtons.WrapContents = false;
            // 
            // btnSelect
            // 
            btnSelect.BackColor = Color.FromArgb(17, 24, 39);
            btnSelect.Cursor = Cursors.Hand;
            btnSelect.FlatAppearance.BorderSize = 0;
            btnSelect.FlatStyle = FlatStyle.Flat;
            btnSelect.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnSelect.ForeColor = Color.White;
            btnSelect.Location = new Point(0, 6);
            btnSelect.Margin = new Padding(0, 4, 10, 4);
            btnSelect.Name = "btnSelect";
            btnSelect.Size = new Size(120, 40);
            btnSelect.TabIndex = 0;
            btnSelect.Text = "Select";
            btnSelect.UseVisualStyleBackColor = false;
            btnSelect.Click += btnSelect_Click;
            // 
            // btnCancel
            // 
            btnCancel.BackColor = Color.FromArgb(226, 232, 240);
            btnCancel.Cursor = Cursors.Hand;
            btnCancel.FlatAppearance.BorderSize = 0;
            btnCancel.FlatStyle = FlatStyle.Flat;
            btnCancel.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnCancel.ForeColor = Color.FromArgb(30, 41, 59);
            btnCancel.Location = new Point(130, 6);
            btnCancel.Margin = new Padding(0, 4, 10, 4);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(120, 40);
            btnCancel.TabIndex = 1;
            btnCancel.Text = "Cancel";
            btnCancel.UseVisualStyleBackColor = false;
            btnCancel.Click += btnCancel_Click;
            // 
            // PickerForm
            // 
            BackColor = Color.FromArgb(248, 250, 252);
            ClientSize = new Size(820, 480);
            Controls.Add(tlpMain);
            Font = new Font("Segoe UI", 10F);
            Name = "PickerForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Select";
            tlpMain.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvPicker).EndInit();
            flpButtons.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel tlpMain;
        private System.Windows.Forms.DataGridView dgvPicker;
        private System.Windows.Forms.FlowLayoutPanel flpButtons;
        private System.Windows.Forms.Button btnSelect;
        private System.Windows.Forms.Button btnCancel;
    }
}
