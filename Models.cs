using System.ComponentModel.DataAnnotations;

namespace QuanLySinhVien.DAL
{
    public class Khoa
    {
        [Key]
        [Required]
        [MaxLength(50)]
        public string MaKhoa { get; set; } = string.Empty;

        [Required]
        [MaxLength(100)]
        public string TenKhoa { get; set; } = string.Empty;
    }

    public class ChuyenNganh
    {
        [Key]
        public int IdChuyenNganh { get; set; }

        [Required]
        [MaxLength(100)]
        public string TenChuyenNganh { get; set; } = string.Empty;

        [Required]
        [MaxLength(50)]
        public string MaKhoa { get; set; } = string.Empty;
    }

    public class SinhVien
    {
        [Key]
        [Required]
        [MaxLength(20)]
        public string MaSV { get; set; } = string.Empty;

        [Required]
        [MaxLength(100)]
        public string HoTen { get; set; } = string.Empty;

        public DateTime NgaySinh { get; set; }

        [MaxLength(5)]
        public string GioiTinh { get; set; } = "Nam";

        [MaxLength(50)]
        public string Lop { get; set; } = string.Empty;

        public double Diem { get; set; }
    }

    public class DangKy
    {
        [Key]
        public int IdDangKy { get; set; }

        [Required]
        [MaxLength(20)]
        public string MaSV { get; set; } = string.Empty;

        [Required]
        public int IdChuyenNganh { get; set; }

        public DateTime NgayDangKy { get; set; }
    }
}
