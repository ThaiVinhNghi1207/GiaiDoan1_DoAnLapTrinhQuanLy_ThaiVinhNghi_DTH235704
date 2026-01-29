namespace QuanLyCuaHangTivi.Forms
{
    partial class frmLoaiTivi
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
            txtID = new TextBox();
            txtTenLoai = new TextBox();
            dgvLoaiTivi = new DataGridView();
            btnThoat = new Button();
            btnHuy = new Button();
            btnLuu = new Button();
            btnXoa = new Button();
            btnSua = new Button();
            btnThem = new Button();
            colID = new DataGridViewTextBoxColumn();
            colTenLoai = new DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)dgvLoaiTivi).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(131, 29);
            label1.Name = "label1";
            label1.Size = new Size(59, 20);
            label1.TabIndex = 0;
            label1.Text = "Mã loại";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(131, 87);
            label2.Name = "label2";
            label2.Size = new Size(61, 20);
            label2.TabIndex = 1;
            label2.Text = "Tên loại";
            // 
            // txtID
            // 
            txtID.Location = new Point(271, 26);
            txtID.Name = "txtID";
            txtID.ReadOnly = true;
            txtID.Size = new Size(125, 27);
            txtID.TabIndex = 2;
            // 
            // txtTenLoai
            // 
            txtTenLoai.Location = new Point(271, 84);
            txtTenLoai.Name = "txtTenLoai";
            txtTenLoai.Size = new Size(125, 27);
            txtTenLoai.TabIndex = 3;
            // 
            // dgvLoaiTivi
            // 
            dgvLoaiTivi.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvLoaiTivi.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvLoaiTivi.Columns.AddRange(new DataGridViewColumn[] { colID, colTenLoai });
            dgvLoaiTivi.Location = new Point(2, 169);
            dgvLoaiTivi.Name = "dgvLoaiTivi";
            dgvLoaiTivi.RowHeadersWidth = 51;
            dgvLoaiTivi.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvLoaiTivi.Size = new Size(1375, 188);
            dgvLoaiTivi.TabIndex = 4;
            // 
            // btnThoat
            // 
            btnThoat.Location = new Point(1158, 398);
            btnThoat.Name = "btnThoat";
            btnThoat.Size = new Size(94, 29);
            btnThoat.TabIndex = 18;
            btnThoat.Text = "Thoát";
            btnThoat.UseVisualStyleBackColor = true;
            // 
            // btnHuy
            // 
            btnHuy.Location = new Point(969, 398);
            btnHuy.Name = "btnHuy";
            btnHuy.Size = new Size(94, 29);
            btnHuy.TabIndex = 17;
            btnHuy.Text = "Huỷ";
            btnHuy.UseVisualStyleBackColor = true;
            // 
            // btnLuu
            // 
            btnLuu.Location = new Point(791, 398);
            btnLuu.Name = "btnLuu";
            btnLuu.Size = new Size(94, 29);
            btnLuu.TabIndex = 16;
            btnLuu.Text = "Lưu";
            btnLuu.UseVisualStyleBackColor = true;
            // 
            // btnXoa
            // 
            btnXoa.Location = new Point(592, 398);
            btnXoa.Name = "btnXoa";
            btnXoa.Size = new Size(94, 29);
            btnXoa.TabIndex = 15;
            btnXoa.Text = "Xoá";
            btnXoa.UseVisualStyleBackColor = true;
            // 
            // btnSua
            // 
            btnSua.Location = new Point(325, 398);
            btnSua.Name = "btnSua";
            btnSua.Size = new Size(94, 29);
            btnSua.TabIndex = 14;
            btnSua.Text = "Sửa";
            btnSua.UseVisualStyleBackColor = true;
            // 
            // btnThem
            // 
            btnThem.Location = new Point(97, 398);
            btnThem.Name = "btnThem";
            btnThem.Size = new Size(94, 29);
            btnThem.TabIndex = 13;
            btnThem.Text = "Thêm ";
            btnThem.UseVisualStyleBackColor = true;
            // 
            // colID
            // 
            colID.HeaderText = "Mã loại";
            colID.MinimumWidth = 6;
            colID.Name = "colID";
            // 
            // colTenLoai
            // 
            colTenLoai.HeaderText = "Tên loại";
            colTenLoai.MinimumWidth = 6;
            colTenLoai.Name = "colTenLoai";
            // 
            // frmLoaiTivi
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1378, 450);
            Controls.Add(btnThoat);
            Controls.Add(btnHuy);
            Controls.Add(btnLuu);
            Controls.Add(btnXoa);
            Controls.Add(btnSua);
            Controls.Add(btnThem);
            Controls.Add(dgvLoaiTivi);
            Controls.Add(txtTenLoai);
            Controls.Add(txtID);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "frmLoaiTivi";
            Text = "frmLoaiTivi";
            Load += frmLoaiTivi_Load;
            ((System.ComponentModel.ISupportInitialize)dgvLoaiTivi).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private TextBox txtID;
        private TextBox txtTenLoai;
        private DataGridView dgvLoaiTivi;
        private Button btnThoat;
        private Button btnHuy;
        private Button btnLuu;
        private Button btnXoa;
        private Button btnSua;
        private Button btnThem;
        private DataGridViewTextBoxColumn colID;
        private DataGridViewTextBoxColumn colTenLoai;
    }
}