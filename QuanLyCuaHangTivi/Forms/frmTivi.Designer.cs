
namespace QuanLyCuaHangTivi.Forms
{
    partial class frmTivi
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            label7 = new Label();
            label8 = new Label();
            label9 = new Label();
            label10 = new Label();
            cboLoaiTivi = new ComboBox();
            cboHangSX = new ComboBox();
            cboNhaCungCap = new ComboBox();
            txtID = new TextBox();
            txtTenTivi = new TextBox();
            txtKichThuoc = new TextBox();
            txtDoPhanGiai = new TextBox();
            txtDonGiaBan = new TextBox();
            txtDonGiaNhap = new TextBox();
            txtSoLuong = new TextBox();
            btnThoat = new Button();
            btnHuy = new Button();
            btnLuu = new Button();
            btnXoa = new Button();
            btnSua = new Button();
            btnThem = new Button();
            dgvTivi = new DataGridView();
            colMaTivi = new DataGridViewTextBoxColumn();
            colTenTivi = new DataGridViewTextBoxColumn();
            colKichThuoc = new DataGridViewTextBoxColumn();
            colDoPhanGiai = new DataGridViewTextBoxColumn();
            colDonGiaBan = new DataGridViewTextBoxColumn();
            colDonGiaNhap = new DataGridViewTextBoxColumn();
            colSoLuong = new DataGridViewTextBoxColumn();
            colLoaiTivi = new DataGridViewTextBoxColumn();
            colHangSX = new DataGridViewTextBoxColumn();
            colNhaCungCap = new DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)dgvTivi).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(72, 22);
            label1.Name = "label1";
            label1.Size = new Size(54, 20);
            label1.TabIndex = 0;
            label1.Text = "Mã tivi";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(72, 75);
            label2.Name = "label2";
            label2.Size = new Size(56, 20);
            label2.TabIndex = 1;
            label2.Text = "Tên tivi";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(72, 125);
            label3.Name = "label3";
            label3.Size = new Size(79, 20);
            label3.TabIndex = 2;
            label3.Text = "Kích thước";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(381, 22);
            label4.Name = "label4";
            label4.Size = new Size(95, 20);
            label4.TabIndex = 3;
            label4.Text = "Độ phân giải";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(385, 75);
            label5.Name = "label5";
            label5.Size = new Size(91, 20);
            label5.TabIndex = 4;
            label5.Text = "Đơn giá bán";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(385, 125);
            label6.Name = "label6";
            label6.Size = new Size(99, 20);
            label6.TabIndex = 5;
            label6.Text = "Đơn giá nhập";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(712, 22);
            label7.Name = "label7";
            label7.Size = new Size(73, 20);
            label7.TabIndex = 6;
            label7.Text = "Số lượng ";
            label7.Click += label7_Click;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(712, 75);
            label8.Name = "label8";
            label8.Size = new Size(61, 20);
            label8.TabIndex = 7;
            label8.Text = "Loại tivi";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(712, 125);
            label9.Name = "label9";
            label9.Size = new Size(107, 20);
            label9.TabIndex = 8;
            label9.Text = "Hãng sản xuất ";
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Location = new Point(1067, 22);
            label10.Name = "label10";
            label10.Size = new Size(100, 20);
            label10.TabIndex = 9;
            label10.Text = "Nhà cung cấp";
            // 
            // cboLoaiTivi
            // 
            cboLoaiTivi.FormattingEnabled = true;
            cboLoaiTivi.Location = new Point(821, 72);
            cboLoaiTivi.Name = "cboLoaiTivi";
            cboLoaiTivi.Size = new Size(151, 28);
            cboLoaiTivi.TabIndex = 10;
            // 
            // cboHangSX
            // 
            cboHangSX.FormattingEnabled = true;
            cboHangSX.Location = new Point(821, 122);
            cboHangSX.Name = "cboHangSX";
            cboHangSX.Size = new Size(151, 28);
            cboHangSX.TabIndex = 11;
            // 
            // cboNhaCungCap
            // 
            cboNhaCungCap.FormattingEnabled = true;
            cboNhaCungCap.Location = new Point(1173, 19);
            cboNhaCungCap.Name = "cboNhaCungCap";
            cboNhaCungCap.Size = new Size(151, 28);
            cboNhaCungCap.TabIndex = 12;
            // 
            // txtID
            // 
            txtID.Location = new Point(178, 19);
            txtID.Name = "txtID";
            txtID.Size = new Size(125, 27);
            txtID.TabIndex = 13;
            // 
            // txtTenTivi
            // 
            txtTenTivi.Location = new Point(178, 72);
            txtTenTivi.Name = "txtTenTivi";
            txtTenTivi.Size = new Size(125, 27);
            txtTenTivi.TabIndex = 14;
            // 
            // txtKichThuoc
            // 
            txtKichThuoc.Location = new Point(178, 122);
            txtKichThuoc.Name = "txtKichThuoc";
            txtKichThuoc.Size = new Size(125, 27);
            txtKichThuoc.TabIndex = 15;
            // 
            // txtDoPhanGiai
            // 
            txtDoPhanGiai.Location = new Point(494, 19);
            txtDoPhanGiai.Name = "txtDoPhanGiai";
            txtDoPhanGiai.Size = new Size(125, 27);
            txtDoPhanGiai.TabIndex = 16;
            // 
            // txtDonGiaBan
            // 
            txtDonGiaBan.Location = new Point(494, 72);
            txtDonGiaBan.Name = "txtDonGiaBan";
            txtDonGiaBan.Size = new Size(125, 27);
            txtDonGiaBan.TabIndex = 17;
            // 
            // txtDonGiaNhap
            // 
            txtDonGiaNhap.Location = new Point(494, 122);
            txtDonGiaNhap.Name = "txtDonGiaNhap";
            txtDonGiaNhap.Size = new Size(125, 27);
            txtDonGiaNhap.TabIndex = 18;
            // 
            // txtSoLuong
            // 
            txtSoLuong.Location = new Point(821, 19);
            txtSoLuong.Name = "txtSoLuong";
            txtSoLuong.Size = new Size(125, 27);
            txtSoLuong.TabIndex = 19;
            // 
            // btnThoat
            // 
            btnThoat.Location = new Point(1141, 417);
            btnThoat.Name = "btnThoat";
            btnThoat.Size = new Size(94, 29);
            btnThoat.TabIndex = 25;
            btnThoat.Text = "Thoát";
            btnThoat.UseVisualStyleBackColor = true;
            // 
            // btnHuy
            // 
            btnHuy.Location = new Point(952, 417);
            btnHuy.Name = "btnHuy";
            btnHuy.Size = new Size(94, 29);
            btnHuy.TabIndex = 24;
            btnHuy.Text = "Huỷ";
            btnHuy.UseVisualStyleBackColor = true;
            // 
            // btnLuu
            // 
            btnLuu.Location = new Point(774, 417);
            btnLuu.Name = "btnLuu";
            btnLuu.Size = new Size(94, 29);
            btnLuu.TabIndex = 23;
            btnLuu.Text = "Lưu";
            btnLuu.UseVisualStyleBackColor = true;
            // 
            // btnXoa
            // 
            btnXoa.Location = new Point(575, 417);
            btnXoa.Name = "btnXoa";
            btnXoa.Size = new Size(94, 29);
            btnXoa.TabIndex = 22;
            btnXoa.Text = "Xoá";
            btnXoa.UseVisualStyleBackColor = true;
            // 
            // btnSua
            // 
            btnSua.Location = new Point(308, 417);
            btnSua.Name = "btnSua";
            btnSua.Size = new Size(94, 29);
            btnSua.TabIndex = 21;
            btnSua.Text = "Sửa";
            btnSua.UseVisualStyleBackColor = true;
            // 
            // btnThem
            // 
            btnThem.Location = new Point(80, 417);
            btnThem.Name = "btnThem";
            btnThem.Size = new Size(94, 29);
            btnThem.TabIndex = 20;
            btnThem.Text = "Thêm ";
            btnThem.UseVisualStyleBackColor = true;
            // 
            // dgvTivi
            // 
            dgvTivi.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvTivi.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvTivi.Columns.AddRange(new DataGridViewColumn[] { colMaTivi, colTenTivi, colKichThuoc, colDoPhanGiai, colDonGiaBan, colDonGiaNhap, colSoLuong, colLoaiTivi, colHangSX, colNhaCungCap });
            dgvTivi.Location = new Point(3, 182);
            dgvTivi.Name = "dgvTivi";
            dgvTivi.RowHeadersWidth = 51;
            dgvTivi.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvTivi.Size = new Size(1359, 188);
            dgvTivi.TabIndex = 26;
            // 
            // colMaTivi
            // 
            colMaTivi.HeaderText = "Mã tivi";
            colMaTivi.MinimumWidth = 6;
            colMaTivi.Name = "colMaTivi";
            // 
            // colTenTivi
            // 
            colTenTivi.HeaderText = "Tên tivi";
            colTenTivi.MinimumWidth = 6;
            colTenTivi.Name = "colTenTivi";
            // 
            // colKichThuoc
            // 
            colKichThuoc.HeaderText = "Kích thước ";
            colKichThuoc.MinimumWidth = 6;
            colKichThuoc.Name = "colKichThuoc";
            // 
            // colDoPhanGiai
            // 
            colDoPhanGiai.HeaderText = "Độ phân giải";
            colDoPhanGiai.MinimumWidth = 6;
            colDoPhanGiai.Name = "colDoPhanGiai";
            // 
            // colDonGiaBan
            // 
            colDonGiaBan.HeaderText = "Đơn giá bán ";
            colDonGiaBan.MinimumWidth = 6;
            colDonGiaBan.Name = "colDonGiaBan";
            // 
            // colDonGiaNhap
            // 
            colDonGiaNhap.HeaderText = "Đơn giá nhập ";
            colDonGiaNhap.MinimumWidth = 6;
            colDonGiaNhap.Name = "colDonGiaNhap";
            // 
            // colSoLuong
            // 
            colSoLuong.HeaderText = "Số lượng ";
            colSoLuong.MinimumWidth = 6;
            colSoLuong.Name = "colSoLuong";
            // 
            // colLoaiTivi
            // 
            colLoaiTivi.HeaderText = "Loaị tivi";
            colLoaiTivi.MinimumWidth = 6;
            colLoaiTivi.Name = "colLoaiTivi";
            // 
            // colHangSX
            // 
            colHangSX.HeaderText = "Hãng sản xuất ";
            colHangSX.MinimumWidth = 6;
            colHangSX.Name = "colHangSX";
            // 
            // colNhaCungCap
            // 
            colNhaCungCap.HeaderText = "Nhà cung cấp";
            colNhaCungCap.MinimumWidth = 6;
            colNhaCungCap.Name = "colNhaCungCap";
            // 
            // frmTivi
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1363, 471);
            Controls.Add(dgvTivi);
            Controls.Add(btnThoat);
            Controls.Add(btnHuy);
            Controls.Add(btnLuu);
            Controls.Add(btnXoa);
            Controls.Add(btnSua);
            Controls.Add(btnThem);
            Controls.Add(txtSoLuong);
            Controls.Add(txtDonGiaNhap);
            Controls.Add(txtDonGiaBan);
            Controls.Add(txtDoPhanGiai);
            Controls.Add(txtKichThuoc);
            Controls.Add(txtTenTivi);
            Controls.Add(txtID);
            Controls.Add(cboNhaCungCap);
            Controls.Add(cboHangSX);
            Controls.Add(cboLoaiTivi);
            Controls.Add(label10);
            Controls.Add(label9);
            Controls.Add(label8);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "frmTivi";
            Text = "frmTivi";
            Load += frmTivi_Load;
            ((System.ComponentModel.ISupportInitialize)dgvTivi).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        private void label7_Click(object sender, EventArgs e)
        {
            throw new NotImplementedException();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private Label label7;
        private Label label8;
        private Label label9;
        private Label label10;
        private ComboBox cboLoaiTivi;
        private ComboBox cboHangSX;
        private ComboBox cboNhaCungCap;
        private TextBox txtID;
        private TextBox txtTenTivi;
        private TextBox txtKichThuoc;
        private TextBox txtDoPhanGiai;
        private TextBox txtDonGiaBan;
        private TextBox txtDonGiaNhap;
        private TextBox txtSoLuong;
        private Button btnThoat;
        private Button btnHuy;
        private Button btnLuu;
        private Button btnXoa;
        private Button btnSua;
        private Button btnThem;
        private DataGridView dgvTivi;
        private DataGridViewTextBoxColumn colMaTivi;
        private DataGridViewTextBoxColumn colTenTivi;
        private DataGridViewTextBoxColumn colKichThuoc;
        private DataGridViewTextBoxColumn colDoPhanGiai;
        private DataGridViewTextBoxColumn colDonGiaBan;
        private DataGridViewTextBoxColumn colDonGiaNhap;
        private DataGridViewTextBoxColumn colSoLuong;
        private DataGridViewTextBoxColumn colLoaiTivi;
        private DataGridViewTextBoxColumn colHangSX;
        private DataGridViewTextBoxColumn colNhaCungCap;
    }
}