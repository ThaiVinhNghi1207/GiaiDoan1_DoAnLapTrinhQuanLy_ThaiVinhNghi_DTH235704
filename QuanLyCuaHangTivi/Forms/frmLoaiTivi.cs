using Microsoft.EntityFrameworkCore;
using QuanLyCuaHangTivi.Data;
using System.ComponentModel;

namespace QuanLyCuaHangTivi.Forms
{
    public partial class frmLoaiTivi : Form
    {
        // Khởi tạo Context
        private QuanLyTiviContext context = new QuanLyTiviContext();
        private bool xuLyThem = false; // Cờ kiểm tra đang Thêm hay Sửa

        public frmLoaiTivi()
        {
            InitializeComponent();
        }

        // 1. Hàm điều khiển trạng thái nút bấm
        private void BatTatChucNang(bool trangThai)
        {
            btnLuu.Enabled = trangThai;
            btnHuy.Enabled = trangThai;

            btnThem.Enabled = !trangThai;
            btnSua.Enabled = !trangThai;
            btnXoa.Enabled = !trangThai;

            txtTenLoai.Enabled = trangThai; // Chỉ cho nhập khi đang Thêm/Sửa
        }

        // 2. Sự kiện Load Form
        private void frmLoaiTivi_Load(object sender, EventArgs e)
        {
            BatTatChucNang(false);
            LoadData();
        }

        // 3. Hàm tải dữ liệu và Binding
        private void LoadData()
        {
            context.LoaiTivi.Load(); // Tải dữ liệu từ DB lên bộ nhớ

            BindingSource bindingSource = new BindingSource();
            bindingSource.DataSource = context.LoaiTivi.Local.ToBindingList();
            dgvLoaiTivi.DataSource = bindingSource;

            // Xóa binding cũ
            txtID.DataBindings.Clear();
            txtTenLoai.DataBindings.Clear();

            // Tạo binding mới (Liên kết dữ liệu từ lưới vào ô nhập)
            txtID.DataBindings.Add("Text", bindingSource, "ID", true, DataSourceUpdateMode.Never);
            txtTenLoai.DataBindings.Add("Text", bindingSource, "TenLoai", true, DataSourceUpdateMode.Never);
        }

        // 4. Nút THÊM
        private void btnThem_Click(object sender, EventArgs e)
        {
            xuLyThem = true;
            BatTatChucNang(true);

            txtID.Text = "";
            txtTenLoai.Text = "";
            txtTenLoai.Focus();
        }

        // 5. Nút SỬA
        private void btnSua_Click(object sender, EventArgs e)
        {
            if (txtID.Text == "") return;

            xuLyThem = false;
            BatTatChucNang(true);
            txtTenLoai.Focus();
        }

        // 6. Nút LƯU
        private void btnLuu_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTenLoai.Text))
            {
                MessageBox.Show("Vui lòng nhập tên loại Tivi!");
                return;
            }

            try
            {
                if (xuLyThem) // Đang Thêm mới
                {
                    LoaiTivi loai = new LoaiTivi();
                    loai.TenLoai = txtTenLoai.Text;
                    context.LoaiTivi.Add(loai);
                }
                else // Đang Sửa
                {
                    int id = int.Parse(txtID.Text);
                    var loai = context.LoaiTivi.Find(id);
                    if (loai != null)
                    {
                        loai.TenLoai = txtTenLoai.Text;
                        context.LoaiTivi.Update(loai);
                    }
                }

                context.SaveChanges(); // Lưu xuống SQL
                LoadData();
                BatTatChucNang(false);
                MessageBox.Show("Lưu thành công!");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message);
            }
        }

        // 7. Nút XÓA
        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtID.Text)) return;

            if (MessageBox.Show("Bạn chắc chắn muốn xóa loại này?", "Cảnh báo", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                try
                {
                    int id = int.Parse(txtID.Text);
                    var loai = context.LoaiTivi.Find(id);
                    if (loai != null)
                    {
                        context.LoaiTivi.Remove(loai);
                        context.SaveChanges();
                        LoadData();
                        MessageBox.Show("Đã xóa!");
                    }
                }
                catch (Exception)
                {
                    MessageBox.Show("Không thể xóa vì loại Tivi này đang được sử dụng trong danh sách sản phẩm!");
                }
            }
        }

        // 8. Nút HỦY
        private void btnHuy_Click(object sender, EventArgs e)
        {
            BatTatChucNang(false);
            LoadData(); // Hủy bỏ thao tác nhập dở bằng cách load lại dữ liệu cũ
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}