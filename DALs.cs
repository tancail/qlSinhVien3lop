using Microsoft.EntityFrameworkCore;

namespace QuanLySinhVien.DAL
{
    public class SinhVienDAL
    {
        public List<SinhVien> LayDanhSach()
        {
            using var db = new AppDbContext();
            db.Database.EnsureCreated();
            return db.SinhViens.AsNoTracking().OrderBy(sv => sv.MaSV).ToList();
        }

        public SinhVien? TimTheoMa(string maSV)
        {
            using var db = new AppDbContext();
            return db.SinhViens.AsNoTracking().FirstOrDefault(sv => sv.MaSV == maSV);
        }

        public void Them(SinhVien sv)
        {
            using var db = new AppDbContext();
            db.Database.EnsureCreated();
            db.SinhViens.Add(sv);
            db.SaveChanges();
        }

        public bool CapNhat(string maSVCu, SinhVien sv)
        {
            using var db = new AppDbContext();
            db.Database.EnsureCreated();
            var existing = db.SinhViens.FirstOrDefault(x => x.MaSV == maSVCu);
            if (existing == null) return false;

            existing.MaSV = sv.MaSV;
            existing.HoTen = sv.HoTen;
            existing.NgaySinh = sv.NgaySinh;
            existing.GioiTinh = sv.GioiTinh;
            existing.Lop = sv.Lop;
            existing.Diem = sv.Diem;
            db.SaveChanges();
            return true;
        }

        public bool Xoa(string maSV)
        {
            using var db = new AppDbContext();
            db.Database.EnsureCreated();
            var sv = db.SinhViens.FirstOrDefault(x => x.MaSV == maSV);
            if (sv == null) return false;

            db.SinhViens.Remove(sv);
            db.SaveChanges();
            return true;
        }
    }

    public class ChuyenNganhDAL
    {
        public List<ChuyenNganh> LayDanhSach()
        {
            using var db = new AppDbContext();
            db.Database.EnsureCreated();
            return db.ChuyenNganhs.AsNoTracking().OrderBy(cn => cn.IdChuyenNganh).ToList();
        }

        public List<ChuyenNganh> LayTheoKhoa(string maKhoa)
        {
            using var db = new AppDbContext();
            return db.ChuyenNganhs.Where(cn => cn.MaKhoa == maKhoa).AsNoTracking().ToList();
        }

        public ChuyenNganh? TimTheoId(int id)
        {
            using var db = new AppDbContext();
            return db.ChuyenNganhs.AsNoTracking().FirstOrDefault(cn => cn.IdChuyenNganh == id);
        }

        public void Them(ChuyenNganh cn)
        {
            using var db = new AppDbContext();
            db.Database.EnsureCreated();
            db.ChuyenNganhs.Add(cn);
            db.SaveChanges();
        }

        public bool CapNhat(int id, ChuyenNganh cn)
        {
            using var db = new AppDbContext();
            db.Database.EnsureCreated();
            var existing = db.ChuyenNganhs.FirstOrDefault(x => x.IdChuyenNganh == id);
            if (existing == null) return false;

            existing.TenChuyenNganh = cn.TenChuyenNganh;
            existing.MaKhoa = cn.MaKhoa;
            db.SaveChanges();
            return true;
        }

        public bool Xoa(int id)
        {
            using var db = new AppDbContext();
            db.Database.EnsureCreated();
            var cn = db.ChuyenNganhs.FirstOrDefault(x => x.IdChuyenNganh == id);
            if (cn == null) return false;

            db.ChuyenNganhs.Remove(cn);
            db.SaveChanges();
            return true;
        }
    }

    public class KhoaDAL
    {
        public List<Khoa> LayDanhSach()
        {
            using var db = new AppDbContext();
            db.Database.EnsureCreated();
            return db.Khoas.AsNoTracking().OrderBy(k => k.MaKhoa).ToList();
        }

        public Khoa? TimTheoMa(string maKhoa)
        {
            using var db = new AppDbContext();
            return db.Khoas.AsNoTracking().FirstOrDefault(k => k.MaKhoa == maKhoa);
        }

        public void Them(Khoa khoa)
        {
            using var db = new AppDbContext();
            db.Database.EnsureCreated();

            var existing = db.Khoas.FirstOrDefault(k => k.MaKhoa == khoa.MaKhoa);
            if (existing != null) return;

            db.Khoas.Add(khoa);
            db.SaveChanges();
        }
    }

    public class DangKyDAL
    {
        public List<DangKy> LayDanhSach()
        {
            using var db = new AppDbContext();
            db.Database.EnsureCreated();
            return db.DangKys.AsNoTracking().OrderBy(dk => dk.IdDangKy).ToList();
        }

        public DangKy? TimTheoId(int id)
        {
            using var db = new AppDbContext();
            return db.DangKys.AsNoTracking().FirstOrDefault(dk => dk.IdDangKy == id);
        }

        public void Them(DangKy dk)
        {
            using var db = new AppDbContext();
            db.Database.EnsureCreated();
            dk.NgayDangKy = DateTime.Now;
            db.DangKys.Add(dk);
            db.SaveChanges();
        }

        public bool Xoa(int id)
        {
            using var db = new AppDbContext();
            db.Database.EnsureCreated();
            var dk = db.DangKys.FirstOrDefault(x => x.IdDangKy == id);
            if (dk == null) return false;

            db.DangKys.Remove(dk);
            db.SaveChanges();
            return true;
        }
    }
}
