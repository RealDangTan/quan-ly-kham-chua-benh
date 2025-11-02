namespace QuanLyKhamChuaBenh
{
    partial class PhongKhamForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.DataGridView grid;
        private System.Windows.Forms.Panel panelTop;
        private System.Windows.Forms.Label lblSearch;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.Button btnRefresh, btnAdd, btnEdit, btnDelete;

        private System.Windows.Forms.DataGridViewTextBoxColumn colMaPhong, colTenPhong, colMaKhoa;

        protected override void Dispose(bool disposing) { if (disposing && (components != null)) components.Dispose(); base.Dispose(disposing); }

        private void InitializeComponent()
        {
            this.grid = new System.Windows.Forms.DataGridView();
            this.colMaPhong = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTenPhong = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colMaKhoa = new System.Windows.Forms.DataGridViewTextBoxColumn();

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
            this.grid.AllowUserToAddRows = false; this.grid.AllowUserToDeleteRows = false; this.grid.ReadOnly = true;
            this.grid.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect; this.grid.MultiSelect = false;
            this.grid.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grid.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] { this.colMaPhong, this.colTenPhong, this.colMaKhoa });
            this.colMaPhong.DataPropertyName = "MaPhong"; this.colMaPhong.HeaderText = "Mã"; this.colMaPhong.Width = 60;
            this.colTenPhong.DataPropertyName = "TenPhong"; this.colTenPhong.HeaderText = "Tên phòng"; this.colTenPhong.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.colMaKhoa.DataPropertyName = "MaKhoa"; this.colMaKhoa.HeaderText = "Mã khoa"; this.colMaKhoa.Width = 90;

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

            // form
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Text = "Phòng khám";
            this.ClientSize = new System.Drawing.Size(900, 550);
            this.Controls.Add(this.grid);
            this.Controls.Add(this.panelTop);
            this.Load += new System.EventHandler(this.PhongKhamForm_Load);

            ((System.ComponentModel.ISupportInitialize)(this.grid)).EndInit();
            this.panelTop.ResumeLayout(false); this.panelTop.PerformLayout();
            this.ResumeLayout(false);
        }
    }
}
