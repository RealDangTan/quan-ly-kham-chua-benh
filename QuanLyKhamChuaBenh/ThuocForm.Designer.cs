namespace QuanLyKhamChuaBenh
{
    partial class ThuocForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.DataGridView grid;
        private System.Windows.Forms.Panel panelTop;
        private System.Windows.Forms.Label lblSearch;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.Button btnRefresh;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Button btnEdit;
        private System.Windows.Forms.Button btnDelete;

        private System.Windows.Forms.DataGridViewTextBoxColumn colMaThuoc;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTenThuoc;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDonViTinh;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDonGia;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSoLuongTon;
        private System.Windows.Forms.DataGridViewTextBoxColumn colXuatXu;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.grid = new System.Windows.Forms.DataGridView();
            this.colMaThuoc = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTenThuoc = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDonViTinh = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDonGia = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colSoLuongTon = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colXuatXu = new System.Windows.Forms.DataGridViewTextBoxColumn();

            this.panelTop = new System.Windows.Forms.Panel();
            this.lblSearch = new System.Windows.Forms.Label();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.btnRefresh = new System.Windows.Forms.Button();
            this.btnAdd = new System.Windows.Forms.Button();
            this.btnEdit = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();

            ((System.ComponentModel.ISupportInitialize)(this.grid)).BeginInit();
            this.panelTop.SuspendLayout();
            this.SuspendLayout();

            // grid
            this.grid.AllowUserToAddRows = false;
            this.grid.AllowUserToDeleteRows = false;
            this.grid.ReadOnly = true;
            this.grid.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.grid.MultiSelect = false;
            this.grid.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grid.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
                this.colMaThuoc, this.colTenThuoc, this.colDonViTinh, this.colDonGia, this.colSoLuongTon, this.colXuatXu
            });

            this.colMaThuoc.DataPropertyName = "MaThuoc"; this.colMaThuoc.HeaderText = "Mã"; this.colMaThuoc.Width = 60;
            this.colTenThuoc.DataPropertyName = "TenThuoc"; this.colTenThuoc.HeaderText = "Tên thuốc"; this.colTenThuoc.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.colDonViTinh.DataPropertyName = "DonViTinh"; this.colDonViTinh.HeaderText = "ĐVT"; this.colDonViTinh.Width = 80;
            this.colDonGia.DataPropertyName = "DonGia"; this.colDonGia.HeaderText = "Đơn giá"; this.colDonGia.Width = 110;
            this.colSoLuongTon.DataPropertyName = "SoLuongTon"; this.colSoLuongTon.HeaderText = "Tồn"; this.colSoLuongTon.Width = 80;
            this.colXuatXu.DataPropertyName = "XuatXu"; this.colXuatXu.HeaderText = "Xuất xứ"; this.colXuatXu.Width = 140;

            // panelTop
            this.panelTop.Dock = System.Windows.Forms.DockStyle.Top; this.panelTop.Height = 42;
            this.panelTop.Controls.Add(this.lblSearch); this.panelTop.Controls.Add(this.txtSearch);
            this.panelTop.Controls.Add(this.btnRefresh); this.panelTop.Controls.Add(this.btnAdd);
            this.panelTop.Controls.Add(this.btnEdit); this.panelTop.Controls.Add(this.btnDelete);

            this.lblSearch.AutoSize = true; this.lblSearch.Location = new System.Drawing.Point(8, 13); this.lblSearch.Text = "Tìm:";
            this.txtSearch.Location = new System.Drawing.Point(40, 10); this.txtSearch.Width = 220;
            this.txtSearch.TextChanged += new System.EventHandler(this.txtSearch_TextChanged);
            this.btnRefresh.Text = "Tải lại"; this.btnRefresh.Location = new System.Drawing.Point(270, 8);
            this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);
            this.btnAdd.Text = "Thêm"; this.btnAdd.Location = new System.Drawing.Point(350, 8);
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
            this.btnEdit.Text = "Sửa"; this.btnEdit.Location = new System.Drawing.Point(430, 8);
            this.btnEdit.Click += new System.EventHandler(this.btnEdit_Click);
            this.btnDelete.Text = "Xóa"; this.btnDelete.Location = new System.Drawing.Point(510, 8);
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);

            // ThuocForm
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Text = "Thuốc";
            this.ClientSize = new System.Drawing.Size(1000, 600);
            this.Controls.Add(this.grid);
            this.Controls.Add(this.panelTop);
            this.Load += new System.EventHandler(this.ThuocForm_Load);

            ((System.ComponentModel.ISupportInitialize)(this.grid)).EndInit();
            this.panelTop.ResumeLayout(false);
            this.panelTop.PerformLayout();
            this.ResumeLayout(false);
        }
    }
}
