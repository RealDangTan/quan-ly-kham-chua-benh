namespace QuanLyKhamChuaBenh
{
    partial class DonThuocForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.SplitContainer split;
        private System.Windows.Forms.DataGridView gridHeader;
        private System.Windows.Forms.Panel panelHeaderTop;
        private System.Windows.Forms.TextBox txtSearchHeader;
        private System.Windows.Forms.Button btnRefreshHeader, btnAddHeader, btnEditHeader, btnDeleteHeader;
        private System.Windows.Forms.Label lblHeaderSearch;

        private System.Windows.Forms.DataGridViewTextBoxColumn colMaDon, colMaHS, colNgayLap, colGhiChu;

        private System.Windows.Forms.DataGridView gridDetail;
        private System.Windows.Forms.Panel panelDetailTop;
        private System.Windows.Forms.Button btnAddDetail, btnEditDetail, btnDeleteDetail;
        private System.Windows.Forms.Label lblDonInfo;

        private System.Windows.Forms.DataGridViewTextBoxColumn colDtlMaDon, colDtlMaThuoc, colDtlSoLuong, colDtlDonGia;

        protected override void Dispose(bool disposing) { if (disposing && (components != null)) components.Dispose(); base.Dispose(disposing); }

        private void InitializeComponent()
        {
            this.split = new System.Windows.Forms.SplitContainer();
            this.gridHeader = new System.Windows.Forms.DataGridView();
            this.colMaDon = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colMaHS = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colNgayLap = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colGhiChu = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.panelHeaderTop = new System.Windows.Forms.Panel();
            this.lblHeaderSearch = new System.Windows.Forms.Label();
            this.txtSearchHeader = new System.Windows.Forms.TextBox();
            this.btnRefreshHeader = new System.Windows.Forms.Button();
            this.btnAddHeader = new System.Windows.Forms.Button();
            this.btnEditHeader = new System.Windows.Forms.Button();
            this.btnDeleteHeader = new System.Windows.Forms.Button();

            this.gridDetail = new System.Windows.Forms.DataGridView();
            this.colDtlMaDon = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDtlMaThuoc = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDtlSoLuong = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDtlDonGia = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.panelDetailTop = new System.Windows.Forms.Panel();
            this.lblDonInfo = new System.Windows.Forms.Label();
            this.btnAddDetail = new System.Windows.Forms.Button();
            this.btnEditDetail = new System.Windows.Forms.Button();
            this.btnDeleteDetail = new System.Windows.Forms.Button();

            ((System.ComponentModel.ISupportInitialize)(this.split)).BeginInit();
            this.split.Panel1.SuspendLayout();
            this.split.Panel2.SuspendLayout();
            this.split.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridHeader)).BeginInit();
            this.panelHeaderTop.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridDetail)).BeginInit();
            this.panelDetailTop.SuspendLayout();
            this.SuspendLayout();

            // split
            this.split.Dock = System.Windows.Forms.DockStyle.Fill;
            this.split.Orientation = System.Windows.Forms.Orientation.Horizontal;
            this.split.SplitterDistance = 260;

            // Header grid
            this.gridHeader.AllowUserToAddRows = false; this.gridHeader.AllowUserToDeleteRows = false; this.gridHeader.ReadOnly = true;
            this.gridHeader.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect; this.gridHeader.MultiSelect = false;
            this.gridHeader.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gridHeader.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] { this.colMaDon, this.colMaHS, this.colNgayLap, this.colGhiChu });
            this.gridHeader.SelectionChanged += new System.EventHandler(this.gridHeader_SelectionChanged);

            this.colMaDon.DataPropertyName = "MaDon"; this.colMaDon.HeaderText = "Mã đơn"; this.colMaDon.Width = 80; this.colMaDon.Name = "colMaDon";
            this.colMaHS.DataPropertyName = "MaHS"; this.colMaHS.HeaderText = "Mã HS"; this.colMaHS.Width = 80; this.colMaHS.Name = "colMaHS";
            this.colNgayLap.DataPropertyName = "NgayLap"; this.colNgayLap.HeaderText = "Ngày lập"; this.colNgayLap.Width = 120; this.colNgayLap.Name = "colNgayLap";
            this.colGhiChu.DataPropertyName = "GhiChu"; this.colGhiChu.HeaderText = "Ghi chú"; this.colGhiChu.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill; this.colGhiChu.Name = "colGhiChu";

            // Header panel
            this.panelHeaderTop.Dock = System.Windows.Forms.DockStyle.Top; this.panelHeaderTop.Height = 42;
            this.panelHeaderTop.Controls.Add(this.lblHeaderSearch); this.panelHeaderTop.Controls.Add(this.txtSearchHeader);
            this.panelHeaderTop.Controls.Add(this.btnRefreshHeader); this.panelHeaderTop.Controls.Add(this.btnAddHeader);
            this.panelHeaderTop.Controls.Add(this.btnEditHeader); this.panelHeaderTop.Controls.Add(this.btnDeleteHeader);

            this.lblHeaderSearch.AutoSize = true; this.lblHeaderSearch.Text = "Tìm:"; this.lblHeaderSearch.Location = new System.Drawing.Point(8, 13);
            this.txtSearchHeader.Location = new System.Drawing.Point(40, 10); this.txtSearchHeader.Width = 200;
            this.txtSearchHeader.TextChanged += new System.EventHandler(this.txtSearchHeader_TextChanged);
            this.btnRefreshHeader.Text = "Tải lại"; this.btnRefreshHeader.Location = new System.Drawing.Point(250, 8);
            this.btnRefreshHeader.Click += new System.EventHandler(this.btnRefreshHeader_Click);
            this.btnAddHeader.Text = "Thêm"; this.btnAddHeader.Location = new System.Drawing.Point(330, 8);
            this.btnAddHeader.Click += new System.EventHandler(this.btnAddHeader_Click);
            this.btnEditHeader.Text = "Sửa"; this.btnEditHeader.Location = new System.Drawing.Point(410, 8);
            this.btnEditHeader.Click += new System.EventHandler(this.btnEditHeader_Click);
            this.btnDeleteHeader.Text = "Xóa"; this.btnDeleteHeader.Location = new System.Drawing.Point(490, 8);
            this.btnDeleteHeader.Click += new System.EventHandler(this.btnDeleteHeader_Click);

            // Detail grid
            this.gridDetail.AllowUserToAddRows = false; this.gridDetail.AllowUserToDeleteRows = false; this.gridDetail.ReadOnly = true;
            this.gridDetail.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect; this.gridDetail.MultiSelect = false;
            this.gridDetail.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gridDetail.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] { this.colDtlMaDon, this.colDtlMaThuoc, this.colDtlSoLuong, this.colDtlDonGia });

            this.colDtlMaDon.DataPropertyName = "MaDon"; this.colDtlMaDon.HeaderText = "Mã đơn"; this.colDtlMaDon.Width = 80; this.colDtlMaDon.Name = "colDtlMaDon";
            this.colDtlMaThuoc.DataPropertyName = "MaThuoc"; this.colDtlMaThuoc.HeaderText = "Mã thuốc"; this.colDtlMaThuoc.Width = 100; this.colDtlMaThuoc.Name = "colDtlMaThuoc";
            this.colDtlSoLuong.DataPropertyName = "SoLuong"; this.colDtlSoLuong.HeaderText = "Số lượng"; this.colDtlSoLuong.Width = 100; this.colDtlSoLuong.Name = "colDtlSoLuong";
            this.colDtlDonGia.DataPropertyName = "DonGia"; this.colDtlDonGia.HeaderText = "Đơn giá"; this.colDtlDonGia.Width = 120; this.colDtlDonGia.Name = "colDtlDonGia";

            // Detail panel
            this.panelDetailTop.Dock = System.Windows.Forms.DockStyle.Top; this.panelDetailTop.Height = 42;
            this.panelDetailTop.Controls.Add(this.lblDonInfo);
            this.panelDetailTop.Controls.Add(this.btnAddDetail);
            this.panelDetailTop.Controls.Add(this.btnEditDetail);
            this.panelDetailTop.Controls.Add(this.btnDeleteDetail);

            this.lblDonInfo.AutoSize = true; this.lblDonInfo.Location = new System.Drawing.Point(8, 13);
            this.lblDonInfo.Text = "Chi tiết đơn: ";
            this.btnAddDetail.Text = "Thêm CT"; this.btnAddDetail.Location = new System.Drawing.Point(400, 8);
            this.btnAddDetail.Click += new System.EventHandler(this.btnAddDetail_Click);
            this.btnEditDetail.Text = "Sửa CT"; this.btnEditDetail.Location = new System.Drawing.Point(480, 8);
            this.btnEditDetail.Click += new System.EventHandler(this.btnEditDetail_Click);
            this.btnDeleteDetail.Text = "Xóa CT"; this.btnDeleteDetail.Location = new System.Drawing.Point(560, 8);
            this.btnDeleteDetail.Click += new System.EventHandler(this.btnDeleteDetail_Click);

            // Assemble
            this.split.Panel1.Controls.Add(this.gridHeader);
            this.split.Panel1.Controls.Add(this.panelHeaderTop);
            this.split.Panel2.Controls.Add(this.gridDetail);
            this.split.Panel2.Controls.Add(this.panelDetailTop);

            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Text = "Đơn thuốc";
            this.ClientSize = new System.Drawing.Size(1100, 650);
            this.Controls.Add(this.split);
            this.Load += new System.EventHandler(this.DonThuocForm_Load);

            this.split.Panel1.ResumeLayout(false);
            this.split.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.split)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridHeader)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridDetail)).EndInit();
            this.panelHeaderTop.ResumeLayout(false); this.panelHeaderTop.PerformLayout();
            this.panelDetailTop.ResumeLayout(false); this.panelDetailTop.PerformLayout();
            this.ResumeLayout(false);
        }
    }
}
