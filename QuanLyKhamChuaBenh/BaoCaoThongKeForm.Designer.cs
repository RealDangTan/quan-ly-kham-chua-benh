using System.Windows.Forms.DataVisualization.Charting;

namespace QuanLyKhamChuaBenh
{
    partial class BaoCaoThongKeForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Panel panelTop;
        private System.Windows.Forms.Label lblFrom, lblTo;
        private System.Windows.Forms.DateTimePicker dtFrom, dtTo;
        private System.Windows.Forms.Button btnRefresh;
        private System.Windows.Forms.TabControl tabs;
        private System.Windows.Forms.TabPage tabDoanhThu, tabLuotKham, tabBenhPhoBien;

        private System.Windows.Forms.SplitContainer splitDoanhThu, splitLuotKham, splitBenhPhoBien;
        private System.Windows.Forms.DataGridView gridDoanhThu, gridLuotKham, gridBenhPhoBien;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartDoanhThu, chartLuotKham, chartBenhPhoBien;

        protected override void Dispose(bool disposing) { if (disposing && (components != null)) components.Dispose(); base.Dispose(disposing); }

        private void InitializeComponent()
        {
            this.panelTop = new System.Windows.Forms.Panel();
            this.lblFrom = new System.Windows.Forms.Label();
            this.dtFrom = new System.Windows.Forms.DateTimePicker();
            this.lblTo = new System.Windows.Forms.Label();
            this.dtTo = new System.Windows.Forms.DateTimePicker();
            this.btnRefresh = new System.Windows.Forms.Button();
            this.tabs = new System.Windows.Forms.TabControl();

            this.tabDoanhThu = new System.Windows.Forms.TabPage();
            this.splitDoanhThu = new System.Windows.Forms.SplitContainer();
            this.gridDoanhThu = new System.Windows.Forms.DataGridView();
            this.chartDoanhThu = new System.Windows.Forms.DataVisualization.Charting.Chart();

            this.tabLuotKham = new System.Windows.Forms.TabPage();
            this.splitLuotKham = new System.Windows.Forms.SplitContainer();
            this.gridLuotKham = new System.Windows.Forms.DataGridView();
            this.chartLuotKham = new System.Windows.Forms.DataVisualization.Charting.Chart();

            this.tabBenhPhoBien = new System.Windows.Forms.TabPage();
            this.splitBenhPhoBien = new System.Windows.Forms.SplitContainer();
            this.gridBenhPhoBien = new System.Windows.Forms.DataGridView();
            this.chartBenhPhoBien = new System.Windows.Forms.DataVisualization.Charting.Chart();

            this.panelTop.SuspendLayout();
            this.tabs.SuspendLayout();

            // panelTop
            this.panelTop.Dock = System.Windows.Forms.DockStyle.Top; this.panelTop.Height = 44;
            this.panelTop.Controls.Add(this.lblFrom); this.panelTop.Controls.Add(this.dtFrom);
            this.panelTop.Controls.Add(this.lblTo); this.panelTop.Controls.Add(this.dtTo);
            this.panelTop.Controls.Add(this.btnRefresh);

            this.lblFrom.AutoSize = true; this.lblFrom.Text = "Từ ngày:"; this.lblFrom.Location = new System.Drawing.Point(10, 13);
            this.dtFrom.Location = new System.Drawing.Point(65, 10); this.dtFrom.Width = 160;
            this.lblTo.AutoSize = true; this.lblTo.Text = "Đến ngày:"; this.lblTo.Location = new System.Drawing.Point(240, 13);
            this.dtTo.Location = new System.Drawing.Point(310, 10); this.dtTo.Width = 160;
            this.btnRefresh.Text = "Xem báo cáo"; this.btnRefresh.Location = new System.Drawing.Point(490, 8);
            this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);

            // tabs
            this.tabs.Dock = System.Windows.Forms.DockStyle.Fill; 
            this.tabs.Controls.Add(this.tabDoanhThu);
            this.tabs.Controls.Add(this.tabLuotKham);
            this.tabs.Controls.Add(this.tabBenhPhoBien);

            // tab DoanhThu
            this.tabDoanhThu.Text = "Doanh thu";
            this.tabDoanhThu.Padding = new System.Windows.Forms.Padding(3);
            this.tabDoanhThu.Controls.Add(this.splitDoanhThu);

            this.splitDoanhThu.Dock = System.Windows.Forms.DockStyle.Fill; this.splitDoanhThu.Orientation = System.Windows.Forms.Orientation.Horizontal;
            this.splitDoanhThu.SplitterDistance = 250;
            this.splitDoanhThu.Panel1.Controls.Add(this.gridDoanhThu);
            this.splitDoanhThu.Panel2.Controls.Add(this.chartDoanhThu);

            this.gridDoanhThu.Dock = System.Windows.Forms.DockStyle.Fill; this.gridDoanhThu.ReadOnly = true; this.gridDoanhThu.AllowUserToAddRows = false; this.gridDoanhThu.AllowUserToDeleteRows = false;

            this.chartDoanhThu.Dock = System.Windows.Forms.DockStyle.Fill;

            // tab LuotKham
            this.tabLuotKham.Text = "Lượt khám";
            this.tabLuotKham.Padding = new System.Windows.Forms.Padding(3);
            this.tabLuotKham.Controls.Add(this.splitLuotKham);

            this.splitLuotKham.Dock = System.Windows.Forms.DockStyle.Fill; this.splitLuotKham.Orientation = System.Windows.Forms.Orientation.Horizontal;
            this.splitLuotKham.SplitterDistance = 250;
            this.splitLuotKham.Panel1.Controls.Add(this.gridLuotKham);
            this.splitLuotKham.Panel2.Controls.Add(this.chartLuotKham);

            this.gridLuotKham.Dock = System.Windows.Forms.DockStyle.Fill; this.gridLuotKham.ReadOnly = true; this.gridLuotKham.AllowUserToAddRows = false; this.gridLuotKham.AllowUserToDeleteRows = false;

            this.chartLuotKham.Dock = System.Windows.Forms.DockStyle.Fill;

            // tab BenhPhoBien
            this.tabBenhPhoBien.Text = "Bệnh phổ biến";
            this.tabBenhPhoBien.Padding = new System.Windows.Forms.Padding(3);
            this.tabBenhPhoBien.Controls.Add(this.splitBenhPhoBien);

            this.splitBenhPhoBien.Dock = System.Windows.Forms.DockStyle.Fill; this.splitBenhPhoBien.Orientation = System.Windows.Forms.Orientation.Horizontal;
            this.splitBenhPhoBien.SplitterDistance = 250;
            this.splitBenhPhoBien.Panel1.Controls.Add(this.gridBenhPhoBien);
            this.splitBenhPhoBien.Panel2.Controls.Add(this.chartBenhPhoBien);

            this.gridBenhPhoBien.Dock = System.Windows.Forms.DockStyle.Fill; this.gridBenhPhoBien.ReadOnly = true; this.gridBenhPhoBien.AllowUserToAddRows = false; this.gridBenhPhoBien.AllowUserToDeleteRows = false;

            this.chartBenhPhoBien.Dock = System.Windows.Forms.DockStyle.Fill;

            // Form
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Text = "Báo cáo & Thống kê";
            this.ClientSize = new System.Drawing.Size(1100, 650);
            this.Controls.Add(this.tabs);
            this.Controls.Add(this.panelTop);
            this.Load += new System.EventHandler(this.BaoCaoThongKeForm_Load);
        }
    }
}
