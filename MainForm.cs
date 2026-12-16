using QuanLySinhVien.DAL;

namespace QuanLySinhVien.UI
{
    public class MainForm : Form
    {
        private readonly SinhVienDAL dal = new();
        private readonly DataGridView grid = new();
        private readonly TextBox txtMaSV = new();
        private readonly TextBox txtHoTen = new();
        private readonly DateTimePicker dtpNgaySinh = new();
        private readonly ComboBox cbbGioiTinh = new();
        private readonly TextBox txtLop = new();
        private readonly TextBox txtDiem = new();
        private readonly Label lblTongSo = new();

        public MainForm()
        {
            Text = "Quản lý sinh viên";
            Size = new System.Drawing.Size(1200, 600);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = System.Drawing.Color.White;

            var lblTitle = new Label
            {
                Text = "QUẢN LÝ SINH VIÊN",
                Left = 400,
                Top = 15,
                Width = 400,
                Height = 40,
                Font = new System.Drawing.Font("Arial", 16, System.Drawing.FontStyle.Bold),
                ForeColor = System.Drawing.Color.RoyalBlue,
                TextAlign = ContentAlignment.MiddleCenter
            };

            var pnlLeft = new Panel { Left = 20, Top = 70, Width = 300, Height = 450, BorderStyle = BorderStyle.FixedSingle, BackColor = System.Drawing.Color.White };

            var lblThongTin = new Label { Text = "Thông Tin Sinh Viên", Left = 10, Top = 10, Width = 200, Font = new System.Drawing.Font("Arial", 10, System.Drawing.FontStyle.Bold), ForeColor = System.Drawing.Color.Black, BackColor = System.Drawing.Color.White };

            var lblMaSV = new Label { Text = "Mã SV:", Left = 10, Top = 40, Width = 100, ForeColor = System.Drawing.Color.Black, BackColor = System.Drawing.Color.White };
            txtMaSV.SetBounds(10, 65, 270, 25);
            txtMaSV.BorderStyle = BorderStyle.FixedSingle;
            txtMaSV.BackColor = System.Drawing.Color.White;
            txtMaSV.ForeColor = System.Drawing.Color.Black;

            var lblHoTen = new Label { Text = "Họ tên:", Left = 10, Top = 95, Width = 100, ForeColor = System.Drawing.Color.Black, BackColor = System.Drawing.Color.White };
            txtHoTen.SetBounds(10, 120, 270, 25);
            txtHoTen.BorderStyle = BorderStyle.FixedSingle;
            txtHoTen.BackColor = System.Drawing.Color.White;
            txtHoTen.ForeColor = System.Drawing.Color.Black;

            var lblNgaySinh = new Label { Text = "Ngày sinh:", Left = 10, Top = 150, Width = 100, ForeColor = System.Drawing.Color.Black, BackColor = System.Drawing.Color.White };
            dtpNgaySinh.SetBounds(10, 175, 270, 25);
            dtpNgaySinh.Format = DateTimePickerFormat.Short;
            dtpNgaySinh.BackColor = System.Drawing.Color.White;

            var lblGioiTinh = new Label { Text = "Giới tính:", Left = 10, Top = 205, Width = 100, ForeColor = System.Drawing.Color.Black, BackColor = System.Drawing.Color.White };
            cbbGioiTinh.SetBounds(10, 230, 270, 25);
            cbbGioiTinh.Items.AddRange(new object[] { "Nam", "Nữ" });
            cbbGioiTinh.DropDownStyle = ComboBoxStyle.DropDownList;
            cbbGioiTinh.SelectedIndex = 0;
            cbbGioiTinh.BackColor = System.Drawing.Color.White;
            cbbGioiTinh.ForeColor = System.Drawing.Color.Black;

            var lblLop = new Label { Text = "Lớp:", Left = 10, Top = 260, Width = 100, ForeColor = System.Drawing.Color.Black, BackColor = System.Drawing.Color.White };
            txtLop.SetBounds(10, 285, 270, 25);
            txtLop.BorderStyle = BorderStyle.FixedSingle;
            txtLop.BackColor = System.Drawing.Color.White;
            txtLop.ForeColor = System.Drawing.Color.Black;

            var lblDiem = new Label { Text = "Điểm:", Left = 10, Top = 315, Width = 100, ForeColor = System.Drawing.Color.Black, BackColor = System.Drawing.Color.White };
            txtDiem.SetBounds(10, 340, 270, 25);
            txtDiem.BorderStyle = BorderStyle.FixedSingle;
            txtDiem.BackColor = System.Drawing.Color.White;
            txtDiem.ForeColor = System.Drawing.Color.Black;

            var btnThem = new Button { Text = "+ Thêm", Left = 10, Top = 380, Width = 125, Height = 40 };
            btnThem.Click += Them;
            btnThem.BackColor = System.Drawing.Color.LimeGreen;
            btnThem.ForeColor = System.Drawing.Color.White;
            btnThem.FlatStyle = FlatStyle.Flat;
            btnThem.Font = new System.Drawing.Font("Arial", 11, System.Drawing.FontStyle.Bold);

            var btnSua = new Button { Text = "✎ Sửa", Left = 155, Top = 380, Width = 125, Height = 40 };
            btnSua.Click += Sua;
            btnSua.BackColor = System.Drawing.Color.RoyalBlue;
            btnSua.ForeColor = System.Drawing.Color.White;
            btnSua.FlatStyle = FlatStyle.Flat;
            btnSua.Font = new System.Drawing.Font("Arial", 11, System.Drawing.FontStyle.Bold);

            var btnXoa = new Button { Text = "✕ Xóa", Left = 10, Top = 425, Width = 125, Height = 40 };
            btnXoa.Click += Xoa;
            btnXoa.BackColor = System.Drawing.Color.Crimson;
            btnXoa.ForeColor = System.Drawing.Color.White;
            btnXoa.FlatStyle = FlatStyle.Flat;
            btnXoa.Font = new System.Drawing.Font("Arial", 11, System.Drawing.FontStyle.Bold);

            var btnLamMoi = new Button { Text = "↻ Làm mới", Left = 155, Top = 425, Width = 125, Height = 40 };
            btnLamMoi.Click += (s, e) => Clear();
            btnLamMoi.BackColor = System.Drawing.Color.DarkGray;
            btnLamMoi.ForeColor = System.Drawing.Color.White;
            btnLamMoi.FlatStyle = FlatStyle.Flat;
            btnLamMoi.Font = new System.Drawing.Font("Arial", 11, System.Drawing.FontStyle.Bold);

            pnlLeft.Controls.AddRange(new Control[] { lblThongTin, lblMaSV, txtMaSV, lblHoTen, txtHoTen, lblNgaySinh, dtpNgaySinh, lblGioiTinh, cbbGioiTinh, lblLop, txtLop, lblDiem, txtDiem, btnThem, btnSua, btnXoa, btnLamMoi });

            var pnlRight = new Panel { Left = 340, Top = 70, Width = 820, Height = 450, BorderStyle = BorderStyle.FixedSingle, BackColor = System.Drawing.Color.White };

            var lblTongSoTitle = new Label { Text = "Tổng số sinh viên: 0", Left = 10, Top = 10, Width = 300, Font = new System.Drawing.Font("Arial", 10, System.Drawing.FontStyle.Bold), ForeColor = System.Drawing.Color.Black, BackColor = System.Drawing.Color.White };
            lblTongSo = lblTongSoTitle;

            grid.SetBounds(10, 40, 790, 390);
            grid.ReadOnly = true;
            grid.AllowUserToAddRows = false;
            grid.AllowUserToDeleteRows = false;
            grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            grid.MultiSelect = false;
            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            grid.BorderStyle = BorderStyle.FixedSingle;
            grid.ColumnHeadersDefaultCellStyle.BackColor = System.Drawing.Color.LightGray;
            grid.ColumnHeadersDefaultCellStyle.ForeColor = System.Drawing.Color.Black;
            grid.ColumnHeadersDefaultCellStyle.Font = new System.Drawing.Font("Arial", 10, System.Drawing.FontStyle.Bold);
            grid.DefaultCellStyle.BackColor = System.Drawing.Color.White;
            grid.DefaultCellStyle.ForeColor = System.Drawing.Color.Black;
            grid.AlternatingRowsDefaultCellStyle.BackColor = System.Drawing.Color.White;
            grid.SelectionChanged += KhiChon;

            pnlRight.Controls.AddRange(new Control[] { lblTongSoTitle, grid });

            Controls.AddRange(new Control[] { lblTitle, pnlLeft, pnlRight });

            Load += (_, _) => Init();
        }

        private void Init()
        {
            TaiDuLieu();
        }

        private void TaiDuLieu()
        {
            try
            {
                var list = dal.LayDanhSach();
                grid.DataSource = list;
                lblTongSo.Text = $"Tổng số sinh viên: {list.Count}";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải dữ liệu: " + ex.Message);
            }
        }

        private void Them(object? sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtMaSV.Text))
                {
                    MessageBox.Show("Vui lòng nhập mã sinh viên!");
                    return;
                }

                if (string.IsNullOrWhiteSpace(txtHoTen.Text))
                {
                    MessageBox.Show("Vui lòng nhập họ tên!");
                    return;
                }

                if (!double.TryParse(txtDiem.Text, out var diem) || diem < 0 || diem > 10)
                {
                    MessageBox.Show("Điểm phải từ 0 đến 10!");
                    return;
                }

                dal.Them(new SinhVien
                {
                    MaSV = txtMaSV.Text,
                    HoTen = txtHoTen.Text,
                    NgaySinh = dtpNgaySinh.Value,
                    GioiTinh = cbbGioiTinh.SelectedItem?.ToString() ?? "Nam",
                    Lop = txtLop.Text,
                    Diem = diem
                });

                Clear();
                TaiDuLieu();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message);
            }
        }

        private void KhiChon(object? sender, EventArgs e)
        {
            if (grid.CurrentRow?.DataBoundItem is not SinhVien sv)
                return;

            txtMaSV.Text = sv.MaSV;
            txtHoTen.Text = sv.HoTen;
            dtpNgaySinh.Value = sv.NgaySinh;
            cbbGioiTinh.SelectedItem = sv.GioiTinh;
            txtLop.Text = sv.Lop;
            txtDiem.Text = sv.Diem.ToString();
        }

        private void Sua(object? sender, EventArgs e)
        {
            if (grid.CurrentRow?.DataBoundItem is not SinhVien sv)
            {
                MessageBox.Show("Vui lòng chọn sinh viên để sửa!");
                return;
            }

            try
            {
                if (string.IsNullOrWhiteSpace(txtMaSV.Text) || string.IsNullOrWhiteSpace(txtHoTen.Text))
                {
                    MessageBox.Show("Vui lòng điền đầy đủ thông tin!");
                    return;
                }

                if (!double.TryParse(txtDiem.Text, out var diem) || diem < 0 || diem > 10)
                {
                    MessageBox.Show("Điểm phải từ 0 đến 10!");
                    return;
                }

                var maSVCu = sv.MaSV;
                dal.CapNhat(maSVCu, new SinhVien
                {
                    MaSV = txtMaSV.Text,
                    HoTen = txtHoTen.Text,
                    NgaySinh = dtpNgaySinh.Value,
                    GioiTinh = cbbGioiTinh.SelectedItem?.ToString() ?? "Nam",
                    Lop = txtLop.Text,
                    Diem = diem
                });

                Clear();
                TaiDuLieu();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message);
            }
        }

        private void Xoa(object? sender, EventArgs e)
        {
            if (grid.CurrentRow?.DataBoundItem is not SinhVien sv)
            {
                MessageBox.Show("Vui lòng chọn sinh viên để xóa!");
                return;
            }

            try
            {
                dal.Xoa(sv.MaSV);
                Clear();
                TaiDuLieu();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message);
            }
        }

        private void Clear()
        {
            txtMaSV.Clear();
            txtHoTen.Clear();
            txtLop.Clear();
            txtDiem.Clear();
            dtpNgaySinh.Value = DateTime.Now;
            cbbGioiTinh.SelectedIndex = 0;
        }
    }
}
