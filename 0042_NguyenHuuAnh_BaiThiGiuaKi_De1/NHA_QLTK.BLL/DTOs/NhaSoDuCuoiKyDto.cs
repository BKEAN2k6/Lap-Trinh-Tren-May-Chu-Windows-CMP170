namespace NHA_QLTK.BLL.DTOs
{
    public class NhaSoDuCuoiKyDto
    {
        public int STT { get; set; }
        public string STK { get; set; } = string.Empty;
        public string TenNH { get; set; } = string.Empty;
        public decimal SoDuDauKy { get; set; }
        public decimal SoDuCuoiKy { get; set; }
    }
}
