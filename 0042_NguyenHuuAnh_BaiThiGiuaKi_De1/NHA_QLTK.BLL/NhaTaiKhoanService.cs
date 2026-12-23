using NHA_QLTK.BLL.DTOs;
using NHA_QLTK.DAL;

namespace NHA_QLTK.BLL
{
    public class NhaTaiKhoanService
    {
        private readonly NhaTaiKhoanRepository _nhaTaiKhoanRepo = new NhaTaiKhoanRepository();

        public List<NhaTaiKhoanDto> NhaLayDanhSachTaiKhoan()
        {
            return _nhaTaiKhoanRepo.LayDanhSachTaiKhoan()
                .Select(tk => new NhaTaiKhoanDto
                {
                    STK = tk.STK,
                    TenNH = tk.TenNH,
                    SoDuDauKy = tk.SoDuDauKy
                })
                .ToList();
        }

        public decimal NhaTinhSoDuCuoiKy(string soTaiKhoan)
        {
            var taiKhoan = _nhaTaiKhoanRepo.TimTaiKhoanTheoSTK(soTaiKhoan);
            if (taiKhoan == null)
            {
                throw new InvalidOperationException($"Không tìm thấy tài khoản {soTaiKhoan}.");
            }

            decimal tongPhatSinh = taiKhoan.GiaoDiches.Sum(gd => (decimal)gd.SoTien);
            return taiKhoan.SoDuDauKy + tongPhatSinh;
        }

        public List<NhaSoDuCuoiKyDto> NhaLayDanhSachSoDuCuoiKy()
        {
            var dsTaiKhoan = _nhaTaiKhoanRepo.LayDanhSachTaiKhoanKemGiaoDich();
            var dsKetQua = new List<NhaSoDuCuoiKyDto>();
            int soThuTu = 1;

            foreach (var taiKhoan in dsTaiKhoan)
            {
                decimal tongPhatSinh = taiKhoan.GiaoDiches.Sum(gd => (decimal)gd.SoTien);
                dsKetQua.Add(new NhaSoDuCuoiKyDto
                {
                    STT = soThuTu++,
                    STK = taiKhoan.STK,
                    TenNH = taiKhoan.TenNH,
                    SoDuDauKy = taiKhoan.SoDuDauKy,
                    SoDuCuoiKy = taiKhoan.SoDuDauKy + tongPhatSinh
                });
            }

            return dsKetQua;
        }

        public NhaSaoKeDto? NhaLayDuLieuSaoKe(string soTaiKhoan)
        {
            var taiKhoan = _nhaTaiKhoanRepo.TimTaiKhoanTheoSTK(soTaiKhoan);
            if (taiKhoan == null)
            {
                return null;
            }

            var dsGiaoDich = taiKhoan.GiaoDiches
                .OrderBy(gd => gd.Id)
                .ToList();

            decimal tongPhatSinh = dsGiaoDich.Sum(gd => (decimal)gd.SoTien);

            return new NhaSaoKeDto
            {
                STK = taiKhoan.STK,
                TenNH = taiKhoan.TenNH,
                SoDuDauKy = taiKhoan.SoDuDauKy,
                SoDuCuoiKy = taiKhoan.SoDuDauKy + tongPhatSinh,
                DanhSachGiaoDich = dsGiaoDich.Select(gd => new NhaGiaoDichHienThiDto
                {
                    Id = gd.Id,
                    LoaiGD = gd.SoTien > 0 ? NhaGiaoDichService.LoaiNhanTien : NhaGiaoDichService.LoaiRutTien,
                    SoTienHienThi = Math.Abs(gd.SoTien),
                    SoTienGoc = gd.SoTien,
                    NoiDung = gd.NoiDung ?? string.Empty,
                    STK = gd.STK
                }).ToList(),
                DanhSachBaoCao = dsGiaoDich.Select(gd => new NhaSaoKeReportRowDto
                {
                    Id = gd.Id,
                    SoTien = gd.SoTien,
                    NoiDung = gd.NoiDung ?? string.Empty
                }).ToList()
            };
        }
    }
}
