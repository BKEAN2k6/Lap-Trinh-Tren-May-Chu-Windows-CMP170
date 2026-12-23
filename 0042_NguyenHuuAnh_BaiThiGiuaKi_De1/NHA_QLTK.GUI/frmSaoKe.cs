using Microsoft.Reporting.WinForms;
using NHA_QLTK.BLL;
using NHA_QLTK.BLL.DTOs;

namespace NHA_QLTK.GUI
{
    public partial class frmSaoKe : Form
    {
        private readonly NhaTaiKhoanService _nhaTaiKhoanService = new NhaTaiKhoanService();
        private readonly ReportViewer _nhaReportViewer;

        public frmSaoKe()
        {
            InitializeComponent();

            _nhaReportViewer = new ReportViewer
            {
                Dock = DockStyle.Fill
            };
            pnlReportContainer.Controls.Add(_nhaReportViewer);
        }

        private void frmSaoKe_Load(object sender, EventArgs e)
        {
            try
            {
                var dsTaiKhoan = _nhaTaiKhoanService.NhaLayDanhSachTaiKhoan();
                cboSoTK.DataSource = dsTaiKhoan;
                cboSoTK.DisplayMember = nameof(NhaTaiKhoanDto.STK);
                cboSoTK.ValueMember = nameof(NhaTaiKhoanDto.STK);

                if (cboSoTK.Items.Count > 0)
                {
                    cboSoTK.SelectedIndex = 0;
                    NhaHienThiBaoCaoSaoKe();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Lỗi khi tải danh sách tài khoản: {ex.Message}",
                    "Lỗi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void btnXem_Click(object sender, EventArgs e)
        {
            try
            {
                NhaHienThiBaoCaoSaoKe();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Lỗi khi xuất báo cáo sao kê: {ex.Message}",
                    "Lỗi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void NhaHienThiBaoCaoSaoKe()
        {
            string? soTaiKhoanChon = cboSoTK.SelectedValue?.ToString();
            if (string.IsNullOrWhiteSpace(soTaiKhoanChon))
            {
                MessageBox.Show(
                    "Vui lòng chọn số tài khoản!",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            var duLieuSaoKe = _nhaTaiKhoanService.NhaLayDuLieuSaoKe(soTaiKhoanChon);
            if (duLieuSaoKe == null)
            {
                MessageBox.Show(
                    "Không tìm thấy dữ liệu sao kê cho tài khoản này!",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            _nhaReportViewer.Reset();
            _nhaReportViewer.LocalReport.ReportEmbeddedResource = "NHA_QLTK.GUI.Reports.rptSaoKe.rdlc";

            var nguonDuLieuBaoCao = new ReportDataSource("dsGiaoDich", duLieuSaoKe.DanhSachBaoCao);
            _nhaReportViewer.LocalReport.DataSources.Clear();
            _nhaReportViewer.LocalReport.DataSources.Add(nguonDuLieuBaoCao);

            var thamSoBaoCao = new[]
            {
                new ReportParameter("pTenNH", duLieuSaoKe.TenNH),
                new ReportParameter("pSTK", duLieuSaoKe.STK)
            };
            _nhaReportViewer.LocalReport.SetParameters(thamSoBaoCao);

            _nhaReportViewer.RefreshReport();
        }
    }
}
