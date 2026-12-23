namespace NHA_QLTK.GUI
{
    partial class frmQuanLyGiaoDich
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer? components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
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

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            menuStrip1 = new MenuStrip();
            mnuChucNang = new ToolStripMenuItem();
            mnuGiaoDichGuiTien = new ToolStripMenuItem();
            mnuSoDuCuoiKy = new ToolStripMenuItem();
            toolStripSeparator1 = new ToolStripSeparator();
            mnuXuatBaoCao = new ToolStripMenuItem();
            lblTieuDe = new Label();
            grpThongTinGiaoDich = new GroupBox();
            btnThem = new Button();
            txtNoiDung = new TextBox();
            lblNoiDung = new Label();
            txtSoTien = new TextBox();
            lblSoTien = new Label();
            cboLoaiGD = new ComboBox();
            lblLoaiGD = new Label();
            cboSoTK = new ComboBox();
            lblSoTK = new Label();
            dgvGiaoDich = new DataGridView();
            colId = new DataGridViewTextBoxColumn();
            colLoaiGD = new DataGridViewTextBoxColumn();
            colSoTien = new DataGridViewTextBoxColumn();
            colNoiDung = new DataGridViewTextBoxColumn();
            menuStrip1.SuspendLayout();
            grpThongTinGiaoDich.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvGiaoDich).BeginInit();
            SuspendLayout();
            // 
            // menuStrip1
            // 
            menuStrip1.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point);
            menuStrip1.Items.AddRange(new ToolStripItem[] { mnuChucNang });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(840, 24);
            menuStrip1.TabIndex = 0;
            menuStrip1.Text = "menuStrip1";
            // 
            // mnuChucNang
            // 
            mnuChucNang.DropDownItems.AddRange(new ToolStripItem[]
            {
                mnuGiaoDichGuiTien,
                mnuSoDuCuoiKy,
                toolStripSeparator1,
                mnuXuatBaoCao
            });
            mnuChucNang.Name = "mnuChucNang";
            mnuChucNang.Size = new Size(76, 20);
            mnuChucNang.Text = "Chức năng";
            // 
            // mnuGiaoDichGuiTien
            // 
            mnuGiaoDichGuiTien.Name = "mnuGiaoDichGuiTien";
            mnuGiaoDichGuiTien.ShortcutKeys = Keys.F1;
            mnuGiaoDichGuiTien.Size = new Size(218, 22);
            mnuGiaoDichGuiTien.Text = "Các giao dịch Gửi Tiền";
            mnuGiaoDichGuiTien.Click += mnuGiaoDichGuiTien_Click;
            // 
            // mnuSoDuCuoiKy
            // 
            mnuSoDuCuoiKy.Name = "mnuSoDuCuoiKy";
            mnuSoDuCuoiKy.ShortcutKeys = Keys.F2;
            mnuSoDuCuoiKy.Size = new Size(218, 22);
            mnuSoDuCuoiKy.Text = "Số Dư Cuối Kỳ";
            mnuSoDuCuoiKy.Click += mnuSoDuCuoiKy_Click;
            // 
            // toolStripSeparator1
            // 
            toolStripSeparator1.Name = "toolStripSeparator1";
            toolStripSeparator1.Size = new Size(215, 6);
            // 
            // mnuXuatBaoCao
            // 
            mnuXuatBaoCao.Name = "mnuXuatBaoCao";
            mnuXuatBaoCao.ShortcutKeys = Keys.Control | Keys.R;
            mnuXuatBaoCao.Size = new Size(218, 22);
            mnuXuatBaoCao.Text = "Xuất Báo cáo";
            mnuXuatBaoCao.Click += mnuXuatBaoCao_Click;
            // 
            // lblTieuDe
            // 
            lblTieuDe.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblTieuDe.Font = new Font("Segoe UI", 16F, FontStyle.Bold, GraphicsUnit.Point);
            lblTieuDe.ForeColor = Color.Blue;
            lblTieuDe.Location = new Point(12, 34);
            lblTieuDe.Name = "lblTieuDe";
            lblTieuDe.Size = new Size(816, 36);
            lblTieuDe.TabIndex = 1;
            lblTieuDe.Text = "Thông tin giao dịch";
            lblTieuDe.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // grpThongTinGiaoDich
            // 
            grpThongTinGiaoDich.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            grpThongTinGiaoDich.Controls.Add(btnThem);
            grpThongTinGiaoDich.Controls.Add(txtNoiDung);
            grpThongTinGiaoDich.Controls.Add(lblNoiDung);
            grpThongTinGiaoDich.Controls.Add(txtSoTien);
            grpThongTinGiaoDich.Controls.Add(lblSoTien);
            grpThongTinGiaoDich.Controls.Add(cboLoaiGD);
            grpThongTinGiaoDich.Controls.Add(lblLoaiGD);
            grpThongTinGiaoDich.Controls.Add(cboSoTK);
            grpThongTinGiaoDich.Controls.Add(lblSoTK);
            grpThongTinGiaoDich.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point);
            grpThongTinGiaoDich.Location = new Point(16, 80);
            grpThongTinGiaoDich.Name = "grpThongTinGiaoDich";
            grpThongTinGiaoDich.Size = new Size(290, 370);
            grpThongTinGiaoDich.TabIndex = 2;
            grpThongTinGiaoDich.TabStop = false;
            grpThongTinGiaoDich.Text = "Thông tin giao dịch";
            // 
            // lblSoTK
            // 
            lblSoTK.AutoSize = true;
            lblSoTK.Location = new Point(14, 34);
            lblSoTK.Name = "lblSoTK";
            lblSoTK.Size = new Size(37, 15);
            lblSoTK.TabIndex = 0;
            lblSoTK.Text = "Số TK";
            // 
            // cboSoTK
            // 
            cboSoTK.DropDownStyle = ComboBoxStyle.DropDownList;
            cboSoTK.FormattingEnabled = true;
            cboSoTK.Location = new Point(86, 30);
            cboSoTK.Name = "cboSoTK";
            cboSoTK.Size = new Size(188, 23);
            cboSoTK.TabIndex = 1;
            // 
            // lblLoaiGD
            // 
            lblLoaiGD.AutoSize = true;
            lblLoaiGD.Location = new Point(14, 72);
            lblLoaiGD.Name = "lblLoaiGD";
            lblLoaiGD.Size = new Size(23, 15);
            lblLoaiGD.TabIndex = 2;
            lblLoaiGD.Text = "GD";
            // 
            // cboLoaiGD
            // 
            cboLoaiGD.DropDownStyle = ComboBoxStyle.DropDownList;
            cboLoaiGD.FormattingEnabled = true;
            cboLoaiGD.Items.AddRange(new object[] { "Nhận tiền", "Rút tiền" });
            cboLoaiGD.Location = new Point(86, 68);
            cboLoaiGD.Name = "cboLoaiGD";
            cboLoaiGD.Size = new Size(188, 23);
            cboLoaiGD.TabIndex = 3;
            // 
            // lblSoTien
            // 
            lblSoTien.AutoSize = true;
            lblSoTien.Location = new Point(14, 110);
            lblSoTien.Name = "lblSoTien";
            lblSoTien.Size = new Size(49, 15);
            lblSoTien.TabIndex = 4;
            lblSoTien.Text = "Số Tiền:";
            // 
            // txtSoTien
            // 
            txtSoTien.Location = new Point(86, 106);
            txtSoTien.Name = "txtSoTien";
            txtSoTien.Size = new Size(188, 23);
            txtSoTien.TabIndex = 5;
            // 
            // lblNoiDung
            // 
            lblNoiDung.AutoSize = true;
            lblNoiDung.Location = new Point(14, 148);
            lblNoiDung.Name = "lblNoiDung";
            lblNoiDung.Size = new Size(57, 15);
            lblNoiDung.TabIndex = 6;
            lblNoiDung.Text = "Nội dung";
            // 
            // txtNoiDung
            // 
            txtNoiDung.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            txtNoiDung.Location = new Point(86, 144);
            txtNoiDung.Multiline = true;
            txtNoiDung.Name = "txtNoiDung";
            txtNoiDung.ScrollBars = ScrollBars.Vertical;
            txtNoiDung.Size = new Size(188, 156);
            txtNoiDung.TabIndex = 7;
            // 
            // btnThem
            // 
            btnThem.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnThem.Location = new Point(86, 316);
            btnThem.Name = "btnThem";
            btnThem.Size = new Size(95, 32);
            btnThem.TabIndex = 8;
            btnThem.Text = "Thêm";
            btnThem.UseVisualStyleBackColor = true;
            btnThem.Click += btnThem_Click;
            // 
            // dgvGiaoDich
            // 
            dgvGiaoDich.AllowUserToAddRows = false;
            dgvGiaoDich.AllowUserToDeleteRows = false;
            dgvGiaoDich.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvGiaoDich.AutoGenerateColumns = false;
            dgvGiaoDich.BackgroundColor = SystemColors.AppWorkspace;
            dgvGiaoDich.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvGiaoDich.Columns.AddRange(new DataGridViewColumn[]
            {
                colId,
                colLoaiGD,
                colSoTien,
                colNoiDung
            });
            dgvGiaoDich.Location = new Point(320, 88);
            dgvGiaoDich.MultiSelect = false;
            dgvGiaoDich.Name = "dgvGiaoDich";
            dgvGiaoDich.ReadOnly = true;
            dgvGiaoDich.RowHeadersWidth = 30;
            dgvGiaoDich.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvGiaoDich.Size = new Size(504, 362);
            dgvGiaoDich.TabIndex = 3;
            dgvGiaoDich.CellClick += dgvGiaoDich_CellClick;
            // 
            // colId
            // 
            colId.DataPropertyName = "Id";
            colId.HeaderText = "ID";
            colId.Name = "colId";
            colId.ReadOnly = true;
            colId.Width = 55;
            // 
            // colLoaiGD
            // 
            colLoaiGD.DataPropertyName = "LoaiGD";
            colLoaiGD.HeaderText = "Loại GD";
            colLoaiGD.Name = "colLoaiGD";
            colLoaiGD.ReadOnly = true;
            colLoaiGD.Width = 95;
            // 
            // colSoTien
            // 
            colSoTien.DataPropertyName = "SoTienHienThi";
            colSoTien.HeaderText = "Số Tiền";
            colSoTien.Name = "colSoTien";
            colSoTien.ReadOnly = true;
            colSoTien.Width = 95;
            // 
            // colNoiDung
            // 
            colNoiDung.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            colNoiDung.DataPropertyName = "NoiDung";
            colNoiDung.HeaderText = "Nội Dung";
            colNoiDung.Name = "colNoiDung";
            colNoiDung.ReadOnly = true;
            // 
            // frmQuanLyGiaoDich
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(840, 470);
            Controls.Add(dgvGiaoDich);
            Controls.Add(grpThongTinGiaoDich);
            Controls.Add(lblTieuDe);
            Controls.Add(menuStrip1);
            Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point);
            MainMenuStrip = menuStrip1;
            MinimumSize = new Size(760, 440);
            Name = "frmQuanLyGiaoDich";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Quản lý giao dịch";
            Load += frmQuanLyGiaoDich_Load;
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            grpThongTinGiaoDich.ResumeLayout(false);
            grpThongTinGiaoDich.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvGiaoDich).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MenuStrip menuStrip1 = null!;
        private ToolStripMenuItem mnuChucNang = null!;
        private ToolStripMenuItem mnuGiaoDichGuiTien = null!;
        private ToolStripMenuItem mnuSoDuCuoiKy = null!;
        private ToolStripSeparator toolStripSeparator1 = null!;
        private ToolStripMenuItem mnuXuatBaoCao = null!;
        private Label lblTieuDe = null!;
        private GroupBox grpThongTinGiaoDich = null!;
        private Label lblSoTK = null!;
        private ComboBox cboSoTK = null!;
        private Label lblLoaiGD = null!;
        private ComboBox cboLoaiGD = null!;
        private Label lblSoTien = null!;
        private TextBox txtSoTien = null!;
        private Label lblNoiDung = null!;
        private TextBox txtNoiDung = null!;
        private Button btnThem = null!;
        private DataGridView dgvGiaoDich = null!;
        private DataGridViewTextBoxColumn colId = null!;
        private DataGridViewTextBoxColumn colLoaiGD = null!;
        private DataGridViewTextBoxColumn colSoTien = null!;
        private DataGridViewTextBoxColumn colNoiDung = null!;
    }
}
