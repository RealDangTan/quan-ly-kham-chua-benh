using System;
using System.Linq;
using System.Windows.Forms;

namespace QuanLyKhamChuaBenh
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
            IsMdiContainer = true;                   // MDI parent like a simple admin app
            statusLabel.Text = "Sẵn sàng";
        }

        // Reuse this to open/activate a single instance of each child form.
        private void ShowChild<T>() where T : Form, new()
        {
            var existed = this.MdiChildren.FirstOrDefault(f => f is T);
            if (existed != null)
            {
                existed.Activate();
                return;
            }

            var frm = new T { MdiParent = this, WindowState = FormWindowState.Maximized };
            frm.Show();
            statusLabel.Text = "Mở: " + frm.Text;
        }

        // ===== Menu Click handlers =====
        private void mnBenhNhan_Click(object sender, EventArgs e) => ShowChild<BenhNhanForm>();
        private void mnBacSi_Click(object sender, EventArgs e) => ShowChild<BacSiForm>();
        private void mnThuoc_Click(object sender, EventArgs e) => ShowChild<ThuocForm>();
        private void mnKhoa_Click(object sender, EventArgs e) => ShowChild<KhoaForm>();
        private void mnPhong_Click(object sender, EventArgs e) => ShowChild<PhongKhamForm>();
        private void mnBenh_Click(object sender, EventArgs e) => ShowChild<BenhForm>();

        private void mnHoSoKham_Click(object sender, EventArgs e) => ShowChild<HoSoKhamForm>();
        private void mnDonThuoc_Click(object sender, EventArgs e) => ShowChild<DonThuocForm>();
        private void mnLichKham_Click(object sender, EventArgs e) => ShowChild<LichKhamForm>();
        private void mnHoaDon_Click(object sender, EventArgs e) => ShowChild<HoaDonForm>();

        private void mnThongKe_Click(object sender, EventArgs e) => ShowChild<BaoCaoThongKeForm>();

        private void mnThoat_Click(object sender, EventArgs e) => Close();

        private void MainForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (MessageBox.Show("Thoát chương trình?", "Xác nhận",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No)
            {
                e.Cancel = true;
            }
        }
    }
}
