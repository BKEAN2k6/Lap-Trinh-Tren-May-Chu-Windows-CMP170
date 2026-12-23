namespace NHA_QLTK.BLL.DTOs
{
    public class NhaSaoKeReportRowDto
    {
        public int Id { get; set; }
        public int SoTien { get; set; }
        public string NoiDung { get; set; } = string.Empty;
    }

    public class NhaSaoKeDto
    {
        public string STK { get; set; } = string.Empty;
        public string TenNH { get; set; } = string.Empty;
        public decimal SoDuDauKy { get; set; }
        public decimal SoDuCuoiKy { get; set; }
        public List<NhaGiaoDichHienThiDto> DanhSachGiaoDich { get; set; } = new List<NhaGiaoDichHienThiDto>();
        public List<NhaSaoKeReportRowDto> DanhSachBaoCao { get; set; } = new List<NhaSaoKeReportRowDto>();
    }
}
