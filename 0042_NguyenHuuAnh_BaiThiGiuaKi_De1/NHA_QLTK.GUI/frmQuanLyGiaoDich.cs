using System.Text;
using NHA_QLTK.BLL;
using NHA_QLTK.BLL.DTOs;

namespace NHA_QLTK.GUI
{
    public partial class frmQuanLyGiaoDich : Form
    {
        private readonly NhaTaiKhoanService _nhaTaiKhoanService = new NhaTaiKhoanService();
        private readonly NhaGiaoDichService _nhaGiaoDichService = new NhaGiaoDichService();

        public frmQuanLyGiaoDich()
        {
            InitializeComponent();
        }

        private void frmQuanLyGiaoDich_Load(object sender, EventArgs e)
        {
            try
            {
                NhaNapDanhSachTaiKhoan();
                NhaNapTatCaGiaoDich();
                NhaDatLaiFormMacDinh();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Lỗi khi tải dữ liệu: {ex.Message}",
                    "Lỗi kết nối CSDL",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void NhaNapDanhSachTaiKhoan()
        {
            var dsTaiKhoan = _nhaTaiKhoanService.NhaLayDanhSachTaiKhoan();
            cboSoTK.DataSource = dsTaiKhoan;
            cboSoTK.DisplayMember = nameof(NhaTaiKhoanDto.STK);
            cboSoTK.ValueMember = nameof(NhaTaiKhoanDto.STK);

            if (cboSoTK.Items.Count > 0)
            {
                cboSoTK.SelectedIndex = 0;
            }
        }

        private void NhaNapTatCaGiaoDich()
        {
            var dsGiaoDich = _nhaGiaoDichService.NhaLayTatCaGiaoDich();
            dgvGiaoDich.DataSource = dsGiaoDich;
        }

        private void NhaDatLaiFormMacDinh()
        {
            if (cboSoTK.Items.Count > 0)
            {
                cboSoTK.SelectedIndex = 0;
            }

            if (cboLoaiGD.Items.Count > 0)
            {
                cboLoaiGD.SelectedIndex = 0;
            }

            txtSoTien.Clear();
            txtNoiDung.Clear();
        }

        private void dgvGiaoDich_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if (e.RowIndex < 0 || e.RowIndex >= dgvGiaoDich.Rows.Count)
                {
                    return;
                }

                if (dgvGiaoDich.Rows[e.RowIndex].DataBoundItem is NhaGiaoDichHienThiDto giaoDichDangChon)
                {
                    cboSoTK.SelectedValue = giaoDichDangChon.STK;
                    cboLoaiGD.SelectedItem = giaoDichDangChon.LoaiGD;
                    txtSoTien.Text = giaoDichDangChon.SoTienHienThi.ToString();
                    txtNoiDung.Text = giaoDichDangChon.NoiDung;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Lỗi khi chọn dòng giao dịch: {ex.Message}",
                    "Lỗi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            try
            {
                string? soTaiKhoanChon = cboSoTK.SelectedValue?.ToString();
                string? loaiGiaoDichChon = cboLoaiGD.SelectedItem?.ToString();

                var ketQuaXuLy = _nhaGiaoDichService.NhaThemGiaoDichMoi(
                    soTaiKhoanChon,
                    loaiGiaoDichChon,
                    txtSoTien.Text,
                    txtNoiDung.Text);

                if (!ketQuaXuLy.ThanhCong)
                {
                    MessageBox.Show(
                        ketQuaXuLy.ThongBao,
                        "Thông báo",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    txtSoTien.Focus();
                    return;
                }

                MessageBox.Show(
                    ketQuaXuLy.ThongBao,
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                NhaNapTatCaGiaoDich();
                NhaDatLaiFormMacDinh();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Lỗi khi thêm giao dịch: {ex.Message}",
                    "Lỗi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void mnuGiaoDichGuiTien_Click(object sender, EventArgs e)
        {
            try
            {
                var dsGiaoDichGuiTien = _nhaGiaoDichService.NhaLayDanhSachGiaoDichGuiTien();
                dgvGiaoDich.DataSource = dsGiaoDichGuiTien;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Lỗi khi lọc giao dịch gửi tiền: {ex.Message}",
                    "Lỗi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void mnuSoDuCuoiKy_Click(object sender, EventArgs e)
        {
            try
            {
                var dsSoDuCuoiKy = _nhaTaiKhoanService.NhaLayDanhSachSoDuCuoiKy();
                var noiDungThongBao = new StringBuilder();
                noiDungThongBao.AppendLine("Số dư cuối kỳ:");
                foreach (var mucSoDu in dsSoDuCuoiKy)
                {
                    noiDungThongBao.AppendLine($"{mucSoDu.STT}. TK {mucSoDu.STK} - SDCK: {mucSoDu.SoDuCuoiKy:0.##}");
                }

                MessageBox.Show(
                    noiDungThongBao.ToString().TrimEnd(),
                    "Số dư cuối kỳ",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Lỗi khi tính số dư cuối kỳ: {ex.Message}",
                    "Lỗi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void mnuXuatBaoCao_Click(object sender, EventArgs e)
        {
            try
            {
                using var formSaoKe = new frmSaoKe();
                formSaoKe.ShowDialog(this);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Lỗi khi mở form báo cáo sao kê: {ex.Message}",
                    "Lỗi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
    }
}
