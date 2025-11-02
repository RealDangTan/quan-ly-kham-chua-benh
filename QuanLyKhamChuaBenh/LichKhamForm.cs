using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace QuanLyKhamChuaBenh
{
    public partial class LichKhamForm : Form
    {
        private readonly string _connStr = ConfigurationManager.ConnectionStrings["DefaultConnection"].ConnectionString;

        public LichKhamForm() { InitializeComponent(); }
        private void LichKhamForm_Load(object s, EventArgs e) => LoadData();
        private void txtSearch_TextChanged(object s, EventArgs e) => LoadData(txtSearch.Text.Trim());
        private void btnRefresh_Click(object s, EventArgs e) { txtSearch.Clear(); LoadData(); }

        private void LoadData(string kw = null)
        {
            using var cnn = new SqlConnection(_connStr);
            string sql = "SELECT MaLich, MaBN, MaBS, NgayKham, GioKham, TrangThai, GhiChu FROM LichKham";
            if (!string.IsNullOrWhiteSpace(kw)) sql += " WHERE TrangThai LIKE @kw OR GhiChu LIKE @kw";
            using var da = new SqlDataAdapter(sql, cnn);
            if (!string.IsNullOrWhiteSpace(kw)) da.SelectCommand.Parameters.AddWithValue("@kw", "%" + kw + "%");
            var dt = new DataTable(); da.Fill(dt);
            grid.AutoGenerateColumns = false; grid.DataSource = dt;
        }

        private void btnAdd_Click(object s, EventArgs e)
        {
            using var dlg = new LichKhamEditDialog();
            if (dlg.ShowDialog(this) == DialogResult.OK)
            {
                using var cnn = new SqlConnection(_connStr);
                using var cmd = new SqlCommand(@"INSERT INTO LichKham(MaBN, MaBS, NgayKham, GioKham, TrangThai, GhiChu)
                                                 VALUES(@MaBN, @MaBS, @NgayKham, @GioKham, @TrangThai, @GhiChu);", cnn);
                cmd.Parameters.AddWithValue("@MaBN", dlg.MaBN);
                cmd.Parameters.AddWithValue("@MaBS", dlg.MaBS);
                cmd.Parameters.AddWithValue("@NgayKham", dlg.NgayKham);
                cmd.Parameters.AddWithValue("@GioKham", (object)dlg.GioKham ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@TrangThai", (object)dlg.TrangThai ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@GhiChu", (object)dlg.GhiChu ?? DBNull.Value);
                cnn.Open(); cmd.ExecuteNonQuery(); LoadData();
            }
        }

        private void btnEdit_Click(object s, EventArgs e)
        {
            if (grid.CurrentRow == null) return;
            var drv = (DataRowView)grid.CurrentRow.DataBoundItem;
            int ma = Convert.ToInt32(drv["MaLich"]);
            int maBN = Convert.ToInt32(drv["MaBN"]);
            int maBS = Convert.ToInt32(drv["MaBS"]);
            DateTime ngay = Convert.ToDateTime(drv["NgayKham"]);
            string gio = Convert.ToString(drv["GioKham"]);
            string tt = Convert.ToString(drv["TrangThai"]);
            string ghichu = Convert.ToString(drv["GhiChu"]);

            using var dlg = new LichKhamEditDialog(maBN, maBS, ngay, gio, tt, ghichu);
            if (dlg.ShowDialog(this) == DialogResult.OK)
            {
                using var cnn = new SqlConnection(_connStr);
                using var cmd = new SqlCommand(@"UPDATE LichKham SET MaBN=@MaBN, MaBS=@MaBS, NgayKham=@NgayKham, GioKham=@GioKham,
                                                TrangThai=@TrangThai, GhiChu=@GhiChu WHERE MaLich=@MaLich;", cnn);
                cmd.Parameters.AddWithValue("@MaLich", ma);
                cmd.Parameters.AddWithValue("@MaBN", dlg.MaBN);
                cmd.Parameters.AddWithValue("@MaBS", dlg.MaBS);
                cmd.Parameters.AddWithValue("@NgayKham", dlg.NgayKham);
                cmd.Parameters.AddWithValue("@GioKham", (object)dlg.GioKham ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@TrangThai", (object)dlg.TrangThai ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@GhiChu", (object)dlg.GhiChu ?? DBNull.Value);
                cnn.Open(); cmd.ExecuteNonQuery(); LoadData();
            }
        }

        private void btnDelete_Click(object s, EventArgs e)
        {
            if (grid.CurrentRow == null) return;
            var drv = (DataRowView)grid.CurrentRow.DataBoundItem;
            int ma = Convert.ToInt32(drv["MaLich"]);
            if (MessageBox.Show($"Xóa lịch #{ma}?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes) return;

            using var cnn = new SqlConnection(_connStr);
            using var cmd = new SqlCommand("DELETE FROM LichKham WHERE MaLich=@MaLich", cnn);
            cmd.Parameters.AddWithValue("@MaLich", ma);
            cnn.Open(); cmd.ExecuteNonQuery(); LoadData();
        }
    }

    internal class LichKhamEditDialog : Form
    {
        public int MaBN => (int)numBN.Value;
        public int MaBS => (int)numBS.Value;
        public DateTime NgayKham => dtNgay.Value.Date;
        public string GioKham => txtGio.Text.Trim();
        public string TrangThai => txtTrangThai.Text.Trim();
        public string GhiChu => txtGhiChu.Text.Trim();

        NumericUpDown numBN = new() { Maximum = 999999 };
        NumericUpDown numBS = new() { Maximum = 999999 };
        DateTimePicker dtNgay = new() { Format = DateTimePickerFormat.Short };
        TextBox txtGio = new(); TextBox txtTrangThai = new(); TextBox txtGhiChu = new();
        Button ok = new() { Text = "Lưu", DialogResult = DialogResult.OK };
        Button cancel = new() { Text = "Hủy", DialogResult = DialogResult.Cancel };

        public LichKhamEditDialog(int maBN = 1, int maBS = 1, DateTime? ngay = null,
            string gio = "", string trangThai = "", string ghiChu = "")
        {
            Text = string.IsNullOrEmpty(trangThai) && string.IsNullOrEmpty(gio) ? "Thêm lịch khám" : "Sửa lịch khám";
            StartPosition = FormStartPosition.CenterParent; FormBorderStyle = FormBorderStyle.FixedDialog;
            AutoSize = true; AutoSizeMode = AutoSizeMode.GrowAndShrink; Padding = new Padding(10);

            var tbl = new TableLayoutPanel { ColumnCount = 2, AutoSize = true };
            tbl.Controls.Add(new Label { Text = "Mã BN" }, 0, 0); tbl.Controls.Add(numBN, 1, 0);
            tbl.Controls.Add(new Label { Text = "Mã BS" }, 0, 1); tbl.Controls.Add(numBS, 1, 1);
            tbl.Controls.Add(new Label { Text = "Ngày khám" }, 0, 2); tbl.Controls.Add(dtNgay, 1, 2);
            tbl.Controls.Add(new Label { Text = "Giờ khám" }, 0, 3); tbl.Controls.Add(txtGio, 1, 3);
            tbl.Controls.Add(new Label { Text = "Trạng thái" }, 0, 4); tbl.Controls.Add(txtTrangThai, 1, 4);
            tbl.Controls.Add(new Label { Text = "Ghi chú" }, 0, 5); tbl.Controls.Add(txtGhiChu, 1, 5);

            var p = new FlowLayoutPanel { FlowDirection = FlowDirection.RightToLeft, Dock = DockStyle.Bottom, AutoSize = true };
            p.Controls.Add(ok); p.Controls.Add(cancel);
            Controls.Add(tbl); Controls.Add(p);

            numBN.Value = maBN; numBS.Value = maBS; dtNgay.Value = ngay ?? DateTime.Today;
            txtGio.Text = gio; txtTrangThai.Text = trangThai; txtGhiChu.Text = ghiChu;
            AcceptButton = ok; CancelButton = cancel;
        }
    }
}
