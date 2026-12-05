namespace Buoi3_24800600042_NguyenHuuAnh
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private bool KiemTraDuLieu(out string hoLot, out string ten, out string soDienThoai)
        {
            hoLot = txtHoLot.Text.Trim();
            ten = txtTen.Text.Trim();
            soDienThoai = txtSoDienThoai.Text.Trim();

            if (hoLot.Length == 0 || ten.Length == 0 || soDienThoai.Length == 0)
            {
                MessageBox.Show("Vui lòng nhập đủ thông tin liên hệ.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            return true;
        }

        private void LamTrongONhap()
        {
            txtHoLot.Text = string.Empty;
            txtTen.Text = string.Empty;
            txtSoDienThoai.Text = string.Empty;
            txtHoLot.Focus();
        }

        private void btnThemMoi_Click(object sender, EventArgs e)
        {
            if (!KiemTraDuLieu(out string hoLot, out string ten, out string soDienThoai))
            {
                return;
            }

            ListViewItem dongMoi = new ListViewItem(hoLot);
            dongMoi.SubItems.Add(ten);
            dongMoi.SubItems.Add(soDienThoai);
            lvDanhBa.Items.Add(dongMoi);
            LamTrongONhap();
        }

        private void btnCapNhat_Click(object sender, EventArgs e)
        {
            if (lvDanhBa.SelectedItems.Count == 0)
            {
                MessageBox.Show("Hãy chọn liên hệ cần sửa.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (!KiemTraDuLieu(out string hoLot, out string ten, out string soDienThoai))
            {
                return;
            }

            ListViewItem dongDangChon = lvDanhBa.SelectedItems[0];
            dongDangChon.Text = hoLot;
            dongDangChon.SubItems[1].Text = ten;
            dongDangChon.SubItems[2].Text = soDienThoai;
            LamTrongONhap();
        }

        private void btnXoaDong_Click(object sender, EventArgs e)
        {
            if (lvDanhBa.SelectedItems.Count == 0)
            {
                MessageBox.Show("Hãy chọn liên hệ cần xóa.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            DialogResult ketQua = MessageBox.Show(
                "Bạn có chắc muốn xóa liên hệ này không?",
                "Xác nhận xóa",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (ketQua == DialogResult.Yes)
            {
                lvDanhBa.Items.Remove(lvDanhBa.SelectedItems[0]);
                LamTrongONhap();
            }
        }

        private void lvDanhBa_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lvDanhBa.SelectedItems.Count == 0)
            {
                return;
            }

            ListViewItem dongDangChon = lvDanhBa.SelectedItems[0];
            txtHoLot.Text = dongDangChon.Text;
            txtTen.Text = dongDangChon.SubItems[1].Text;
            txtSoDienThoai.Text = dongDangChon.SubItems[2].Text;
        }
    }
}
