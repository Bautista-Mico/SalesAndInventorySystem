using System.Drawing;
using System.Windows.Forms;

namespace SalesInventory.UI
{
    partial class PosPage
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
            tlpLeft = new TableLayoutPanel();
            splitMain = new SplitContainer();
            dgvProducts = new DataGridView();
            dgvCart = new DataGridView();
            flpActions = new FlowLayoutPanel();
            txtSearch = new TextBox();
            btnAdd = new Button();
            btnRemoveLine = new Button();
            btnClear = new Button();
            pnlRight = new Panel();
            lblCustomer = new Label();
            cmbCustomerType = new ComboBox();
            txtCustomerRef = new TextBox();
            txtDiscountCode = new TextBox();
            btnApply = new Button();
            lblSubtotalCaption = new Label();
            lblSubtotal = new Label();
            lblDiscountCaption = new Label();
            lblDiscount = new Label();
            lblVatCaption = new Label();
            lblVat = new Label();
            lblTotalCaption = new Label();
            lblTotal = new Label();
            btnHold = new Button();
            btnRecall = new Button();
            btnPay = new Button();
            tlpRoot.SuspendLayout();
            tlpLeft.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)splitMain).BeginInit();
            splitMain.Panel1.SuspendLayout();
            splitMain.Panel2.SuspendLayout();
            splitMain.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvProducts).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvCart).BeginInit();
            flpActions.SuspendLayout();
            pnlRight.SuspendLayout();
            SuspendLayout();
            // 
            // tlpRoot
            // 
            tlpRoot.ColumnCount = 2;
            tlpRoot.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpRoot.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 360F));
            tlpRoot.Controls.Add(tlpLeft, 0, 0);
            tlpRoot.Controls.Add(pnlRight, 1, 0);
            tlpRoot.Dock = DockStyle.Fill;
            tlpRoot.Location = new Point(20, 20);
            tlpRoot.Name = "tlpRoot";
            tlpRoot.RowCount = 1;
            tlpRoot.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpRoot.Size = new Size(1171, 523);
            tlpRoot.TabIndex = 0;
            // 
            // tlpLeft
            // 
            tlpLeft.ColumnCount = 1;
            tlpLeft.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpLeft.Controls.Add(splitMain, 0, 0);
            tlpLeft.Controls.Add(flpActions, 0, 1);
            tlpLeft.Dock = DockStyle.Fill;
            tlpLeft.Location = new Point(3, 3);
            tlpLeft.Name = "tlpLeft";
            tlpLeft.RowCount = 2;
            tlpLeft.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpLeft.RowStyles.Add(new RowStyle(SizeType.Absolute, 112F));
            tlpLeft.Size = new Size(805, 517);
            tlpLeft.TabIndex = 0;
            // 
            // splitMain
            // 
            splitMain.Dock = DockStyle.Fill;
            splitMain.Location = new Point(3, 3);
            splitMain.Name = "splitMain";
            // 
            // splitMain.Panel1
            // 
            splitMain.Panel1.Controls.Add(dgvProducts);
            // 
            // splitMain.Panel2
            // 
            splitMain.Panel2.Controls.Add(dgvCart);
            splitMain.Size = new Size(799, 399);
            splitMain.SplitterDistance = 261;
            splitMain.TabIndex = 0;
            // 
            // dgvProducts
            // 
            dgvProducts.AllowUserToAddRows = false;
            dgvProducts.AllowUserToDeleteRows = false;
            dgvProducts.AllowUserToResizeRows = false;
            dgvProducts.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvProducts.BackgroundColor = Color.White;
            dgvProducts.Dock = DockStyle.Fill;
            dgvProducts.Font = new Font("Segoe UI", 10F);
            dgvProducts.Location = new Point(0, 0);
            dgvProducts.MultiSelect = false;
            dgvProducts.Name = "dgvProducts";
            dgvProducts.ReadOnly = true;
            dgvProducts.RowHeadersVisible = false;
            dgvProducts.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvProducts.Size = new Size(261, 399);
            dgvProducts.TabIndex = 1;
            // 
            // dgvCart
            // 
            dgvCart.AllowUserToAddRows = false;
            dgvCart.AllowUserToDeleteRows = false;
            dgvCart.AllowUserToResizeRows = false;
            dgvCart.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvCart.BackgroundColor = Color.White;
            dgvCart.Dock = DockStyle.Fill;
            dgvCart.Font = new Font("Segoe UI", 10F);
            dgvCart.Location = new Point(0, 0);
            dgvCart.MultiSelect = false;
            dgvCart.Name = "dgvCart";
            dgvCart.RowHeadersVisible = false;
            dgvCart.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvCart.Size = new Size(534, 399);
            dgvCart.TabIndex = 2;
            // 
            // flpActions
            // 
            flpActions.BackColor = Color.White;
            flpActions.BorderStyle = BorderStyle.FixedSingle;
            flpActions.Controls.Add(txtSearch);
            flpActions.Controls.Add(btnAdd);
            flpActions.Controls.Add(btnRemoveLine);
            flpActions.Controls.Add(btnClear);
            flpActions.Dock = DockStyle.Fill;
            flpActions.Location = new Point(3, 408);
            flpActions.Name = "flpActions";
            flpActions.Padding = new Padding(10, 10, 10, 0);
            flpActions.Size = new Size(799, 106);
            flpActions.TabIndex = 1;
            // 
            // txtSearch
            // 
            txtSearch.Font = new Font("Segoe UI", 10F);
            txtSearch.Location = new Point(10, 16);
            txtSearch.Margin = new Padding(0, 6, 10, 6);
            txtSearch.Name = "txtSearch";
            txtSearch.PlaceholderText = "Type SKU / item name, then press Enter";
            txtSearch.Size = new Size(500, 25);
            txtSearch.TabIndex = 0;
            // 
            // btnAdd
            // 
            btnAdd.BackColor = Color.FromArgb(17, 24, 39);
            btnAdd.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            btnAdd.ForeColor = Color.White;
            btnAdd.Location = new Point(523, 13);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(75, 38);
            btnAdd.TabIndex = 1;
            btnAdd.Text = "ADD";
            btnAdd.UseVisualStyleBackColor = false;
            btnAdd.Click += btnAdd_Click;
            // 
            // btnRemoveLine
            // 
            btnRemoveLine.BackColor = Color.FromArgb(17, 24, 39);
            btnRemoveLine.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            btnRemoveLine.ForeColor = Color.White;
            btnRemoveLine.Location = new Point(604, 13);
            btnRemoveLine.Name = "btnRemoveLine";
            btnRemoveLine.Size = new Size(75, 38);
            btnRemoveLine.TabIndex = 2;
            btnRemoveLine.Text = "REMOVE";
            btnRemoveLine.UseVisualStyleBackColor = false;
            btnRemoveLine.Click += btnRemoveLine_Click;
            // 
            // btnClear
            // 
            btnClear.BackColor = Color.FromArgb(17, 24, 39);
            btnClear.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            btnClear.ForeColor = Color.White;
            btnClear.Location = new Point(13, 57);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(110, 38);
            btnClear.TabIndex = 4;
            btnClear.Text = "CLEAR";
            btnClear.UseVisualStyleBackColor = false;
            btnClear.Click += btnClear_Click;
            // 
            // pnlRight
            // 
            pnlRight.BackColor = Color.White;
            pnlRight.BorderStyle = BorderStyle.FixedSingle;
            pnlRight.Controls.Add(lblCustomer);
            pnlRight.Controls.Add(cmbCustomerType);
            pnlRight.Controls.Add(txtCustomerRef);
            pnlRight.Controls.Add(txtDiscountCode);
            pnlRight.Controls.Add(btnApply);
            pnlRight.Controls.Add(lblSubtotalCaption);
            pnlRight.Controls.Add(lblSubtotal);
            pnlRight.Controls.Add(lblDiscountCaption);
            pnlRight.Controls.Add(lblDiscount);
            pnlRight.Controls.Add(lblVatCaption);
            pnlRight.Controls.Add(lblVat);
            pnlRight.Controls.Add(lblTotalCaption);
            pnlRight.Controls.Add(lblTotal);
            pnlRight.Controls.Add(btnHold);
            pnlRight.Controls.Add(btnRecall);
            pnlRight.Controls.Add(btnPay);
            pnlRight.Dock = DockStyle.Fill;
            pnlRight.Location = new Point(814, 3);
            pnlRight.Name = "pnlRight";
            pnlRight.Size = new Size(354, 517);
            pnlRight.TabIndex = 1;
            // 
            // lblCustomer
            // 
            lblCustomer.AutoSize = true;
            lblCustomer.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblCustomer.Location = new Point(14, 14);
            lblCustomer.Name = "lblCustomer";
            lblCustomer.Size = new Size(73, 19);
            lblCustomer.TabIndex = 0;
            lblCustomer.Text = "Customer";
            // 
            // cmbCustomerType
            // 
            cmbCustomerType.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbCustomerType.Font = new Font("Segoe UI", 10F);
            cmbCustomerType.Location = new Point(14, 42);
            cmbCustomerType.Name = "cmbCustomerType";
            cmbCustomerType.Size = new Size(310, 25);
            cmbCustomerType.TabIndex = 2;
            // 
            // txtCustomerRef
            // 
            txtCustomerRef.Font = new Font("Segoe UI", 10F);
            txtCustomerRef.Location = new Point(14, 78);
            txtCustomerRef.Name = "txtCustomerRef";
            txtCustomerRef.PlaceholderText = "Customer Name ";
            txtCustomerRef.Size = new Size(310, 25);
            txtCustomerRef.TabIndex = 3;
            // 
            // txtDiscountCode
            // 
            txtDiscountCode.Font = new Font("Segoe UI", 10F);
            txtDiscountCode.Location = new Point(14, 114);
            txtDiscountCode.Name = "txtDiscountCode";
            txtDiscountCode.PlaceholderText = "Discount code (optional)";
            txtDiscountCode.Size = new Size(310, 25);
            txtDiscountCode.TabIndex = 4;
            // 
            // btnApply
            // 
            btnApply.Location = new Point(14, 150);
            btnApply.Name = "btnApply";
            btnApply.Size = new Size(75, 23);
            btnApply.TabIndex = 5;
            btnApply.Text = "APPLY";
            btnApply.Click += btnApply_Click;
            // 
            // lblSubtotalCaption
            // 
            lblSubtotalCaption.Location = new Point(0, 0);
            lblSubtotalCaption.Name = "lblSubtotalCaption";
            lblSubtotalCaption.Size = new Size(100, 23);
            lblSubtotalCaption.TabIndex = 6;
            // 
            // lblSubtotal
            // 
            lblSubtotal.Location = new Point(0, 0);
            lblSubtotal.Name = "lblSubtotal";
            lblSubtotal.Size = new Size(100, 23);
            lblSubtotal.TabIndex = 7;
            // 
            // lblDiscountCaption
            // 
            lblDiscountCaption.Location = new Point(0, 0);
            lblDiscountCaption.Name = "lblDiscountCaption";
            lblDiscountCaption.Size = new Size(100, 23);
            lblDiscountCaption.TabIndex = 8;
            // 
            // lblDiscount
            // 
            lblDiscount.Location = new Point(0, 0);
            lblDiscount.Name = "lblDiscount";
            lblDiscount.Size = new Size(100, 23);
            lblDiscount.TabIndex = 9;
            // 
            // lblVatCaption
            // 
            lblVatCaption.Location = new Point(0, 0);
            lblVatCaption.Name = "lblVatCaption";
            lblVatCaption.Size = new Size(100, 23);
            lblVatCaption.TabIndex = 10;
            // 
            // lblVat
            // 
            lblVat.Location = new Point(0, 0);
            lblVat.Name = "lblVat";
            lblVat.Size = new Size(100, 23);
            lblVat.TabIndex = 11;
            // 
            // lblTotalCaption
            // 
            lblTotalCaption.AutoSize = true;
            lblTotalCaption.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblTotalCaption.ForeColor = Color.FromArgb(100, 116, 139);
            lblTotalCaption.Location = new Point(14, 304);
            lblTotalCaption.Name = "lblTotalCaption";
            lblTotalCaption.Size = new Size(81, 19);
            lblTotalCaption.TabIndex = 12;
            lblTotalCaption.Text = "TOTAL DUE";
            // 
            // lblTotal
            // 
            lblTotal.Font = new Font("Segoe UI", 22F, FontStyle.Bold);
            lblTotal.Location = new Point(14, 328);
            lblTotal.Name = "lblTotal";
            lblTotal.Size = new Size(310, 60);
            lblTotal.TabIndex = 13;
            lblTotal.Text = "₱0.00";
            lblTotal.TextAlign = ContentAlignment.MiddleRight;
            // 
            // btnHold
            // 
            btnHold.BackColor = Color.FromArgb(17, 24, 39);
            btnHold.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            btnHold.ForeColor = Color.White;
            btnHold.Location = new Point(31, 391);
            btnHold.Name = "btnHold";
            btnHold.Size = new Size(81, 39);
            btnHold.TabIndex = 6;
            btnHold.Text = "HOLD";
            btnHold.UseVisualStyleBackColor = false;
            btnHold.Click += btnHold_Click;
            // 
            // btnRecall
            // 
            btnRecall.BackColor = Color.FromArgb(17, 24, 39);
            btnRecall.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            btnRecall.ForeColor = Color.White;
            btnRecall.Location = new Point(249, 391);
            btnRecall.Name = "btnRecall";
            btnRecall.Size = new Size(87, 39);
            btnRecall.TabIndex = 7;
            btnRecall.Text = "RECALL";
            btnRecall.UseVisualStyleBackColor = false;
            btnRecall.Click += btnRecall_Click;
            // 
            // btnPay
            // 
            btnPay.BackColor = Color.FromArgb(17, 24, 39);
            btnPay.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            btnPay.ForeColor = Color.White;
            btnPay.Location = new Point(139, 458);
            btnPay.Name = "btnPay";
            btnPay.Size = new Size(81, 39);
            btnPay.TabIndex = 8;
            btnPay.Text = "PAY";
            btnPay.UseVisualStyleBackColor = false;
            btnPay.Click += btnPay_Click;
            // 
            // PosPage
            // 
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(tlpRoot);
            Name = "PosPage";
            Size = new Size(1211, 563);
            tlpRoot.ResumeLayout(false);
            tlpLeft.ResumeLayout(false);
            splitMain.Panel1.ResumeLayout(false);
            splitMain.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)splitMain).EndInit();
            splitMain.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvProducts).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvCart).EndInit();
            flpActions.ResumeLayout(false);
            flpActions.PerformLayout();
            pnlRight.ResumeLayout(false);
            pnlRight.PerformLayout();
            ResumeLayout(false);
        }

        private static void ConfigureButton(Button b, string name, string text, Color back, Color fore, int w, int h, Font font)
        {
            b.Name = name;
            b.Text = text;
            b.BackColor = back;
            b.ForeColor = fore;
            b.Font = font;
            b.FlatStyle = FlatStyle.Flat;
            b.FlatAppearance.BorderSize = 0;
            b.Cursor = Cursors.Hand;
            b.UseVisualStyleBackColor = false;
            b.Size = new Size(w, h);
            b.Margin = new Padding(0, 4, 10, 4);
        }

        private static void ConfigureCaption(Label l, string name, string text, int x, int y)
        {
            l.AutoSize = true;
            l.Name = name;
            l.Text = text;
            l.Font = new Font("Segoe UI", 10F);
            l.ForeColor = Color.FromArgb(100, 116, 139);
            l.Location = new Point(x, y);
        }

        private static void ConfigureValue(Label l, string name, int x, int y)
        {
            l.Name = name;
            l.Text = "₱0.00";
            l.Font = new Font("Segoe UI", 10F);
            l.Location = new Point(x, y);
            l.Size = new Size(124, 22);
            l.TextAlign = ContentAlignment.MiddleRight;
        }

        #endregion

        private TableLayoutPanel tlpRoot;
        private TableLayoutPanel tlpLeft;
        private SplitContainer splitMain;
        private DataGridView dgvProducts;
        private DataGridView dgvCart;
        private FlowLayoutPanel flpActions;
        private TextBox txtSearch;
        private Button btnAdd;
        private Button btnRemoveLine;
        private Button btnClear;
        private Panel pnlRight;
        private Label lblCustomer;
        private ComboBox cmbCustomerType;
        private TextBox txtCustomerRef;
        private TextBox txtDiscountCode;
        private Button btnApply;
        private Label lblSubtotalCaption;
        private Label lblSubtotal;
        private Label lblDiscountCaption;
        private Label lblDiscount;
        private Label lblVatCaption;
        private Label lblVat;
        private Label lblTotalCaption;
        private Label lblTotal;
        private Button btnHold;
        private Button btnRecall;
        private Button btnPay;
    }
}