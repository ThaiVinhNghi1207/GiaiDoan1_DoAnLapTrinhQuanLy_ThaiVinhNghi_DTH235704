using Microsoft.EntityFrameworkCore;
using QuanLyCuaHangTivi.Data;
using System.ComponentModel;

namespace QuanLyCuaHangTivi.Forms
{
    public partial class frmHangSanXuat : Form
    {
        // 1. Khởi tạo Context và biến trạng thái
        private QuanLyTiviContext context = new QuanLyTiviContext();
        private bool xuLyThem = false; // True: Đang thêm, False: Đang sửa

        public frmHangSanXuat()
        {
            InitializeComponent();
        }

        // 2. Hàm điều khiển trạng thái nút bấm (Giống tài liệu)
        private void BatTatChucNang(bool trangThai)
        {
            btnThem.Enabled = !trangThai;
            btnSua.Enabled = !trangThai;
            btnXoa.Enabled = !trangThai;
            btnLuu.Enabled = trangThai;
            btnHuy.Enabled = trangThai;

            // Khóa/Mở text box
            txtTenHang.Enabled = trangThai;
            txtQuocGia.Enabled = trangThai;
        }

        // 3. Sự kiện Load Form
        private void frmHangSanXuat_Load(object sender, EventArgs e)
        {
            BatTatChucNang(false);
            LoadData();
        }

        // 4. Hàm Load dữ liệu
        private void LoadData()
        {
            // Lấy dữ liệu từ DB
            context.HangSanXuat.Load();
            // Gán vào BindingSource để dễ điều khiển
            BindingSource bindingSource = new BindingSource();
            bindingSource.DataSource = context.HangSanXuat.Local.ToBindingList();
            dgvHangSanXuat.DataSource = bindingSource;

            // Xóa binding cũ để tránh lỗi trùng lặp
            txtID.DataBindings.Clear();
            txtTenHang.DataBindings.Clear();
            txtQuocGia.DataBindings.Clear();

            // Binding dữ liệu từ Grid lên TextBox (Khi click dòng nào, text tự nhảy theo)
            txtID.DataBindings.Add("Text", bindingSource, "ID", true, DataSourceUpdateMode.Never);
            txtTenHang.DataBindings.Add("Text", bindingSource, "TenHangSanXuat", true, DataSourceUpdateMode.Never);
            txtQuocGia.DataBindings.Add("Text", bindingSource, "QuocGia", true, DataSourceUpdateMode.Never);
        }

        // 5. Nút Thêm
        private void btnThem_Click(object sender, EventArgs e)
        {
            xuLyThem = true;
            BatTatChucNang(true);
            // Xóa trắng ô nhập để người dùng nhập mới
            txtID.Text = "";
            txtTenHang.Text = "";
            txtQuocGia.Text = "";
            txtTenHang.Focus();
        }

        // 6. Nút Sửa
        private void btnSua_Click(object sender, EventArgs e)
        {
            if (txtID.Text == "") return; // Chưa chọn dòng nào
            xuLyThem = false;
            BatTatChucNang(true);
            txtTenHang.Focus();
        }

        // 7. Nút Lưu (Quan trọng nhất)
        private void btnLuu_Click(object sender, EventArgs e)
        {
            if (xuLyThem) // Đang thêm mới
            {
                HangSanXuat hang = new HangSanXuat();
                hang.TenHangSanXuat = txtTenHang.Text;
                hang.QuocGia = txtQuocGia.Text;
                context.HangSanXuat.Add(hang); // Thêm vào bộ nhớ
            }
            else // Đang sửa
            {
                int id = int.Parse(txtID.Text);
                HangSanXuat hang = context.HangSanXuat.Find(id); // Tìm dòng cũ
                if (hang != null)
                {
                    hang.TenHangSanXuat = txtTenHang.Text;
                    hang.QuocGia = txtQuocGia.Text;
                    context.HangSanXuat.Update(hang);
                }
            }

            // Lưu xuống CSDL SQL
            try
            {
                context.SaveChanges();
                LoadData(); // Load lại lưới
                BatTatChucNang(false);
                MessageBox.Show("Lưu thành công!");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message);
            }
        }

        // 8. Nút Xóa
        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Bạn chắc chắn xóa?", "Xác nhận", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                int id = int.Parse(txtID.Text);
                var hang = context.HangSanXuat.Find(id);
                if (hang != null)
                {
                    context.HangSanXuat.Remove(hang);
                    context.SaveChanges();
                    LoadData();
                }
            }
        }

        // 9. Nút Hủy
        private void btnHuy_Click(object sender, EventArgs e)
        {
            BatTatChucNang(false);
            LoadData(); // Reset lại dữ liệu ban đầu
        }

        private void btnThoat_Click(object sender, EventArgs e) => this.Close();
    }
}