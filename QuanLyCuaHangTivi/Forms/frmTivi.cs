using Microsoft.EntityFrameworkCore;
using QuanLyCuaHangTivi.Data;

namespace QuanLyCuaHangTivi.Forms
{
    public partial class frmTivi : Form
    {
        private QuanLyTiviContext context = new QuanLyTiviContext();
        private bool xuLyThem = false;

        public frmTivi()
        {
            InitializeComponent();
        }

        // Hàm BatTatChucNang viết tương tự Form trên nhé (bỏ qua để code đỡ dài)

        private void frmTivi_Load(object sender, EventArgs e)
        {
            // 1. Load dữ liệu cho các ComboBox TRƯỚC

            // Combo Hãng
            cboHangSX.DataSource = context.HangSanXuat.ToList();
            cboHangSX.DisplayMember = "TenHangSanXuat"; // Hiện tên
            cboHangSX.ValueMember = "ID";               // Lấy giá trị ID

            // Combo Loại
            cboLoaiTivi.DataSource = context.LoaiTivi.ToList();
            cboLoaiTivi.DisplayMember = "TenLoai";
            cboLoaiTivi.ValueMember = "ID";

            // Combo Nhà Cung Cấp
            cboNhaCungCap.DataSource = context.NhaCungCap.ToList();
            cboNhaCungCap.DisplayMember = "TenNhaCungCap";
            cboNhaCungCap.ValueMember = "ID";

            // 2. Load dữ liệu Tivi
            LoadData();
        }

        private void LoadData()
        {
            // Dùng Include để lấy luôn thông tin bảng liên kết
            var listTivi = context.Tivi
                                  .Include(t => t.HangSanXuat)
                                  .Include(t => t.LoaiTivi)
                                  .Include(t => t.NhaCungCap)
                                  .ToList();

            BindingSource bindingSource = new BindingSource();
            bindingSource.DataSource = listTivi;
            dgvTivi.DataSource = bindingSource;

            // 3. Binding nâng cao
            txtTenTivi.DataBindings.Clear();
            txtTenTivi.DataBindings.Add("Text", bindingSource, "TenTivi", true, DataSourceUpdateMode.Never);
            txtDonGiaBan.DataBindings.Add("Text", bindingSource, "DonGiaBan", true, DataSourceUpdateMode.Never);

            // Binding cho ComboBox (Tự động nhảy đúng loại khi click vào lưới)
            cboHangSX.DataBindings.Clear();
            cboHangSX.DataBindings.Add("SelectedValue", bindingSource, "HangSanXuatID", true, DataSourceUpdateMode.Never);

            cboLoaiTivi.DataBindings.Clear();
            cboLoaiTivi.DataBindings.Add("SelectedValue", bindingSource, "LoaiTiviID", true, DataSourceUpdateMode.Never);

            cboNhaCungCap.DataBindings.Clear();
            cboNhaCungCap.DataBindings.Add("SelectedValue", bindingSource, "NhaCungCapID", true, DataSourceUpdateMode.Never);
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            if (xuLyThem)
            {
                Tivi t = new Tivi();
                t.TenTivi = txtTenTivi.Text;
                t.DonGiaBan = int.Parse(txtDonGiaBan.Text);
                // ... gán các textbox khác ...

                // Lấy ID từ ComboBox
                t.HangSanXuatID = (int)cboHangSX.SelectedValue;
                t.LoaiTiviID = (int)cboLoaiTivi.SelectedValue;
                t.NhaCungCapID = (int)cboNhaCungCap.SelectedValue;

                context.Tivi.Add(t);
            }
            else
            {
                int id = int.Parse(txtID.Text);
                var t = context.Tivi.Find(id);
                if (t != null)
                {
                    t.TenTivi = txtTenTivi.Text;
                    t.DonGiaBan = int.Parse(txtDonGiaBan.Text);

                    // Cập nhật khóa ngoại
                    t.HangSanXuatID = (int)cboHangSX.SelectedValue;
                    t.LoaiTiviID = (int)cboLoaiTivi.SelectedValue;
                    t.NhaCungCapID = (int)cboNhaCungCap.SelectedValue;
                }
            }

            context.SaveChanges();
            LoadData();
            BatTatChucNang(false);
            MessageBox.Show("Đã lưu Tivi!");
        }

        private void BatTatChucNang(bool v)
        {
            throw new NotImplementedException();
        }

        // Các nút Thêm, Sửa, Xóa làm tương tự Form Hãng
    }
}