using ClosedXML.Excel;
using QuanLyTourDuLich.Data;
using System;
using System.Data;
using System.Linq;
using System.Windows.Forms;
using BC = BCrypt.Net.BCrypt;

namespace QuanLyTourDuLich.Forms
{
    public partial class frmNhanVien : Form
    {
        QuanLyTourDbContext context = new QuanLyTourDbContext();
        bool xuLyThem = false;
        int idNV; 

        public frmNhanVien()
        {
            InitializeComponent();
            context = new QuanLyTourDbContext();

            this.Load += frmNhanVien_Load;

            btnThem.Click += btnThem_Click;
            btnSua.Click += btnSua_Click;
            btnXoa.Click += btnXoa_Click;
            btnLuu.Click += btnLuu_Click;
            btnHuyBo.Click += btnHuy_Click;
            btnThoat.Click += btnThoat_Click;
            btnNhap.Click += btnNhap_Click;
            btnXuat.Click += btnXuat_Click;
            dataGridView.CellClick += dataGridView_CellClick;

            txtMatKhau.PasswordChar = '*'; // Ẩn mật khẩu
        }

        private void frmNhanVien_Load(object sender, EventArgs e)
        {
            BatTatChucNang(false);
            HienThiDuLieu();
        }

        private void BatTatChucNang(bool giaTri)
        {
            btnLuu.Enabled = giaTri;
            btnHuyBo.Enabled = giaTri;
            txtHoVaTen.Enabled = giaTri;
            txtDienThoai.Enabled = giaTri;
            txtDiaChi.Enabled = giaTri;
            txtTenDangNhap.Enabled = giaTri;
            txtMatKhau.Enabled = giaTri;
            cboQuyenHan.Enabled = giaTri;

            btnThem.Enabled = !giaTri;
            btnSua.Enabled = !giaTri;
            btnXoa.Enabled = !giaTri;
            btnNhap.Enabled = !giaTri;
            btnXuat.Enabled = !giaTri;
            btnThoat.Enabled = !giaTri;
        }

        private void HienThiDuLieu()
        {
            try
            {
                var ds = context.NhanVien.ToList();
                dataGridView.AutoGenerateColumns = false;

  
                dataGridView.DataSource = ds.Select(x => new
                {
                    x.ID,
                    x.HoVaTen,
                    x.DienThoai,
                    x.DiaChi,
                    x.TenDangNhap,
                    QuyenHan = x.QuyenHan ? "Admin" : "Nhân viên", // Khớp với DataPropertyName trong Designer
                    Email = x.Email ?? "",
                    GioiTinh = x.GioiTinh ?? ""
                }).ToList();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi load dữ liệu: " + ex.Message);
            }
        }
        private void dataGridView_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || dataGridView.Rows[e.RowIndex].IsNewRow) return;

            var row = dataGridView.Rows[e.RowIndex];

            try
            {
               
                idNV = Convert.ToInt32(row.Cells[this.ID.Name].Value);

                txtHoVaTen.Text = row.Cells[this.HoVaTen.Name].Value?.ToString() ?? "";
                txtDienThoai.Text = row.Cells[this.DienThoai.Name].Value?.ToString() ?? "";
                txtDiaChi.Text = row.Cells[this.DiaChi.Name].Value?.ToString() ?? "";
                txtTenDangNhap.Text = row.Cells[this.TenDangNhap.Name].Value?.ToString() ?? "";
                txtEmail.Text = row.Cells[this.Email.Name].Value?.ToString() ?? "";

                var quyen = row.Cells[this.QuyenHan.Name].Value?.ToString();
                cboQuyenHan.SelectedIndex = (quyen == "Admin") ? 0 : 1;

                var gtValue = row.Cells[this.GioiTinh.Name].Value?.ToString();
                gioiTinhNam.Checked = (gtValue == "Nam");
                gioiTinhNu.Checked = (gtValue == "Nữ");
            }
            catch (Exception ex)
            {
       
                Console.WriteLine("Lỗi click: " + ex.Message);
            }
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            xuLyThem = true;
            BatTatChucNang(true);

            txtHoVaTen.Clear();
            txtDienThoai.Clear();
            txtDiaChi.Clear();
            txtTenDangNhap.Clear();
            txtMatKhau.Clear();
            cboQuyenHan.SelectedIndex = -1;
            txtEmail.Clear();
            gioiTinhNam.Checked = false;
            gioiTinhNu.Checked = false;
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (idNV <= 0) return;

            xuLyThem = false;
            BatTatChucNang(true);
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtHoVaTen.Text))
            {
                MessageBox.Show("Nhập họ và tên!");
                return;
            }
            if (string.IsNullOrWhiteSpace(txtTenDangNhap.Text))
            {
                MessageBox.Show("Nhập tên đăng nhập!");
                return;
            }
            if (cboQuyenHan.SelectedIndex < 0)
            {
                MessageBox.Show("Chọn quyền hạn!");
                return;
            }

            if (xuLyThem)
            {
                if (string.IsNullOrWhiteSpace(txtMatKhau.Text))
                {
                    MessageBox.Show("Nhập mật khẩu!");
                    return;
                }

                if (context.NhanVien.Any(x => x.TenDangNhap == txtTenDangNhap.Text))
                {
                    MessageBox.Show("Tên đăng nhập đã tồn tại!");
                    return;
                }

                NhanVien nv = new NhanVien()
                {
                    HoVaTen = txtHoVaTen.Text,
                    DienThoai = txtDienThoai.Text,
                    DiaChi = txtDiaChi.Text,
                    TenDangNhap = txtTenDangNhap.Text,
                    MatKhau = BC.HashPassword(txtMatKhau.Text),
                    QuyenHan = cboQuyenHan.SelectedIndex == 0,
                    Email = txtEmail.Text,
                    GioiTinh = gioiTinhNam.Checked ? "Nam" : gioiTinhNu.Checked ? "Nữ" : null
                };
                context.NhanVien.Add(nv);
            }
            else
            {
                NhanVien nv = context.NhanVien.Find(idNV);
                if (nv != null)
                {
                    nv.HoVaTen = txtHoVaTen.Text;
                    nv.DienThoai = txtDienThoai.Text;
                    nv.DiaChi = txtDiaChi.Text;
                    nv.TenDangNhap = txtTenDangNhap.Text;
                    nv.QuyenHan = cboQuyenHan.SelectedIndex == 0;
                    nv.Email = txtEmail.Text;
                    nv.GioiTinh = gioiTinhNam.Checked ? "Nam" : gioiTinhNu.Checked ? "Nữ" : null;

                    if (!string.IsNullOrEmpty(txtMatKhau.Text))
                        nv.MatKhau = BC.HashPassword(txtMatKhau.Text);
                    else
                        context.Entry(nv).Property(x => x.MatKhau).IsModified = false;
                }
            }

            context.SaveChanges();
            HienThiDuLieu();
            BatTatChucNang(false);
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (idNV <= 0) return;

            if (MessageBox.Show($"Xác nhận xóa nhân viên {txtHoVaTen.Text}?", "Xóa", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                NhanVien nv = context.NhanVien.Find(idNV);
                if (nv != null)
                    context.NhanVien.Remove(nv);
                context.SaveChanges();
                HienThiDuLieu();
            }
        }

        private void btnHuy_Click(object sender, EventArgs e)
        {
            BatTatChucNang(false);
            HienThiDuLieu();
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnNhap_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFile = new OpenFileDialog();
            openFile.Filter = "Excel|*.xls;*.xlsx";
            if (openFile.ShowDialog() == DialogResult.OK)
            {
                using (XLWorkbook workbook = new XLWorkbook(openFile.FileName))
                {
                    var ws = workbook.Worksheet(1);
                    foreach (var row in ws.RowsUsed().Skip(1))
                    {
                        try
                        {
                            NhanVien nv = new NhanVien()
                            {
                                HoVaTen = row.Cell("A").GetValue<string>(),
                                DienThoai = row.Cell("B").GetValue<string>(),
                                DiaChi = row.Cell("C").GetValue<string>(),
                                TenDangNhap = row.Cell("D").GetValue<string>(),
                                MatKhau = BC.HashPassword(row.Cell("E").GetValue<string>()),
                                QuyenHan = row.Cell("F").GetValue<string>() == "Admin",
                                Email = row.Cell("G").GetValue<string>(),
                                GioiTinh = row.Cell("H").GetValue<string>()
                            };
                            context.NhanVien.Add(nv);
                        }
                        catch { }
                    }
                    context.SaveChanges();
                    HienThiDuLieu();
                }
            }
        }

        private void btnXuat_Click(object sender, EventArgs e)
        {
            SaveFileDialog saveFile = new SaveFileDialog();
            saveFile.Filter = "Excel|*.xlsx";
            saveFile.FileName = "NhanVien_" + DateTime.Now.ToString("yyyyMMdd_HHmm") + ".xlsx";
            if (saveFile.ShowDialog() == DialogResult.OK)
            {
                DataTable table = new DataTable();
                table.Columns.AddRange(new DataColumn[]
                {
                    new DataColumn("ID"),
                    new DataColumn("HoVaTen"),
                    new DataColumn("DienThoai"),
                    new DataColumn("DiaChi"),
                    new DataColumn("TenDangNhap"),
                    new DataColumn("MatKhau"),
                    new DataColumn("QuyenHan"),
                    new DataColumn("Email"),
                    new DataColumn("GioiTinh")
                });

                foreach (var nv in context.NhanVien.ToList())
                {
                    table.Rows.Add(
                        nv.ID,
                        nv.HoVaTen,
                        nv.DienThoai,
                        nv.DiaChi,
                        nv.TenDangNhap,
                        nv.MatKhau,
                        nv.QuyenHan ? "Admin" : "Nhân viên",
                        nv.Email,   
                        nv.GioiTinh 
                    );
                }

                using (XLWorkbook wb = new XLWorkbook())
                {
                    wb.Worksheets.Add(table, "NhanVien");
                    wb.Worksheet(1).Columns().AdjustToContents();
                    wb.SaveAs(saveFile.FileName);
                }
            }
        }
    }
}