using QuanLySinhVien.DAL;

namespace QuanLySinhVien.BLL
{
    public class ChuyenNganhBLL
    {
        private readonly ChuyenNganhDAL dal = new();

        public List<ChuyenNganh> LayDanhSach() => dal.LayDanhSach();

        public List<ChuyenNganh> LayTheoKhoa(string maKhoa) => dal.LayTheoKhoa(maKhoa);

        public void Them(ChuyenNganh cn)
        {
            if (string.IsNullOrWhiteSpace(cn.TenChuyenNganh))
                throw new ArgumentException("Tên chuyên ngành không được để trống.");

            dal.Them(cn);
        }

        public bool CapNhat(int id, ChuyenNganh cn)
        {
            if (string.IsNullOrWhiteSpace(cn.TenChuyenNganh))
                throw new ArgumentException("Tên chuyên ngành không được để trống.");

            return dal.CapNhat(id, cn);
        }

        public bool Xoa(int id) => dal.Xoa(id);
    }

    public class KhoaBLL
    {
        private readonly KhoaDAL dal = new();

        public List<Khoa> LayDanhSach() => dal.LayDanhSach();
    }

    public class DangKyBLL
    {
        private readonly DangKyDAL dal = new();

        public List<DangKy> LayDanhSach() => dal.LayDanhSach();

        public void Them(DangKy dk) => dal.Them(dk);

        public bool Xoa(int id) => dal.Xoa(id);
    }
}
