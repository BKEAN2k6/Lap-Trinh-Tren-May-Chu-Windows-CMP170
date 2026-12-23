using Microsoft.EntityFrameworkCore;
using NHA_QLTK.DAL.Models;

namespace NHA_QLTK.DAL
{
    public class NhaTaiKhoanRepository
    {
        public List<TaiKhoan> LayDanhSachTaiKhoan()
        {
            using var nhaDbContext = new QLTKContext();
            return nhaDbContext.TaiKhoans
                               .AsNoTracking()
                               .OrderBy(tk => tk.STK)
                               .ToList();
        }

        public List<TaiKhoan> LayDanhSachTaiKhoanKemGiaoDich()
        {
            using var nhaDbContext = new QLTKContext();
            return nhaDbContext.TaiKhoans
                               .Include(tk => tk.GiaoDiches)
                               .AsNoTracking()
                               .OrderBy(tk => tk.STK)
                               .ToList();
        }

        public TaiKhoan? TimTaiKhoanTheoSTK(string soTaiKhoan)
        {
            using var nhaDbContext = new QLTKContext();
            return nhaDbContext.TaiKhoans
                               .Include(tk => tk.GiaoDiches)
                               .AsNoTracking()
                               .FirstOrDefault(tk => tk.STK == soTaiKhoan);
        }

        public void ThemTaiKhoan(TaiKhoan taiKhoanMoi)
        {
            using var nhaDbContext = new QLTKContext();
            nhaDbContext.TaiKhoans.Add(taiKhoanMoi);
            nhaDbContext.SaveChanges();
        }

        public void CapNhatTaiKhoan(TaiKhoan taiKhoanCapNhat)
        {
            using var nhaDbContext = new QLTKContext();
            nhaDbContext.TaiKhoans.Update(taiKhoanCapNhat);
            nhaDbContext.SaveChanges();
        }
    }
}
