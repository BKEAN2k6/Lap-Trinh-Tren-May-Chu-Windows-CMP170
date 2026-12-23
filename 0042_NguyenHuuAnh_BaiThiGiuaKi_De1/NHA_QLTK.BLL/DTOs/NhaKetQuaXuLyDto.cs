namespace NHA_QLTK.BLL.DTOs
{
    public class NhaKetQuaXuLyDto
    {
        public bool ThanhCong { get; set; }
        public string ThongBao { get; set; } = string.Empty;

        public static NhaKetQuaXuLyDto TaoThanhCong(string thongBao) => new NhaKetQuaXuLyDto
        {
            ThanhCong = true,
            ThongBao = thongBao
        };

        public static NhaKetQuaXuLyDto TaoLoi(string thongBao) => new NhaKetQuaXuLyDto
        {
            ThanhCong = false,
            ThongBao = thongBao
        };
    }
}
