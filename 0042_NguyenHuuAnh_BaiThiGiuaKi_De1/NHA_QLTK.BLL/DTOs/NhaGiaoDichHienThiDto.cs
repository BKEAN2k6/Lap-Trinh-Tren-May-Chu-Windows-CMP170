namespace NHA_QLTK.BLL.DTOs
{
    public class NhaGiaoDichHienThiDto
    {
        public int Id { get; set; }
        public string LoaiGD { get; set; } = string.Empty;
        public int SoTienHienThi { get; set; }
        public int SoTienGoc { get; set; }
        public string NoiDung { get; set; } = string.Empty;
        public string STK { get; set; } = string.Empty;
    }
}
