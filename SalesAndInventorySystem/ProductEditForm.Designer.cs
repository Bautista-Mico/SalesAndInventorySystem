namespace SalesInventory.UI
{
    partial class ProductEditForm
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
            flpBottom = new FlowLayoutPanel();
            btnCancel = new Button();
            btnSave = new Button();
            lblReorder = new Label();
            lblBlank = new Label();
            numReorder = new NumericUpDown();
            numQty = new NumericUpDown();
            lblQty = new Label();
            numPrice = new NumericUpDown();
            lblPrice = new Label();
            numCost = new NumericUpDown();
            lblCost = new Label();
            flpSupplier = new FlowLayoutPanel();
            cmbSupplier = new ComboBox();
            btnNewSupplier = new Button();
            lblSupplier = new Label();
            flpCategory = new FlowLayoutPanel();
            cmbCategory = new ComboBox();
            btnNewCategory = new Button();
            lblCategory = new Label();
            txtSpec = new TextBox();
            lblSpec = new Label();
            txtDescription = new TextBox();
            lblDescription = new Label();
            txtName = new TextBox();
            lblName = new Label();
            txtSku = new TextBox();
            lblSku = new Label();
            tlpFields = new TableLayoutPanel();
            flpBottom.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numReorder).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numQty).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numPrice).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numCost).BeginInit();
            flpSupplier.SuspendLayout();
            flpCategory.SuspendLayout();
            tlpFields.SuspendLayout();
            SuspendLayout();
            // 
            // flpBottom
            // 
            flpBottom.Controls.Add(btnCancel);
            flpBottom.Controls.Add(btnSave);
            flpBottom.Dock = DockStyle.Bottom;
            flpBottom.FlowDirection = FlowDirection.RightToLeft;
            flpBottom.Location = new Point(0, 637);
            flpBottom.Name = "flpBottom";
            flpBottom.Padding = new Padding(20, 10, 20, 10);
            flpBottom.Size = new Size(640, 64);
            flpBottom.TabIndex = 1;
            // 
            // btnCancel
            // 
            btnCancel.BackColor = Color.FromArgb(226, 232, 240);
            btnCancel.Cursor = Cursors.Hand;
            btnCancel.DialogResult = DialogResult.Cancel;
            btnCancel.FlatAppearance.BorderSize = 0;
            btnCancel.FlatStyle = FlatStyle.Flat;
            btnCancel.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnCancel.ForeColor = Color.FromArgb(30, 41, 59);
            btnCancel.Location = new Point(480, 14);
            btnCancel.Margin = new Padding(0, 4, 10, 4);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(110, 40);
            btnCancel.TabIndex = 0;
            btnCancel.Text = "Cancel";
            btnCancel.UseVisualStyleBackColor = false;
            // 
            // btnSave
            // 
            btnSave.BackColor = Color.FromArgb(17, 24, 39);
            btnSave.Cursor = Cursors.Hand;
            btnSave.FlatAppearance.BorderSize = 0;
            btnSave.FlatStyle = FlatStyle.Flat;
            btnSave.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnSave.ForeColor = Color.White;
            btnSave.Location = new Point(360, 14);
            btnSave.Margin = new Padding(0, 4, 10, 4);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(110, 40);
            btnSave.TabIndex = 1;
            btnSave.Text = "Save";
            btnSave.UseVisualStyleBackColor = false;
            btnSave.Click += btnSave_Click;
            // 
            // lblReorder
            // 
            lblReorder.AutoSize = true;
            lblReorder.BackColor = Color.Transparent;
            lblReorder.Font = new Font("Segoe UI", 10F);
            lblReorder.ForeColor = Color.FromArgb(71, 85, 105);
            lblReorder.Location = new Point(20, 381);
            lblReorder.Margin = new Padding(0, 8, 8, 0);
            lblReorder.Name = "lblReorder";
            lblReorder.Size = new Size(103, 19);
            lblReorder.TabIndex = 26;
            lblReorder.Text = "Reorder point *";
            // 
            // lblBlank
            // 
            lblBlank.AutoSize = true;
            lblBlank.BackColor = Color.Transparent;
            lblBlank.Font = new Font("Segoe UI", 10F);
            lblBlank.ForeColor = Color.FromArgb(71, 85, 105);
            lblBlank.Location = new Point(20, 412);
            lblBlank.Margin = new Padding(0, 8, 8, 0);
            lblBlank.Name = "lblBlank";
            lblBlank.Size = new Size(0, 19);
            lblBlank.TabIndex = 20;
            // 
            // numReorder
            // 
            numReorder.Location = new Point(155, 376);
            numReorder.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
            numReorder.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numReorder.Name = "numReorder";
            numReorder.Size = new Size(150, 25);
            numReorder.TabIndex = 27;
            numReorder.Value = new decimal(new int[] { 5, 0, 0, 0 });
            // 
            // numQty
            // 
            numQty.Location = new Point(155, 345);
            numQty.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
            numQty.Name = "numQty";
            numQty.Size = new Size(150, 25);
            numQty.TabIndex = 25;
            // 
            // lblQty
            // 
            lblQty.AutoSize = true;
            lblQty.BackColor = Color.Transparent;
            lblQty.Font = new Font("Segoe UI", 10F);
            lblQty.ForeColor = Color.FromArgb(71, 85, 105);
            lblQty.Location = new Point(20, 350);
            lblQty.Margin = new Padding(0, 8, 8, 0);
            lblQty.Name = "lblQty";
            lblQty.Size = new Size(118, 19);
            lblQty.TabIndex = 24;
            lblQty.Text = "Quantity on hand";
            // 
            // numPrice
            // 
            numPrice.DecimalPlaces = 2;
            numPrice.Location = new Point(155, 314);
            numPrice.Maximum = new decimal(new int[] { 10000000, 0, 0, 0 });
            numPrice.Name = "numPrice";
            numPrice.Size = new Size(150, 25);
            numPrice.TabIndex = 17;
            numPrice.ThousandsSeparator = true;
            // 
            // lblPrice
            // 
            lblPrice.AutoSize = true;
            lblPrice.BackColor = Color.Transparent;
            lblPrice.Font = new Font("Segoe UI", 10F);
            lblPrice.ForeColor = Color.FromArgb(71, 85, 105);
            lblPrice.Location = new Point(20, 319);
            lblPrice.Margin = new Padding(0, 8, 8, 0);
            lblPrice.Name = "lblPrice";
            lblPrice.Size = new Size(91, 19);
            lblPrice.TabIndex = 16;
            lblPrice.Text = "Selling price *";
            // 
            // numCost
            // 
            numCost.DecimalPlaces = 2;
            numCost.Location = new Point(155, 283);
            numCost.Maximum = new decimal(new int[] { 10000000, 0, 0, 0 });
            numCost.Name = "numCost";
            numCost.Size = new Size(150, 25);
            numCost.TabIndex = 15;
            numCost.ThousandsSeparator = true;
            // 
            // lblCost
            // 
            lblCost.AutoSize = true;
            lblCost.BackColor = Color.Transparent;
            lblCost.Font = new Font("Segoe UI", 10F);
            lblCost.ForeColor = Color.FromArgb(71, 85, 105);
            lblCost.Location = new Point(20, 288);
            lblCost.Margin = new Padding(0, 8, 8, 0);
            lblCost.Name = "lblCost";
            lblCost.Size = new Size(64, 19);
            lblCost.TabIndex = 14;
            lblCost.Text = "Unit cost";
            // 
            // flpSupplier
            // 
            flpSupplier.AutoSize = true;
            flpSupplier.BackColor = Color.Transparent;
            flpSupplier.Controls.Add(cmbSupplier);
            flpSupplier.Controls.Add(btnNewSupplier);
            flpSupplier.Dock = DockStyle.Fill;
            flpSupplier.Location = new Point(155, 225);
            flpSupplier.Name = "flpSupplier";
            flpSupplier.Padding = new Padding(0, 2, 0, 2);
            flpSupplier.Size = new Size(462, 52);
            flpSupplier.TabIndex = 11;
            flpSupplier.WrapContents = false;
            // 
            // cmbSupplier
            // 
            cmbSupplier.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbSupplier.Font = new Font("Segoe UI", 10F);
            cmbSupplier.FormattingEnabled = true;
            cmbSupplier.Location = new Point(0, 8);
            cmbSupplier.Margin = new Padding(0, 6, 10, 6);
            cmbSupplier.Name = "cmbSupplier";
            cmbSupplier.Size = new Size(320, 25);
            cmbSupplier.TabIndex = 0;
            // 
            // btnNewSupplier
            // 
            btnNewSupplier.BackColor = Color.FromArgb(226, 232, 240);
            btnNewSupplier.Cursor = Cursors.Hand;
            btnNewSupplier.FlatAppearance.BorderSize = 0;
            btnNewSupplier.FlatStyle = FlatStyle.Flat;
            btnNewSupplier.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnNewSupplier.ForeColor = Color.FromArgb(30, 41, 59);
            btnNewSupplier.Location = new Point(330, 6);
            btnNewSupplier.Margin = new Padding(0, 4, 10, 4);
            btnNewSupplier.Name = "btnNewSupplier";
            btnNewSupplier.Size = new Size(36, 40);
            btnNewSupplier.TabIndex = 1;
            btnNewSupplier.Text = "+";
            btnNewSupplier.UseVisualStyleBackColor = false;
            btnNewSupplier.Click += btnNewSupplier_Click;
            // 
            // lblSupplier
            // 
            lblSupplier.AutoSize = true;
            lblSupplier.BackColor = Color.Transparent;
            lblSupplier.Font = new Font("Segoe UI", 10F);
            lblSupplier.ForeColor = Color.FromArgb(71, 85, 105);
            lblSupplier.Location = new Point(20, 230);
            lblSupplier.Margin = new Padding(0, 8, 8, 0);
            lblSupplier.Name = "lblSupplier";
            lblSupplier.Size = new Size(58, 19);
            lblSupplier.TabIndex = 10;
            lblSupplier.Text = "Supplier";
            // 
            // flpCategory
            // 
            flpCategory.AutoSize = true;
            flpCategory.BackColor = Color.Transparent;
            flpCategory.Controls.Add(cmbCategory);
            flpCategory.Controls.Add(btnNewCategory);
            flpCategory.Dock = DockStyle.Fill;
            flpCategory.Location = new Point(155, 167);
            flpCategory.Name = "flpCategory";
            flpCategory.Padding = new Padding(0, 2, 0, 2);
            flpCategory.Size = new Size(462, 52);
            flpCategory.TabIndex = 9;
            flpCategory.WrapContents = false;
            // 
            // cmbCategory
            // 
            cmbCategory.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbCategory.Font = new Font("Segoe UI", 10F);
            cmbCategory.FormattingEnabled = true;
            cmbCategory.Location = new Point(0, 8);
            cmbCategory.Margin = new Padding(0, 6, 10, 6);
            cmbCategory.Name = "cmbCategory";
            cmbCategory.Size = new Size(320, 25);
            cmbCategory.TabIndex = 0;
            // 
            // btnNewCategory
            // 
            btnNewCategory.BackColor = Color.FromArgb(226, 232, 240);
            btnNewCategory.Cursor = Cursors.Hand;
            btnNewCategory.FlatAppearance.BorderSize = 0;
            btnNewCategory.FlatStyle = FlatStyle.Flat;
            btnNewCategory.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnNewCategory.ForeColor = Color.FromArgb(30, 41, 59);
            btnNewCategory.Location = new Point(330, 6);
            btnNewCategory.Margin = new Padding(0, 4, 10, 4);
            btnNewCategory.Name = "btnNewCategory";
            btnNewCategory.Size = new Size(36, 40);
            btnNewCategory.TabIndex = 1;
            btnNewCategory.Text = "+";
            btnNewCategory.UseVisualStyleBackColor = false;
            btnNewCategory.Click += btnNewCategory_Click;
            // 
            // lblCategory
            // 
            lblCategory.AutoSize = true;
            lblCategory.BackColor = Color.Transparent;
            lblCategory.Font = new Font("Segoe UI", 10F);
            lblCategory.ForeColor = Color.FromArgb(71, 85, 105);
            lblCategory.Location = new Point(20, 172);
            lblCategory.Margin = new Padding(0, 8, 8, 0);
            lblCategory.Name = "lblCategory";
            lblCategory.Size = new Size(75, 19);
            lblCategory.TabIndex = 8;
            lblCategory.Text = "Category *";
            // 
            // txtSpec
            // 
            txtSpec.BorderStyle = BorderStyle.FixedSingle;
            txtSpec.Font = new Font("Segoe UI", 10F);
            txtSpec.Location = new Point(152, 133);
            txtSpec.Margin = new Padding(0, 6, 10, 6);
            txtSpec.Name = "txtSpec";
            txtSpec.PlaceholderText = "Size / Color / Edition / Brand";
            txtSpec.Size = new Size(320, 25);
            txtSpec.TabIndex = 7;
            // 
            // lblSpec
            // 
            lblSpec.AutoSize = true;
            lblSpec.BackColor = Color.Transparent;
            lblSpec.Font = new Font("Segoe UI", 10F);
            lblSpec.ForeColor = Color.FromArgb(71, 85, 105);
            lblSpec.Location = new Point(20, 135);
            lblSpec.Margin = new Padding(0, 8, 8, 0);
            lblSpec.Name = "lblSpec";
            lblSpec.Size = new Size(84, 19);
            lblSpec.TabIndex = 6;
            lblSpec.Text = "Specification";
            // 
            // txtDescription
            // 
            txtDescription.BorderStyle = BorderStyle.FixedSingle;
            txtDescription.Font = new Font("Segoe UI", 10F);
            txtDescription.Location = new Point(152, 96);
            txtDescription.Margin = new Padding(0, 6, 10, 6);
            txtDescription.Name = "txtDescription";
            txtDescription.Size = new Size(320, 25);
            txtDescription.TabIndex = 5;
            // 
            // lblDescription
            // 
            lblDescription.AutoSize = true;
            lblDescription.BackColor = Color.Transparent;
            lblDescription.Font = new Font("Segoe UI", 10F);
            lblDescription.ForeColor = Color.FromArgb(71, 85, 105);
            lblDescription.Location = new Point(20, 98);
            lblDescription.Margin = new Padding(0, 8, 8, 0);
            lblDescription.Name = "lblDescription";
            lblDescription.Size = new Size(78, 19);
            lblDescription.TabIndex = 4;
            lblDescription.Text = "Description";
            // 
            // txtName
            // 
            txtName.BorderStyle = BorderStyle.FixedSingle;
            txtName.Font = new Font("Segoe UI", 10F);
            txtName.Location = new Point(152, 59);
            txtName.Margin = new Padding(0, 6, 10, 6);
            txtName.Name = "txtName";
            txtName.Size = new Size(320, 25);
            txtName.TabIndex = 3;
            // 
            // lblName
            // 
            lblName.AutoSize = true;
            lblName.BackColor = Color.Transparent;
            lblName.Font = new Font("Segoe UI", 10F);
            lblName.ForeColor = Color.FromArgb(71, 85, 105);
            lblName.Location = new Point(20, 61);
            lblName.Margin = new Padding(0, 8, 8, 0);
            lblName.Name = "lblName";
            lblName.Size = new Size(105, 19);
            lblName.TabIndex = 2;
            lblName.Text = "Product name *";
            // 
            // txtSku
            // 
            txtSku.BorderStyle = BorderStyle.FixedSingle;
            txtSku.Font = new Font("Segoe UI", 10F);
            txtSku.Location = new Point(152, 22);
            txtSku.Margin = new Padding(0, 6, 10, 6);
            txtSku.Name = "txtSku";
            txtSku.PlaceholderText = "Leave blank Or Enter";
            txtSku.Size = new Size(320, 25);
            txtSku.TabIndex = 1;
            // 
            // lblSku
            // 
            lblSku.AutoSize = true;
            lblSku.BackColor = Color.Transparent;
            lblSku.Font = new Font("Segoe UI", 10F);
            lblSku.ForeColor = Color.FromArgb(71, 85, 105);
            lblSku.Location = new Point(20, 24);
            lblSku.Margin = new Padding(0, 8, 8, 0);
            lblSku.Name = "lblSku";
            lblSku.Size = new Size(34, 19);
            lblSku.TabIndex = 0;
            lblSku.Text = "SKU";
            // 
            // tlpFields
            // 
            tlpFields.AutoScroll = true;
            tlpFields.ColumnCount = 2;
            tlpFields.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 132F));
            tlpFields.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpFields.Controls.Add(lblSku, 0, 0);
            tlpFields.Controls.Add(txtSku, 1, 0);
            tlpFields.Controls.Add(lblName, 0, 1);
            tlpFields.Controls.Add(txtName, 1, 1);
            tlpFields.Controls.Add(lblDescription, 0, 2);
            tlpFields.Controls.Add(txtDescription, 1, 2);
            tlpFields.Controls.Add(lblSpec, 0, 3);
            tlpFields.Controls.Add(txtSpec, 1, 3);
            tlpFields.Controls.Add(lblCategory, 0, 4);
            tlpFields.Controls.Add(flpCategory, 1, 4);
            tlpFields.Controls.Add(lblSupplier, 0, 5);
            tlpFields.Controls.Add(flpSupplier, 1, 5);
            tlpFields.Controls.Add(lblCost, 0, 7);
            tlpFields.Controls.Add(numCost, 1, 7);
            tlpFields.Controls.Add(lblPrice, 0, 8);
            tlpFields.Controls.Add(numPrice, 1, 8);
            tlpFields.Controls.Add(lblQty, 0, 11);
            tlpFields.Controls.Add(numQty, 1, 11);
            tlpFields.Controls.Add(numReorder, 1, 12);
            tlpFields.Controls.Add(lblBlank, 0, 13);
            tlpFields.Controls.Add(lblReorder, 0, 12);
            tlpFields.Dock = DockStyle.Fill;
            tlpFields.Location = new Point(0, 0);
            tlpFields.Name = "tlpFields";
            tlpFields.Padding = new Padding(20, 16, 20, 0);
            tlpFields.RowCount = 14;
            tlpFields.RowStyles.Add(new RowStyle());
            tlpFields.RowStyles.Add(new RowStyle());
            tlpFields.RowStyles.Add(new RowStyle());
            tlpFields.RowStyles.Add(new RowStyle());
            tlpFields.RowStyles.Add(new RowStyle());
            tlpFields.RowStyles.Add(new RowStyle());
            tlpFields.RowStyles.Add(new RowStyle());
            tlpFields.RowStyles.Add(new RowStyle());
            tlpFields.RowStyles.Add(new RowStyle());
            tlpFields.RowStyles.Add(new RowStyle());
            tlpFields.RowStyles.Add(new RowStyle());
            tlpFields.RowStyles.Add(new RowStyle());
            tlpFields.RowStyles.Add(new RowStyle());
            tlpFields.RowStyles.Add(new RowStyle());
            tlpFields.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            tlpFields.Size = new Size(640, 637);
            tlpFields.TabIndex = 0;
            // 
            // ProductEditForm
            // 
            BackColor = Color.White;
            ClientSize = new Size(640, 701);
            Controls.Add(tlpFields);
            Controls.Add(flpBottom);
            Font = new Font("Segoe UI", 10F);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "ProductEditForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Edit product";
            flpBottom.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)numReorder).EndInit();
            ((System.ComponentModel.ISupportInitialize)numQty).EndInit();
            ((System.ComponentModel.ISupportInitialize)numPrice).EndInit();
            ((System.ComponentModel.ISupportInitialize)numCost).EndInit();
            flpSupplier.ResumeLayout(false);
            flpCategory.ResumeLayout(false);
            tlpFields.ResumeLayout(false);
            tlpFields.PerformLayout();
            ResumeLayout(false);
        }

        #endregion
        private System.Windows.Forms.FlowLayoutPanel flpBottom;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.Button btnSave;
        private Label lblReorder;
        private Label lblBlank;
        private NumericUpDown numReorder;
        private NumericUpDown numQty;
        private Label lblQty;
        private NumericUpDown numPrice;
        private Label lblPrice;
        private NumericUpDown numCost;
        private Label lblCost;
        private FlowLayoutPanel flpSupplier;
        private ComboBox cmbSupplier;
        private Button btnNewSupplier;
        private Label lblSupplier;
        private FlowLayoutPanel flpCategory;
        private ComboBox cmbCategory;
        private Button btnNewCategory;
        private Label lblCategory;
        private TextBox txtSpec;
        private Label lblSpec;
        private TextBox txtDescription;
        private Label lblDescription;
        private TextBox txtName;
        private Label lblName;
        private TextBox txtSku;
        private Label lblSku;
        private TableLayoutPanel tlpFields;
    }
}
