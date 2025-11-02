namespace QuanLyKhamChuaBenh
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem mnDanhMuc;
        private System.Windows.Forms.ToolStripMenuItem mnBenhNhan;
        private System.Windows.Forms.ToolStripMenuItem mnBacSi;
        private System.Windows.Forms.ToolStripMenuItem mnThuoc;
        private System.Windows.Forms.ToolStripMenuItem mnKhoa;
        private System.Windows.Forms.ToolStripMenuItem mnPhong;
        private System.Windows.Forms.ToolStripMenuItem mnBenh;
        private System.Windows.Forms.ToolStripMenuItem mnNghiepVu;
        private System.Windows.Forms.ToolStripMenuItem mnHoSoKham;
        private System.Windows.Forms.ToolStripMenuItem mnDonThuoc;
        private System.Windows.Forms.ToolStripMenuItem mnLichKham;
        private System.Windows.Forms.ToolStripMenuItem mnHoaDon;
        private System.Windows.Forms.ToolStripMenuItem mnBaoCao;
        private System.Windows.Forms.ToolStripMenuItem mnThongKe;
        private System.Windows.Forms.ToolStripMenuItem mnHeThong;
        private System.Windows.Forms.ToolStripMenuItem mnThoat;
        private System.Windows.Forms.StatusStrip statusStrip1;
        private System.Windows.Forms.ToolStripStatusLabel statusLabel;

        /// <summary>Clean up resources.</summary>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.mnHeThong = new System.Windows.Forms.ToolStripMenuItem();
            this.mnThoat = new System.Windows.Forms.ToolStripMenuItem();

            this.mnDanhMuc = new System.Windows.Forms.ToolStripMenuItem();
            this.mnBenhNhan = new System.Windows.Forms.ToolStripMenuItem();
            this.mnBacSi = new System.Windows.Forms.ToolStripMenuItem();
            this.mnThuoc = new System.Windows.Forms.ToolStripMenuItem();
            this.mnKhoa = new System.Windows.Forms.ToolStripMenuItem();
            this.mnPhong = new System.Windows.Forms.ToolStripMenuItem();
            this.mnBenh = new System.Windows.Forms.ToolStripMenuItem();

            this.mnNghiepVu = new System.Windows.Forms.ToolStripMenuItem();
            this.mnHoSoKham = new System.Windows.Forms.ToolStripMenuItem();
            this.mnDonThuoc = new System.Windows.Forms.ToolStripMenuItem();
            this.mnLichKham = new System.Windows.Forms.ToolStripMenuItem();
            this.mnHoaDon = new System.Windows.Forms.ToolStripMenuItem();

            this.mnBaoCao = new System.Windows.Forms.ToolStripMenuItem();
            this.mnThongKe = new System.Windows.Forms.ToolStripMenuItem();

            this.statusStrip1 = new System.Windows.Forms.StatusStrip();
            this.statusLabel = new System.Windows.Forms.ToolStripStatusLabel();

            // menuStrip1
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
                this.mnHeThong,
                this.mnDanhMuc,
                this.mnNghiepVu,
                this.mnBaoCao
            });
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(1200, 24);

            // Hệ thống
            this.mnHeThong.Name = "mnHeThong";
            this.mnHeThong.Text = "Hệ thống";
            this.mnHeThong.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
                this.mnThoat
            });
            this.mnThoat.Name = "mnThoat";
            this.mnThoat.Text = "Thoát";
            this.mnThoat.Click += new System.EventHandler(this.mnThoat_Click);

            // Danh mục
            this.mnDanhMuc.Name = "mnDanhMuc";
            this.mnDanhMuc.Text = "Danh mục";
            this.mnDanhMuc.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
                this.mnBenhNhan, this.mnBacSi, this.mnThuoc, this.mnKhoa, this.mnPhong, this.mnBenh
            });
            this.mnBenhNhan.Name = "mnBenhNhan";
            this.mnBenhNhan.Text = "Bệnh nhân";
            this.mnBenhNhan.Click += new System.EventHandler(this.mnBenhNhan_Click);

            this.mnBacSi.Name = "mnBacSi";
            this.mnBacSi.Text = "Bác sĩ";
            this.mnBacSi.Click += new System.EventHandler(this.mnBacSi_Click);

            this.mnThuoc.Name = "mnThuoc";
            this.mnThuoc.Text = "Thuốc";
            this.mnThuoc.Click += new System.EventHandler(this.mnThuoc_Click);

            this.mnKhoa.Name = "mnKhoa";
            this.mnKhoa.Text = "Khoa";
            this.mnKhoa.Click += new System.EventHandler(this.mnKhoa_Click);

            this.mnPhong.Name = "mnPhong";
            this.mnPhong.Text = "Phòng khám";
            this.mnPhong.Click += new System.EventHandler(this.mnPhong_Click);

            this.mnBenh.Name = "mnBenh";
            this.mnBenh.Text = "Bệnh";
            this.mnBenh.Click += new System.EventHandler(this.mnBenh_Click);

            // Nghiệp vụ
            this.mnNghiepVu.Name = "mnNghiepVu";
            this.mnNghiepVu.Text = "Nghiệp vụ";
            this.mnNghiepVu.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
                this.mnHoSoKham, this.mnDonThuoc, this.mnLichKham, this.mnHoaDon
            });
            this.mnHoSoKham.Text = "Hồ sơ khám";
            this.mnHoSoKham.Click += new System.EventHandler(this.mnHoSoKham_Click);

            this.mnDonThuoc.Text = "Đơn thuốc";
            this.mnDonThuoc.Click += new System.EventHandler(this.mnDonThuoc_Click);

            this.mnLichKham.Text = "Lịch khám";
            this.mnLichKham.Click += new System.EventHandler(this.mnLichKham_Click);

            this.mnHoaDon.Text = "Hóa đơn";
            this.mnHoaDon.Click += new System.EventHandler(this.mnHoaDon_Click);

            // Báo cáo
            this.mnBaoCao.Name = "mnBaoCao";
            this.mnBaoCao.Text = "Báo cáo";
            this.mnBaoCao.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
                this.mnThongKe
            });
            this.mnThongKe.Text = "Thống kê doanh thu";
            this.mnThongKe.Click += new System.EventHandler(this.mnThongKe_Click);

            // StatusStrip
            this.statusStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
                this.statusLabel
            });
            this.statusStrip1.Location = new System.Drawing.Point(0, 678);
            this.statusStrip1.Name = "statusStrip1";
            this.statusStrip1.Size = new System.Drawing.Size(1200, 22);
            this.statusLabel.Name = "statusLabel";
            this.statusLabel.Text = "Sẵn sàng";

            // MainForm
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1200, 700);
            this.Controls.Add(this.statusStrip1);
            this.Controls.Add(this.menuStrip1);
            this.MainMenuStrip = this.menuStrip1;
            this.Name = "MainForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Quản lý Khám chữa bệnh";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.MainForm_FormClosing);
        }
        #endregion
    }
}
