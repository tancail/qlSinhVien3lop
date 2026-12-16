using Microsoft.EntityFrameworkCore;

namespace QuanLySinhVien.DAL
{
    public class AppDbContext : DbContext
    {
        public DbSet<Khoa> Khoas => Set<Khoa>();
        public DbSet<ChuyenNganh> ChuyenNganhs => Set<ChuyenNganh>();
        public DbSet<SinhVien> SinhViens => Set<SinhVien>();
        public DbSet<DangKy> DangKys => Set<DangKy>();

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                optionsBuilder.UseSqlServer(
                    @"Server=.\SQLEXPRESS;Database=QuanLyChuyenNganh;" +
                    "Trusted_Connection=True;TrustServerCertificate=True;");
            }
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            var khoa = modelBuilder.Entity<Khoa>();
            khoa.ToTable("Khoas");
            khoa.HasKey(k => k.MaKhoa);
            khoa.Property(k => k.MaKhoa).HasColumnName("MaKhoa").IsRequired().HasMaxLength(50);
            khoa.Property(k => k.TenKhoa).HasColumnName("TenKhoa").IsRequired().HasMaxLength(100);

            var chuyenNganh = modelBuilder.Entity<ChuyenNganh>();
            chuyenNganh.ToTable("ChuyenNganhs");
            chuyenNganh.HasKey(cn => cn.IdChuyenNganh);
            chuyenNganh.Property(cn => cn.IdChuyenNganh).HasColumnName("IdChuyenNganh");
            chuyenNganh.Property(cn => cn.TenChuyenNganh).HasColumnName("TenChuyenNganh").IsRequired().HasMaxLength(100);
            chuyenNganh.Property(cn => cn.MaKhoa).HasColumnName("MaKhoa").IsRequired().HasMaxLength(50);

            var sinhVien = modelBuilder.Entity<SinhVien>();
            sinhVien.ToTable("SinhViens");
            sinhVien.HasKey(sv => sv.MaSV);
            sinhVien.Property(sv => sv.MaSV).HasColumnName("MaSV").IsRequired().HasMaxLength(20);
            sinhVien.Property(sv => sv.HoTen).HasColumnName("HoTen").IsRequired().HasMaxLength(100);
            sinhVien.Property(sv => sv.NgaySinh).HasColumnName("NgaySinh");
            sinhVien.Property(sv => sv.GioiTinh).HasColumnName("GioiTinh").HasMaxLength(5);
            sinhVien.Property(sv => sv.Lop).HasColumnName("Lop").HasMaxLength(50);
            sinhVien.Property(sv => sv.Diem).HasColumnName("Diem");

            var dangKy = modelBuilder.Entity<DangKy>();
            dangKy.ToTable("DangKys");
            dangKy.HasKey(dk => dk.IdDangKy);
            dangKy.Property(dk => dk.IdDangKy).HasColumnName("IdDangKy");
            dangKy.Property(dk => dk.MaSV).HasColumnName("MaSV").IsRequired().HasMaxLength(20);
            dangKy.Property(dk => dk.IdChuyenNganh).HasColumnName("IdChuyenNganh");
            dangKy.Property(dk => dk.NgayDangKy).HasColumnName("NgayDangKy");
        }
    }
}
