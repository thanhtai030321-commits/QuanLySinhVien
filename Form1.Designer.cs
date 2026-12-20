namespace QuanLySinhVien
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            lblHoTen = new Label();
            lblDiem = new Label();
            lblLop = new Label();
            txtHoTen = new TextBox();
            txtDiem = new TextBox();
            cboLop = new ComboBox();
            btnThem = new Button();
            btnSua = new Button();
            btnXoa = new Button();
            btnTaiLai = new Button();
            btnLocDat = new Button();
            dgvSinhVien = new DataGridView();
            lblTrangThai = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvSinhVien).BeginInit();
            SuspendLayout();

            // lblHoTen
            lblHoTen.AutoSize = true;
            lblHoTen.Location = new Point(25, 24);
            lblHoTen.Name = "lblHoTen";
            lblHoTen.Text = "Họ tên:";

            // txtHoTen
            txtHoTen.Location = new Point(105, 20);
            txtHoTen.Name = "txtHoTen";
            txtHoTen.Size = new Size(250, 27);

            // lblDiem
            lblDiem.AutoSize = true;
            lblDiem.Location = new Point(380, 24);
            lblDiem.Name = "lblDiem";
            lblDiem.Text = "Điểm:";

            // txtDiem
            txtDiem.Location = new Point(450, 20);
            txtDiem.Name = "txtDiem";
            txtDiem.Size = new Size(100, 27);

            // lblLop
            lblLop.AutoSize = true;
            lblLop.Location = new Point(575, 24);
            lblLop.Name = "lblLop";
            lblLop.Text = "Lớp:";

            // cboLop
            cboLop.DropDownStyle = ComboBoxStyle.DropDownList;
            cboLop.Location = new Point(630, 20);
            cboLop.Name = "cboLop";
            cboLop.Size = new Size(180, 28);

            // btnThem
            btnThem.Location = new Point(25, 68);
            btnThem.Name = "btnThem";
            btnThem.Size = new Size(100, 38);
            btnThem.Text = "Thêm";
            btnThem.Click += btnThem_Click;

            // btnSua
            btnSua.Location = new Point(135, 68);
            btnSua.Name = "btnSua";
            btnSua.Size = new Size(100, 38);
            btnSua.Text = "Sửa";
            btnSua.Click += btnSua_Click;

            // btnXoa
            btnXoa.Location = new Point(245, 68);
            btnXoa.Name = "btnXoa";
            btnXoa.Size = new Size(100, 38);
            btnXoa.Text = "Xóa";
            btnXoa.Click += btnXoa_Click;

            // btnTaiLai
            btnTaiLai.Location = new Point(355, 68);
            btnTaiLai.Name = "btnTaiLai";
            btnTaiLai.Size = new Size(165, 38);
            btnTaiLai.Text = "Tải lại danh sách";
            btnTaiLai.Click += btnTaiLai_Click;

            // btnLocDat
            btnLocDat.Location = new Point(530, 68);
            btnLocDat.Name = "btnLocDat";
            btnLocDat.Size = new Size(180, 38);
            btnLocDat.Text = "Lọc SV đạt (LINQ)";
            btnLocDat.Click += btnLocDat_Click;

            // dgvSinhVien - Tự động phóng to full màn hình
            dgvSinhVien.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvSinhVien.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvSinhVien.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvSinhVien.Location = new Point(25, 125);
            dgvSinhVien.Name = "dgvSinhVien";
            dgvSinhVien.ReadOnly = true;
            dgvSinhVien.RowTemplate.Height = 30;
            dgvSinhVien.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvSinhVien.Size = new Size(850, 365);
            dgvSinhVien.SelectionChanged += dgvSinhVien_SelectionChanged;

            // lblTrangThai - Luôn bám ở góc dưới bên trái
            lblTrangThai.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            lblTrangThai.AutoSize = true;
            lblTrangThai.Location = new Point(25, 505);
            lblTrangThai.Name = "lblTrangThai";
            lblTrangThai.Text = "Sẵn sàng...";

            // Form1
            ClientSize = new Size(900, 545);
            Font = new Font("Segoe UI", 11F);
            StartPosition = FormStartPosition.CenterScreen;
            Controls.Add(lblHoTen);
            Controls.Add(txtHoTen);
            Controls.Add(lblDiem);
            Controls.Add(txtDiem);
            Controls.Add(lblLop);
            Controls.Add(cboLop);
            Controls.Add(btnThem);
            Controls.Add(btnSua);
            Controls.Add(btnXoa);
            Controls.Add(btnTaiLai);
            Controls.Add(btnLocDat);
            Controls.Add(dgvSinhVien);
            Controls.Add(lblTrangThai);
            Name = "Form1";
            Text = "Quản lý Sinh viên - EF Core CRUD (Tuần 5)";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)dgvSinhVien).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblHoTen;
        private Label lblDiem;
        private Label lblLop;
        private TextBox txtHoTen;
        private TextBox txtDiem;
        private ComboBox cboLop;
        private Button btnThem;
        private Button btnSua;
        private Button btnXoa;
        private Button btnTaiLai;
        private Button btnLocDat;
        private DataGridView dgvSinhVien;
        private Label lblTrangThai;
    }
}
