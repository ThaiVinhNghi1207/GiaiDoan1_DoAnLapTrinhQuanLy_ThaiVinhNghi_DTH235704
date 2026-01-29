using Microsoft.EntityFrameworkCore;
using QuanLyCuaHangTivi.Data;
using System.ComponentModel;

namespace QuanLyCuaHangTivi.Forms
{
    public partial class frmNhaCungCap : Form
    {
        // Khởi tạo Context kết nối CSDL
        private QuanLyTiviContext context = new QuanLyTiviContext();

        // Biến cờ hiệu: True là đang Thêm, False là đang Sửa
        private bool xuLyThem = false;

        public frmNhaCungCap()
        {
            InitializeComponent();
        }

        // 1. Hàm bật tắt các nút bấm (Logic giống tài liệu)
        private void BatTatChucNang(bool trangThai)
        {
            // Nếu trangThai = true (Đang nhập liệu) -> Mở nút Lưu/Hủy, Khóa Thêm/Sửa/Xóa
            btnLuu.Enabled = trangThai;
            btnHuy.Enabled = trangThai;

            btnThem.Enabled = !trangThai;
            btnSua.Enabled = !trangThai;
            btnXoa.Enabled = !trangThai;

            // Điều khiển ô nhập liệu
            txtTenNCC.Enabled = trangThai;
            txtDiaChi.Enabled = trangThai;
            txtDienThoai.Enabled = trangThai;
        }

        // 2. Sự kiện Load Form
        private void frmNhaCungCap_Load(object sender, EventArgs e)
        {
            BatTatChucNang(false); // Mặc định khóa nhập liệu
            LoadData();            // Tải dữ liệu lên lưới
        }

        // 3. Hàm tải dữ liệu và Binding
        private void LoadData()
        {
            // Lấy dữ liệu mới nhất từ CSDL
            context.NhaCungCap.Load();

            // Gán vào BindingSource
            BindingSource bindingSource = new BindingSource();
            bindingSource.DataSource = context.NhaCungCap.Local.ToBindingList();
            dgvNhaCungCap.DataSource = bindingSource;

            // --- KỸ THUẬT DATA BINDING ---
            // Xóa binding cũ (tránh lỗi khi load lại)
            txtID.DataBindings.Clear();
            txtTenNCC.DataBindings.Clear();
            txtDiaChi.DataBindings.Clear();
            txtDienThoai.DataBindings.Clear();

            // Tạo binding mới: Control - Property - DataSource - DataMember
            txtID.DataBindings.Add("Text", bindingSource, "ID", true, DataSourceUpdateMode.Never);
            txtTenNCC.DataBindings.Add("Text", bindingSource, "TenNhaCungCap", true, DataSourceUpdateMode.Never);
            txtDiaChi.DataBindings.Add("Text", bindingSource, "DiaChi", true, DataSourceUpdateMode.Never);
            txtDienThoai.DataBindings.Add("Text", bindingSource, "DienThoai", true, DataSourceUpdateMode.Never);
        }

        // 4. Nút THÊM
        private void btnThem_Click(object sender, EventArgs e)
        {
            xuLyThem = true;     // Đánh dấu đang thêm mới
            BatTatChucNang(true); // Mở khóa nhập liệu

            // Xóa trắng các ô để nhập
            txtID.Text = "";
            txtTenNCC.Text = "";
            txtDiaChi.Text = "";
            txtDienThoai.Text = "";
            txtTenNCC.Focus();   // Đặt con trỏ vào ô tên
        }

        // 5. Nút SỬA
        private void btnSua_Click(object sender, EventArgs e)
        {
            if (txtID.Text == "") return; // Chưa chọn dòng nào thì không sửa

            xuLyThem = false;    // Đánh dấu đang sửa
            BatTatChucNang(true);
            txtTenNCC.Focus();
        }

        // 6. Nút LƯU (Xử lý chính)
        private void btnLuu_Click(object sender, EventArgs e)
        {
            try
            {
                if (xuLyThem) // Logic THÊM MỚI
                {
                    NhaCungCap ncc = new NhaCungCap();
                    ncc.TenNhaCungCap = txtTenNCC.Text;
                    ncc.DiaChi = txtDiaChi.Text;
                    ncc.DienThoai = txtDienThoai.Text;

                    context.NhaCungCap.Add(ncc);
                }
                else // Logic SỬA (CẬP NHẬT)
                {
                    int id = int.Parse(txtID.Text);
                    // Tìm đối tượng cũ trong CSDL
                    NhaCungCap ncc = context.NhaCungCap.Find(id);
                    if (ncc != null)
                    {
                        ncc.TenNhaCungCap = txtTenNCC.Text;
                        ncc.DiaChi = txtDiaChi.Text;
                        ncc.DienThoai = txtDienThoai.Text;

                        context.NhaCungCap.Update(ncc);
                    }
                }

                // Lưu thay đổi xuống SQL Server
                context.SaveChanges();

                // Tải lại giao diện
                LoadData();
                BatTatChucNang(false);
                MessageBox.Show("Lưu thành công!");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Có lỗi xảy ra: " + ex.Message);
            }
        }

        // 7. Nút XÓA
        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (txtID.Text == "") return;

            if (MessageBox.Show("Bạn có chắc chắn xóa nhà cung cấp này?", "Cảnh báo", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                try
                {
                    int id = int.Parse(txtID.Text);
                    var ncc = context.NhaCungCap.Find(id);

                    if (ncc != null)
                    {
                        context.NhaCungCap.Remove(ncc);
                        context.SaveChanges();
                        LoadData();
                        MessageBox.Show("Đã xóa!");
                    }
                }
                catch (Exception)
                {
                    MessageBox.Show("Không thể xóa vì nhà cung cấp này đã có dữ liệu hàng hóa/nhập hàng!");
                }
            }
        }

        // 8. Nút HỦY
        private void btnHuy_Click(object sender, EventArgs e)
        {
            BatTatChucNang(false);
            LoadData(); // Load lại dữ liệu cũ, bỏ qua những gì đang nhập dở
        }

        // 9. Nút THOÁT
        private void btnThoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void txtID_TextChanged(object sender, EventArgs e)
        {

        }
    }
}