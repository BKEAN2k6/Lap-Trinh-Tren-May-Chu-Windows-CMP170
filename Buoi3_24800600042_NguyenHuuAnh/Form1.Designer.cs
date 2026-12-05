namespace Buoi3_24800600042_NguyenHuuAnh
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null)
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            lvDanhBa = new ListView();
            colHoLot = new ColumnHeader();
            colTen = new ColumnHeader();
            colSoDienThoai = new ColumnHeader();
            groupThongTin = new GroupBox();
            txtSoDienThoai = new TextBox();
            txtTen = new TextBox();
            txtHoLot = new TextBox();
            lblSoDienThoai = new Label();
            lblTen = new Label();
            lblHoLot = new Label();
            btnThemMoi = new Button();
            btnCapNhat = new Button();
            btnXoaDong = new Button();
            groupThongTin.SuspendLayout();
            SuspendLayout();
            // 
            // lvDanhBa
            // 
            lvDanhBa.Columns.AddRange(new ColumnHeader[] { colHoLot, colTen, colSoDienThoai });
            lvDanhBa.FullRowSelect = true;
            lvDanhBa.GridLines = true;
            lvDanhBa.Location = new Point(22, 70);
            lvDanhBa.MultiSelect = false;
            lvDanhBa.Name = "lvDanhBa";
            lvDanhBa.Size = new Size(469, 313);
            lvDanhBa.TabIndex = 1;
            lvDanhBa.UseCompatibleStateImageBehavior = false;
            lvDanhBa.View = View.Details;
            lvDanhBa.SelectedIndexChanged += lvDanhBa_SelectedIndexChanged;
            // 
            // colHoLot
            // 
            colHoLot.Text = "Họ lót";
            colHoLot.Width = 170;
            // 
            // colTen
            // 
            colTen.Text = "Tên";
            colTen.Width = 110;
            // 
            // colSoDienThoai
            // 
            colSoDienThoai.Text = "Số điện thoại";
            colSoDienThoai.Width = 180;
            // 
            // groupThongTin
            // 
            groupThongTin.Controls.Add(txtSoDienThoai);
            groupThongTin.Controls.Add(txtTen);
            groupThongTin.Controls.Add(txtHoLot);
            groupThongTin.Controls.Add(lblSoDienThoai);
            groupThongTin.Controls.Add(lblTen);
            groupThongTin.Controls.Add(lblHoLot);
            groupThongTin.Location = new Point(519, 70);
            groupThongTin.Name = "groupThongTin";
            groupThongTin.Size = new Size(301, 217);
            groupThongTin.TabIndex = 2;
            groupThongTin.TabStop = false;
            groupThongTin.Text = "Thông tin liên hệ";
            // 
            // txtSoDienThoai
            // 
            txtSoDienThoai.Location = new Point(23, 168);
            txtSoDienThoai.Name = "txtSoDienThoai";
            txtSoDienThoai.Size = new Size(254, 27);
            txtSoDienThoai.TabIndex = 5;
            // 
            // txtTen
            // 
            txtTen.Location = new Point(23, 111);
            txtTen.Name = "txtTen";
            txtTen.Size = new Size(254, 27);
            txtTen.TabIndex = 3;
            // 
            // txtHoLot
            // 
            txtHoLot.Location = new Point(23, 55);
            txtHoLot.Name = "txtHoLot";
            txtHoLot.Size = new Size(254, 27);
            txtHoLot.TabIndex = 1;
            // 
            // lblSoDienThoai
            // 
            lblSoDienThoai.AutoSize = true;
            lblSoDienThoai.Location = new Point(23, 145);
            lblSoDienThoai.Name = "lblSoDienThoai";
            lblSoDienThoai.Size = new Size(97, 20);
            lblSoDienThoai.TabIndex = 4;
            lblSoDienThoai.Text = "Số điện thoại";
            // 
            // lblTen
            // 
            lblTen.AutoSize = true;
            lblTen.Location = new Point(23, 88);
            lblTen.Name = "lblTen";
            lblTen.Size = new Size(32, 20);
            lblTen.TabIndex = 2;
            lblTen.Text = "Tên";
            // 
            // lblHoLot
            // 
            lblHoLot.AutoSize = true;
            lblHoLot.Location = new Point(23, 32);
            lblHoLot.Name = "lblHoLot";
            lblHoLot.Size = new Size(51, 20);
            lblHoLot.TabIndex = 0;
            lblHoLot.Text = "Họ lót";
            // 
            // btnThemMoi
            // 
            btnThemMoi.Location = new Point(519, 319);
            btnThemMoi.Name = "btnThemMoi";
            btnThemMoi.Size = new Size(92, 37);
            btnThemMoi.TabIndex = 3;
            btnThemMoi.Text = "Thêm";
            btnThemMoi.UseVisualStyleBackColor = true;
            btnThemMoi.Click += btnThemMoi_Click;
            // 
            // btnCapNhat
            // 
            btnCapNhat.Location = new Point(621, 319);
            btnCapNhat.Name = "btnCapNhat";
            btnCapNhat.Size = new Size(92, 37);
            btnCapNhat.TabIndex = 4;
            btnCapNhat.Text = "Sửa";
            btnCapNhat.UseVisualStyleBackColor = true;
            btnCapNhat.Click += btnCapNhat_Click;
            // 
            // btnXoaDong
            // 
            btnXoaDong.Location = new Point(723, 319);
            btnXoaDong.Name = "btnXoaDong";
            btnXoaDong.Size = new Size(97, 37);
            btnXoaDong.TabIndex = 5;
            btnXoaDong.Text = "Xóa";
            btnXoaDong.UseVisualStyleBackColor = true;
            btnXoaDong.Click += btnXoaDong_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(842, 407);
            Controls.Add(btnXoaDong);
            Controls.Add(btnCapNhat);
            Controls.Add(btnThemMoi);
            Controls.Add(groupThongTin);
            Controls.Add(lvDanhBa);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Đây là form đăng nhập";
            groupThongTin.ResumeLayout(false);
            groupThongTin.PerformLayout();
            ResumeLayout(false);
        }
        private ListView lvDanhBa;
        private ColumnHeader colHoLot;
        private ColumnHeader colTen;
        private ColumnHeader colSoDienThoai;
        private GroupBox groupThongTin;
        private TextBox txtSoDienThoai;
        private TextBox txtTen;
        private TextBox txtHoLot;
        private Label lblSoDienThoai;
        private Label lblTen;
        private Label lblHoLot;
        private Button btnThemMoi;
        private Button btnCapNhat;
        private Button btnXoaDong;
    }
}
