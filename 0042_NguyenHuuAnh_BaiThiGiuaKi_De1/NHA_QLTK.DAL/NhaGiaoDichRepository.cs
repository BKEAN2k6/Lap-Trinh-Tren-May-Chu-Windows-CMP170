using Microsoft.EntityFrameworkCore;
using NHA_QLTK.DAL.Models;

namespace NHA_QLTK.DAL
{
    public class NhaGiaoDichRepository
    {
        public List<GiaoDich> LayTatCaGiaoDich()
        {
            using var nhaDbContext = new QLTKContext();
            return nhaDbContext.GiaoDiches
                               .AsNoTracking()
                               .OrderBy(gd => gd.Id)
                               .ToList();
        }

        public List<GiaoDich> LayGiaoDichTheoSTK(string soTaiKhoan)
        {
            using var nhaDbContext = new QLTKContext();
            return nhaDbContext.GiaoDiches
                               .AsNoTracking()
                               .Where(gd => gd.STK == soTaiKhoan)
                               .OrderBy(gd => gd.Id)
                               .ToList();
        }

        public List<GiaoDich> LayGiaoDichGuiTien()
        {
            using var nhaDbContext = new QLTKContext();
            return nhaDbContext.GiaoDiches
                               .AsNoTracking()
                               .Where(gd => gd.SoTien > 0)
                               .OrderBy(gd => gd.Id)
                               .ToList();
        }

        public void ThemGiaoDich(GiaoDich giaoDichMoi)
        {
            using var nhaDbContext = new QLTKContext();
            nhaDbContext.GiaoDiches.Add(giaoDichMoi);
            nhaDbContext.SaveChanges();
        }

        public void CapNhatGiaoDich(GiaoDich giaoDichCapNhat)
        {
            using var nhaDbContext = new QLTKContext();
            nhaDbContext.GiaoDiches.Update(giaoDichCapNhat);
            nhaDbContext.SaveChanges();
        }
    }
}
