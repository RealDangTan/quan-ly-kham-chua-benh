using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace QuanLyKhamChuaBenh
{
    public partial class DonThuocForm : Form
    {
        private readonly string _connStr = ConfigurationManager.ConnectionStrings["DefaultConnection"].ConnectionString;

        public DonThuocForm() { InitializeComponent(); }

        private void DonThuocForm_Load(object sender, EventArgs e)
        {
            LoadHeader();
        }

        // ====== HEADER (DonThuoc) ======
        private void LoadHeader(string kw = null)
        {
            using var cnn = new SqlConnection(_connStr);
            using var da = new SqlDataAdapter();
            string sql = "SELECT MaDon, MaHS, NgayLap, GhiChu FROM DonThuoc";
            if (!string.IsNullOrWhiteSpace(kw)) sql += " WHERE CAST(MaDon AS NVARCHAR(20)) LIKE @kw OR CAST(MaHS AS NVARCHAR(20)) LIKE @kw";
            using var cmd = new SqlCommand(sql, cnn);
            if (!string.IsNullOrWhiteSpace(kw)) cmd.Parameters.AddWithValue("@kw", "%" + kw + "%");
            da.SelectCommand = cmd;
            var dt = new DataTable(); da.Fill(dt);
            gridHeader.AutoGenerateColumns = false;
            gridHeader.DataSource = dt;
            LoadDetail(); // refresh chi tiết theo dòng đầu tiên nếu có
        }

        private int? CurrentMaDon()
        {
            if (gridHeader.CurrentRow == null) return null;
            var drv = (DataRowView)gridHeader.CurrentRow.DataBoundItem;
            return Convert.ToInt32(drv["MaDon"]);
        }

        private void gridHeader_SelectionChanged(object sender, EventArgs e) => LoadDetail();

        private void txtSearchHeader_TextChanged(object sender, EventArgs e) => LoadHeader(txtSearchHeader.Text.Trim());

        private void btnRefreshHeader_Click(object sender, EventArgs e) { txtSearchHeader.Clear(); LoadHeader(); }

        private void btnAddHeader_Click(object sender, EventArgs e)
        {
            using var dlg = new DonThuocHeaderDialog();
            if (dlg.ShowDialog(this) == DialogResult.OK)
            {
                using var cnn = new SqlConnection(_connStr);
                using var cmd = new SqlCommand("INSERT INTO DonThuoc(MaHS, NgayLap, GhiChu) VALUES(@MaHS, @NgayLap, @GhiChu);", cnn);
                cmd.Parameters.AddWithValue("@MaHS", dlg.MaHS);
                cmd.Parameters.AddWithValue("@NgayLap", dlg.NgayLap);
                cmd.Parameters.AddWithValue("@GhiChu", (object)dlg.GhiChu ?? DBNull.Value);
                cnn.Open(); cmd.ExecuteNonQuery();
                LoadHeader();
            }
        }

        private void btnEditHeader_Click(object sender, EventArgs e)
        {
            if (gridHeader.CurrentRow == null) return;
            var drv = (DataRowView)gridHeader.CurrentRow.DataBoundItem;
            int maDon = Convert.ToInt32(drv["MaDon"]);
            int maHS = Convert.ToInt32(drv["MaHS"]);
            DateTime ngay = Convert.ToDateTime(drv["NgayLap"]);
            string ghichu = Convert.ToString(drv["GhiChu"]);

            using var dlg = new DonThuocHeaderDialog(maHS, ngay, ghichu);
            if (dlg.ShowDialog(this) == DialogResult.OK)
            {
                using var cnn = new SqlConnection(_connStr);
                using var cmd = new SqlCommand("UPDATE DonThuoc SET MaHS=@MaHS, NgayLap=@NgayLap, GhiChu=@GhiChu WHERE MaDon=@MaDon;", cnn);
                cmd.Parameters.AddWithValue("@MaHS", dlg.MaHS);
                cmd.Parameters.AddWithValue("@NgayLap", dlg.NgayLap);
                cmd.Parameters.AddWithValue("@GhiChu", (object)dlg.GhiChu ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@MaDon", maDon);
                cnn.Open(); cmd.ExecuteNonQuery();
                LoadHeader();
            }
        }

        private void btnDeleteHeader_Click(object sender, EventArgs e)
        {
            if (gridHeader.CurrentRow == null) return;
            var drv = (DataRowView)gridHeader.CurrentRow.DataBoundItem;
            int maDon = Convert.ToInt32(drv["MaDon"]);

            if (MessageBox.Show($"Xóa đơn thuốc #{maDon}?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes) return;

            using var cnn = new SqlConnection(_connStr);
            cnn.Open();
            // xóa detail trước (nếu có ràng buộc FK)
            using (var cmdDelDtl = new SqlCommand("DELETE FROM ChiTietDonThuoc WHERE MaDon=@MaDon", cnn))
            { cmdDelDtl.Parameters.AddWithValue("@MaDon", maDon); cmdDelDtl.ExecuteNonQuery(); }
            // xóa header
            using (var cmdDelHdr = new SqlCommand("DELETE FROM DonThuoc WHERE MaDon=@MaDon", cnn))
            { cmdDelHdr.Parameters.AddWithValue("@MaDon", maDon); cmdDelHdr.ExecuteNonQuery(); }

            LoadHeader();
        }

        // ====== DETAIL (ChiTietDonThuoc) ======
        private void LoadDetail()
        {
            var maDon = CurrentMaDon();
            if (maDon == null)
            {
                gridDetail.DataSource = null; lblDonInfo.Text = "Chi tiết đơn thuốc: (chưa chọn đơn)";
                return;
            }

            using var cnn = new SqlConnection(_connStr);
            using var da = new SqlDataAdapter("SELECT MaDon, MaThuoc, SoLuong, DonGia FROM ChiTietDonThuoc WHERE MaDon=@MaDon", cnn);
            da.SelectCommand.Parameters.AddWithValue("@MaDon", maDon.Value);
            var dt = new DataTable(); da.Fill(dt);
            gridDetail.AutoGenerateColumns = false; gridDetail.DataSource = dt;

            // tổng tiền (nếu chưa có trigger tính)
            decimal total = 0;
            foreach (DataRow r in dt.Rows)
            {
                var sl = r["SoLuong"] == DBNull.Value ? 0 : Convert.ToInt32(r["SoLuong"]);
                var dg = r["DonGia"] == DBNull.Value ? 0 : Convert.ToDecimal(r["DonGia"]);
                total += sl * dg;
            }
            lblDonInfo.Text = $"Chi tiết đơn #{maDon} • Tổng tạm tính: {total:N0}";
        }

        private void btnAddDetail_Click(object sender, EventArgs e)
        {
            var maDon = CurrentMaDon(); if (maDon == null) return;
            using var dlg = new DonThuocDetailDialog();
            if (dlg.ShowDialog(this) == DialogResult.OK)
            {
                using var cnn = new SqlConnection(_connStr);
                using var cmd = new SqlCommand(@"INSERT INTO ChiTietDonThuoc(MaDon, MaThuoc, SoLuong, DonGia)
                                                VALUES(@MaDon, @MaThuoc, @SoLuong, @DonGia);", cnn);
                cmd.Parameters.AddWithValue("@MaDon", maDon.Value);
                cmd.Parameters.AddWithValue("@MaThuoc", dlg.MaThuoc);
                cmd.Parameters.AddWithValue("@SoLuong", dlg.SoLuong);
                cmd.Parameters.AddWithValue("@DonGia", dlg.DonGia);
                cnn.Open(); cmd.ExecuteNonQuery();
                LoadDetail();
            }
        }

        private void btnEditDetail_Click(object sender, EventArgs e)
        {
            if (gridDetail.CurrentRow == null) return;
            var hdrId = CurrentMaDon(); if (hdrId == null) return;

            var drv = (DataRowView)gridDetail.CurrentRow.DataBoundItem;
            int maThuoc = Convert.ToInt32(drv["MaThuoc"]);
            int soLuong = Convert.ToInt32(drv["SoLuong"]);
            decimal donGia = Convert.ToDecimal(drv["DonGia"]);

            using var dlg = new DonThuocDetailDialog(maThuoc, soLuong, donGia);
            if (dlg.ShowDialog(this) == DialogResult.OK)
            {
                using var cnn = new SqlConnection(_connStr);
                using var cmd = new SqlCommand(@"UPDATE ChiTietDonThuoc 
                                                 SET SoLuong=@SoLuong, DonGia=@DonGia
                                                 WHERE MaDon=@MaDon AND MaThuoc=@MaThuoc;", cnn);
                cmd.Parameters.AddWithValue("@MaDon", hdrId.Value);
                cmd.Parameters.AddWithValue("@MaThuoc", maThuoc);
                cmd.Parameters.AddWithValue("@SoLuong", dlg.SoLuong);
                cmd.Parameters.AddWithValue("@DonGia", dlg.DonGia);
                cnn.Open(); cmd.ExecuteNonQuery();
                LoadDetail();
            }
        }

        private void btnDeleteDetail_Click(object sender, EventArgs e)
        {
            if (gridDetail.CurrentRow == null) return;
            var hdrId = CurrentMaDon(); if (hdrId == null) return;

            var drv = (DataRowView)gridDetail.CurrentRow.DataBoundItem;
            int maThuoc = Convert.ToInt32(drv["MaThuoc"]);
            if (MessageBox.Show($"Xóa thuốc {maThuoc} khỏi đơn #{hdrId}?", "Xác nhận",
                MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes) return;

            using var cnn = new SqlConnection(_connStr);
            using var cmd = new SqlCommand(@"DELETE FROM ChiTietDonThuoc WHERE MaDon=@MaDon AND MaThuoc=@MaThuoc;", cnn);
            cmd.Parameters.AddWithValue("@MaDon", hdrId.Value);
            cmd.Parameters.AddWithValue("@MaThuoc", maThuoc);
            cnn.Open(); cmd.ExecuteNonQuery();
            LoadDetail();
        }
    }

    // ===== Dialogs =====
    internal class DonThuocHeaderDialog : Form
    {
        public int MaHS => (int)numHS.Value;
        public DateTime NgayLap => dtNgay.Value.Date;
        public string GhiChu => txtGhiChu.Text.Trim();

        NumericUpDown numHS = new() { Maximum = 999999 };
        DateTimePicker dtNgay = new() { Format = DateTimePickerFormat.Short };
        TextBox txtGhiChu = new();
        Button ok = new() { Text = "Lưu", DialogResult = DialogResult.OK };
        Button cancel = new() { Text = "Hủy", DialogResult = DialogResult.Cancel };

        public DonThuocHeaderDialog(int maHS = 1, DateTime? ngay = null, string ghichu = "")
        {
            Text = string.IsNullOrEmpty(ghichu) ? "Thêm đơn thuốc" : "Sửa đơn thuốc";
            StartPosition = FormStartPosition.CenterParent; FormBorderStyle = FormBorderStyle.FixedDialog;
            AutoSize = true; AutoSizeMode = AutoSizeMode.GrowAndShrink; Padding = new Padding(10);

            var tbl = new TableLayoutPanel { ColumnCount = 2, AutoSize = true };
            tbl.Controls.Add(new Label { Text = "Mã hồ sơ (MaHS)" }, 0, 0); tbl.Controls.Add(numHS, 1, 0);
            tbl.Controls.Add(new Label { Text = "Ngày lập" }, 0, 1); tbl.Controls.Add(dtNgay, 1, 1);
            tbl.Controls.Add(new Label { Text = "Ghi chú" }, 0, 2); tbl.Controls.Add(txtGhiChu, 1, 2);

            var btns = new FlowLayoutPanel { FlowDirection = FlowDirection.RightToLeft, Dock = DockStyle.Bottom, AutoSize = true };
            btns.Controls.Add(ok); btns.Controls.Add(cancel);
            Controls.Add(tbl); Controls.Add(btns);

            numHS.Value = maHS;
            dtNgay.Value = ngay ?? DateTime.Today;
            txtGhiChu.Text = ghichu;
            AcceptButton = ok; CancelButton = cancel;
        }
    }

    internal class DonThuocDetailDialog : Form
    {
        public int MaThuoc => (int)numThuoc.Value;
        public int SoLuong => (int)numSL.Value;
        public decimal DonGia => numDG.Value;

        NumericUpDown numThuoc = new() { Maximum = 999999 };
        NumericUpDown numSL = new() { Maximum = 100000, Minimum = 1 };
        NumericUpDown numDG = new() { Maximum = 1000000000, DecimalPlaces = 0, Minimum = 0 };
        Button ok = new() { Text = "Lưu", DialogResult = DialogResult.OK };
        Button cancel = new() { Text = "Hủy", DialogResult = DialogResult.Cancel };

        public DonThuocDetailDialog(int maThuoc = 1, int soLuong = 1, decimal donGia = 0)
        {
            Text = soLuong <= 1 && donGia == 0 ? "Thêm chi tiết" : "Sửa chi tiết";
            StartPosition = FormStartPosition.CenterParent; FormBorderStyle = FormBorderStyle.FixedDialog;
            AutoSize = true; AutoSizeMode = AutoSizeMode.GrowAndShrink; Padding = new Padding(10);

            var tbl = new TableLayoutPanel { ColumnCount = 2, AutoSize = true };
            tbl.Controls.Add(new Label { Text = "Mã thuốc" }, 0, 0); tbl.Controls.Add(numThuoc, 1, 0);
            tbl.Controls.Add(new Label { Text = "Số lượng" }, 0, 1); tbl.Controls.Add(numSL, 1, 1);
            tbl.Controls.Add(new Label { Text = "Đơn giá" }, 0, 2); tbl.Controls.Add(numDG, 1, 2);

            var btns = new FlowLayoutPanel { FlowDirection = FlowDirection.RightToLeft, Dock = DockStyle.Bottom, AutoSize = true };
            btns.Controls.Add(ok); btns.Controls.Add(cancel);
            Controls.Add(tbl); Controls.Add(btns);

            numThuoc.Value = maThuoc <= 0 ? 1 : maThuoc;
            numSL.Value = soLuong <= 0 ? 1 : soLuong;
            numDG.Value = donGia < 0 ? 0 : donGia;
            AcceptButton = ok; CancelButton = cancel;
        }
    }
}
