using NHA_QLTK.BLL.DTOs;
using NHA_QLTK.DAL;
using NHA_QLTK.DAL.Models;

namespace NHA_QLTK.BLL
{
    public class NhaGiaoDichService
    {
        public const string LoaiNhanTien = "Nhận tiền";
        public const string LoaiRutTien = "Rút tiền";

        private const int HanMucToiThieu = 1;
        private const int HanMucToiDa = 100000000;

        private readonly NhaGiaoDichRepository _nhaGiaoDichRepo = new NhaGiaoDichRepository();
        private readonly NhaTaiKhoanService _nhaTaiKhoanService = new NhaTaiKhoanService();

        public List<NhaGiaoDichHienThiDto> NhaLayTatCaGiaoDich()
        {
            return _nhaGiaoDichRepo.LayTatCaGiaoDich()
                .Select(NhaChuyenDoiSangDto)
                .ToList();
        }

        public List<NhaGiaoDichHienThiDto> NhaLayDanhSachGiaoDichGuiTien()
        {
            return _nhaGiaoDichRepo.LayGiaoDichGuiTien()
                .Select(NhaChuyenDoiSangDto)
                .ToList();
        }

        public NhaKetQuaXuLyDto NhaThemGiaoDichMoi(string? soTaiKhoan, string? loaiGiaoDich, string? chuoiSoTien, string? noiDungGiaoDich)
        {
            if (string.IsNullOrWhiteSpace(soTaiKhoan))
            {
                return NhaKetQuaXuLyDto.TaoLoi("Vui lòng chọn số tài khoản!");
            }

            if (string.IsNullOrWhiteSpace(chuoiSoTien) ||
                !int.TryParse(chuoiSoTien.Trim(), out int soTienNhap) ||
                soTienNhap < HanMucToiThieu ||
                soTienNhap > HanMucToiDa)
            {
                return NhaKetQuaXuLyDto.TaoLoi("Vui lòng nhập số tiền từ 1-100000000!");
            }

            if (loaiGiaoDich != LoaiNhanTien && loaiGiaoDich != LoaiRutTien)
            {
                return NhaKetQuaXuLyDto.TaoLoi("Vui lòng chọn loại giao dịch hợp lệ!");
            }

            int soTienLuuDb = soTienNhap;
            if (loaiGiaoDich == LoaiRutTien)
            {
                decimal soDuHienTai = _nhaTaiKhoanService.NhaTinhSoDuCuoiKy(soTaiKhoan);
                if (soTienNhap > soDuHienTai)
                {
                    return NhaKetQuaXuLyDto.TaoLoi("Tài khoản không đủ số tiền để rút!");
                }

                soTienLuuDb = -soTienNhap;
            }

            string? noiDungChuanHoa = string.IsNullOrWhiteSpace(noiDungGiaoDich) ? null : noiDungGiaoDich.Trim();
            if (noiDungChuanHoa != null && noiDungChuanHoa.Length > 255)
            {
                return NhaKetQuaXuLyDto.TaoLoi("Nội dung giao dịch không được vượt quá 255 ký tự!");
            }

            var giaoDichMoi = new GiaoDich
            {
                STK = soTaiKhoan.Trim(),
                SoTien = soTienLuuDb,
                NoiDung = noiDungChuanHoa
            };

            _nhaGiaoDichRepo.ThemGiaoDich(giaoDichMoi);
            return NhaKetQuaXuLyDto.TaoThanhCong("Thêm mới giao dịch thành công!");
        }

        private static NhaGiaoDichHienThiDto NhaChuyenDoiSangDto(GiaoDich giaoDich)
        {
            return new NhaGiaoDichHienThiDto
            {
                Id = giaoDich.Id,
                LoaiGD = giaoDich.SoTien > 0 ? LoaiNhanTien : LoaiRutTien,
                SoTienHienThi = Math.Abs(giaoDich.SoTien),
                SoTienGoc = giaoDich.SoTien,
                NoiDung = giaoDich.NoiDung ?? string.Empty,
                STK = giaoDich.STK
            };
        }
    }
}
