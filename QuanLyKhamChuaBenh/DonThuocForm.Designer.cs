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
            // 
            // split
            // 
            this.split.Dock = System.Windows.Forms.DockStyle.Fill;
            this.split.Location = new System.Drawing.Point(0, 0);
            this.split.Name = "split";
            this.split.Orientation = System.Windows.Forms.Orientation.Horizontal;
            // 
            // split.Panel1
            // 
            this.split.Panel1.Controls.Add(this.gridHeader);
            this.split.Panel1.Controls.Add(this.panelHeaderTop);
            // 
            // split.Panel2
            // 
            this.split.Panel2.Controls.Add(this.gridDetail);
            this.split.Panel2.Controls.Add(this.panelDetailTop);
            this.split.Size = new System.Drawing.Size(1100, 650);
            this.split.SplitterDistance = 71;
            this.split.TabIndex = 0;
            // 
            // gridHeader
            // 
            this.gridHeader.AllowUserToAddRows = false;
            this.gridHeader.AllowUserToDeleteRows = false;
            this.gridHeader.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colMaDon,
            this.colMaHS,
            this.colNgayLap,
            this.colGhiChu});
            this.gridHeader.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gridHeader.Location = new System.Drawing.Point(0, 42);
            this.gridHeader.MultiSelect = false;
            this.gridHeader.Name = "gridHeader";
            this.gridHeader.ReadOnly = true;
            this.gridHeader.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.gridHeader.Size = new System.Drawing.Size(150, 29);
            this.gridHeader.TabIndex = 0;
            this.gridHeader.SelectionChanged += new System.EventHandler(this.gridHeader_SelectionChanged);
            // 
            // colMaDon
            // 
            this.colMaDon.DataPropertyName = "MaDon";
            this.colMaDon.HeaderText = "Mã đơn";
            this.colMaDon.Name = "colMaDon";
            this.colMaDon.ReadOnly = true;
            this.colMaDon.Width = 80;
            // 
            // colMaHS
            // 
            this.colMaHS.DataPropertyName = "MaHS";
            this.colMaHS.HeaderText = "Mã HS";
            this.colMaHS.Name = "colMaHS";
            this.colMaHS.ReadOnly = true;
            this.colMaHS.Width = 80;
            // 
            // colNgayLap
            // 
            this.colNgayLap.DataPropertyName = "NgayLap";
            this.colNgayLap.HeaderText = "Ngày lập";
            this.colNgayLap.Name = "colNgayLap";
            this.colNgayLap.ReadOnly = true;
            this.colNgayLap.Width = 120;
            // 
            // colGhiChu
            // 
            this.colGhiChu.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.colGhiChu.DataPropertyName = "GhiChu";
            this.colGhiChu.HeaderText = "Ghi chú";
            this.colGhiChu.Name = "colGhiChu";
            this.colGhiChu.ReadOnly = true;
            // 
            // panelHeaderTop
            // 
            this.panelHeaderTop.Controls.Add(this.lblHeaderSearch);
            this.panelHeaderTop.Controls.Add(this.txtSearchHeader);
            this.panelHeaderTop.Controls.Add(this.btnRefreshHeader);
            this.panelHeaderTop.Controls.Add(this.btnAddHeader);
            this.panelHeaderTop.Controls.Add(this.btnEditHeader);
            this.panelHeaderTop.Controls.Add(this.btnDeleteHeader);
            this.panelHeaderTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelHeaderTop.Location = new System.Drawing.Point(0, 0);
            this.panelHeaderTop.Name = "panelHeaderTop";
            this.panelHeaderTop.Size = new System.Drawing.Size(150, 42);
            this.panelHeaderTop.TabIndex = 1;
            // 
            // lblHeaderSearch
            // 
            this.lblHeaderSearch.AutoSize = true;
            this.lblHeaderSearch.Location = new System.Drawing.Point(8, 13);
            this.lblHeaderSearch.Name = "lblHeaderSearch";
            this.lblHeaderSearch.Size = new System.Drawing.Size(27, 13);
            this.lblHeaderSearch.TabIndex = 0;
            this.lblHeaderSearch.Text = "Tìm:";
            // 
            // txtSearchHeader
            // 
            this.txtSearchHeader.Location = new System.Drawing.Point(40, 10);
            this.txtSearchHeader.Name = "txtSearchHeader";
            this.txtSearchHeader.Size = new System.Drawing.Size(200, 20);
            this.txtSearchHeader.TabIndex = 1;
            this.txtSearchHeader.TextChanged += new System.EventHandler(this.txtSearchHeader_TextChanged);
            // 
            // btnRefreshHeader
            // 
            this.btnRefreshHeader.Location = new System.Drawing.Point(250, 8);
            this.btnRefreshHeader.Name = "btnRefreshHeader";
            this.btnRefreshHeader.Size = new System.Drawing.Size(75, 23);
            this.btnRefreshHeader.TabIndex = 2;
            this.btnRefreshHeader.Text = "Tải lại";
            this.btnRefreshHeader.Click += new System.EventHandler(this.btnRefreshHeader_Click);
            // 
            // btnAddHeader
            // 
            this.btnAddHeader.Location = new System.Drawing.Point(330, 8);
            this.btnAddHeader.Name = "btnAddHeader";
            this.btnAddHeader.Size = new System.Drawing.Size(75, 23);
            this.btnAddHeader.TabIndex = 3;
            this.btnAddHeader.Text = "Thêm";
            this.btnAddHeader.Click += new System.EventHandler(this.btnAddHeader_Click);
            // 
            // btnEditHeader
            // 
            this.btnEditHeader.Location = new System.Drawing.Point(410, 8);
            this.btnEditHeader.Name = "btnEditHeader";
            this.btnEditHeader.Size = new System.Drawing.Size(75, 23);
            this.btnEditHeader.TabIndex = 4;
            this.btnEditHeader.Text = "Sửa";
            this.btnEditHeader.Click += new System.EventHandler(this.btnEditHeader_Click);
            // 
            // btnDeleteHeader
            // 
            this.btnDeleteHeader.Location = new System.Drawing.Point(490, 8);
            this.btnDeleteHeader.Name = "btnDeleteHeader";
            this.btnDeleteHeader.Size = new System.Drawing.Size(75, 23);
            this.btnDeleteHeader.TabIndex = 5;
            this.btnDeleteHeader.Text = "Xóa";
            this.btnDeleteHeader.Click += new System.EventHandler(this.btnDeleteHeader_Click);
            // 
            // gridDetail
            // 
            this.gridDetail.AllowUserToAddRows = false;
            this.gridDetail.AllowUserToDeleteRows = false;
            this.gridDetail.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colDtlMaDon,
            this.colDtlMaThuoc,
            this.colDtlSoLuong,
            this.colDtlDonGia});
            this.gridDetail.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gridDetail.Location = new System.Drawing.Point(0, 42);
            this.gridDetail.MultiSelect = false;
            this.gridDetail.Name = "gridDetail";
            this.gridDetail.ReadOnly = true;
            this.gridDetail.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.gridDetail.Size = new System.Drawing.Size(150, 0);
            this.gridDetail.TabIndex = 0;
            // 
            // colDtlMaDon
            // 
            this.colDtlMaDon.DataPropertyName = "MaDon";
            this.colDtlMaDon.HeaderText = "Mã đơn";
            this.colDtlMaDon.Name = "colDtlMaDon";
            this.colDtlMaDon.ReadOnly = true;
            this.colDtlMaDon.Width = 80;
            // 
            // colDtlMaThuoc
            // 
            this.colDtlMaThuoc.DataPropertyName = "MaThuoc";
            this.colDtlMaThuoc.HeaderText = "Mã thuốc";
            this.colDtlMaThuoc.Name = "colDtlMaThuoc";
            this.colDtlMaThuoc.ReadOnly = true;
            // 
            // colDtlSoLuong
            // 
            this.colDtlSoLuong.DataPropertyName = "SoLuong";
            this.colDtlSoLuong.HeaderText = "Số lượng";
            this.colDtlSoLuong.Name = "colDtlSoLuong";
            this.colDtlSoLuong.ReadOnly = true;
            // 
            // colDtlDonGia
            // 
            this.colDtlDonGia.DataPropertyName = "DonGia";
            this.colDtlDonGia.HeaderText = "Đơn giá";
            this.colDtlDonGia.Name = "colDtlDonGia";
            this.colDtlDonGia.ReadOnly = true;
            this.colDtlDonGia.Width = 120;
            // 
            // panelDetailTop
            // 
            this.panelDetailTop.Controls.Add(this.lblDonInfo);
            this.panelDetailTop.Controls.Add(this.btnAddDetail);
            this.panelDetailTop.Controls.Add(this.btnEditDetail);
            this.panelDetailTop.Controls.Add(this.btnDeleteDetail);
            this.panelDetailTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelDetailTop.Location = new System.Drawing.Point(0, 0);
            this.panelDetailTop.Name = "panelDetailTop";
            this.panelDetailTop.Size = new System.Drawing.Size(150, 42);
            this.panelDetailTop.TabIndex = 1;
            // 
            // lblDonInfo
            // 
            this.lblDonInfo.AutoSize = true;
            this.lblDonInfo.Location = new System.Drawing.Point(8, 13);
            this.lblDonInfo.Name = "lblDonInfo";
            this.lblDonInfo.Size = new System.Drawing.Size(67, 13);
            this.lblDonInfo.TabIndex = 0;
            this.lblDonInfo.Text = "Chi tiết đơn: ";
            // 
            // btnAddDetail
            // 
            this.btnAddDetail.Location = new System.Drawing.Point(400, 8);
            this.btnAddDetail.Name = "btnAddDetail";
            this.btnAddDetail.Size = new System.Drawing.Size(75, 23);
            this.btnAddDetail.TabIndex = 1;
            this.btnAddDetail.Text = "Thêm CT";
            this.btnAddDetail.Click += new System.EventHandler(this.btnAddDetail_Click);
            // 
            // btnEditDetail
            // 
            this.btnEditDetail.Location = new System.Drawing.Point(480, 8);
            this.btnEditDetail.Name = "btnEditDetail";
            this.btnEditDetail.Size = new System.Drawing.Size(75, 23);
            this.btnEditDetail.TabIndex = 2;
            this.btnEditDetail.Text = "Sửa CT";
            this.btnEditDetail.Click += new System.EventHandler(this.btnEditDetail_Click);
            // 
            // btnDeleteDetail
            // 
            this.btnDeleteDetail.Location = new System.Drawing.Point(560, 8);
            this.btnDeleteDetail.Name = "btnDeleteDetail";
            this.btnDeleteDetail.Size = new System.Drawing.Size(75, 23);
            this.btnDeleteDetail.TabIndex = 3;
            this.btnDeleteDetail.Text = "Xóa CT";
            this.btnDeleteDetail.Click += new System.EventHandler(this.btnDeleteDetail_Click);
            // 
            // DonThuocForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1100, 650);
            this.Controls.Add(this.split);
            this.Name = "DonThuocForm";
            this.Text = "Đơn thuốc";
            this.Load += new System.EventHandler(this.DonThuocForm_Load);
            this.split.Panel1.ResumeLayout(false);
            this.split.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.split)).EndInit();
            this.split.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.gridHeader)).EndInit();
            this.panelHeaderTop.ResumeLayout(false);
            this.panelHeaderTop.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridDetail)).EndInit();
            this.panelDetailTop.ResumeLayout(false);
            this.panelDetailTop.PerformLayout();
            this.ResumeLayout(false);

        }
    }
}
