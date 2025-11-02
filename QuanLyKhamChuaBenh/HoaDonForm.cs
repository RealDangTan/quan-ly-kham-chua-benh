using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace QuanLyKhamChuaBenh
{
    public partial class HoaDonForm : Form
    {
        private readonly string _connStr = ConfigurationManager.ConnectionStrings["DefaultConnection"].ConnectionString;

        public HoaDonForm() { InitializeComponent(); }
        private void HoaDonForm_Load(object s, EventArgs e) => LoadData();
        private void txtSearch_TextChanged(object s, EventArgs e) => LoadData(txtSearch.Text.Trim());
        private void btnRefresh_Click(object s, EventArgs e) { txtSearch.Clear(); LoadData(); }

        private void LoadData(string kw = null)
        {
            using var cnn = new SqlConnection(_connStr);
            string sql = "SELECT MaHoaDon, MaHS, MaBN, NgayLap, TongTien, MaBHYT, TyLeBHYT, TienBNPhaiTra FROM HoaDon";
            if (!string.IsNullOrWhiteSpace(kw)) sql += " WHERE CAST(MaHoaDon AS NVARCHAR(20)) LIKE @kw OR CAST(MaBN AS NVARCHAR(20)) LIKE @kw";
            using var da = new SqlDataAdapter(sql, cnn);
            if (!string.IsNullOrWhiteSpace(kw)) da.SelectCommand.Parameters.AddWithValue("@kw", "%" + kw + "%");
            var dt = new DataTable(); da.Fill(dt);
            grid.AutoGenerateColumns = false; grid.DataSource = dt;
        }

        private void btnAdd_Click(object s, EventArgs e)
        {
            using var dlg = new HoaDonEditDialog();
            if (dlg.ShowDialog(this) == DialogResult.OK)
            {
                // Tính tiền BN phải trả nếu chưa nhập
                decimal tienBN = dlg.TienBNPhaiTra ?? CalcBNPay(dlg.TongTien, dlg.TyLeBHYT);

                using var cnn = new SqlConnection(_connStr);
                using var cmd = new SqlCommand(@"INSERT INTO HoaDon(MaHS, MaBN, NgayLap, TongTien, MaBHYT, TyLeBHYT, TienBNPhaiTra)
                                                 VALUES(@MaHS, @MaBN, @NgayLap, @TongTien, @MaBHYT, @TyLeBHYT, @TienBNPhaiTra);", cnn);
                cmd.Parameters.AddWithValue("@MaHS", dlg.MaHS);
                cmd.Parameters.AddWithValue("@MaBN", dlg.MaBN);
                cmd.Parameters.AddWithValue("@NgayLap", dlg.NgayLap);
                cmd.Parameters.AddWithValue("@TongTien", dlg.TongTien);
                cmd.Parameters.AddWithValue("@MaBHYT", (object)dlg.MaBHYT ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@TyLeBHYT", (object)dlg.TyLeBHYT ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@TienBNPhaiTra", tienBN);
                cnn.Open(); cmd.ExecuteNonQuery(); LoadData();
            }
        }

        private void btnEdit_Click(object s, EventArgs e)
        {
            if (grid.CurrentRow == null) return;
            var drv = (DataRowView)grid.CurrentRow.DataBoundItem;
            int maHD = Convert.ToInt32(drv["MaHoaDon"]);
            int maHS = Convert.ToInt32(drv["MaHS"]);
            int maBN = Convert.ToInt32(drv["MaBN"]);
            DateTime ngay = Convert.ToDateTime(drv["NgayLap"]);
            decimal tong = drv["TongTien"] == DBNull.Value ? 0 : Convert.ToDecimal(drv["TongTien"]);
            string bhyt = Convert.ToString(drv["MaBHYT"]);
            decimal? tyle = drv["TyLeBHYT"] == DBNull.Value ? (decimal?)null : Convert.ToDecimal(drv["TyLeBHYT"]);
            decimal? bntra = drv["TienBNPhaiTra"] == DBNull.Value ? (decimal?)null : Convert.ToDecimal(drv["TienBNPhaiTra"]);

            using var dlg = new HoaDonEditDialog(maHS, maBN, ngay, tong, bhyt, tyle, bntra);
            if (dlg.ShowDialog(this) == DialogResult.OK)
            {
                decimal tienBN = dlg.TienBNPhaiTra ?? CalcBNPay(dlg.TongTien, dlg.TyLeBHYT);

                using var cnn = new SqlConnection(_connStr);
                using var cmd = new SqlCommand(@"UPDATE HoaDon SET MaHS=@MaHS, MaBN=@MaBN, NgayLap=@NgayLap, TongTien=@TongTien,
                                                 MaBHYT=@MaBHYT, TyLeBHYT=@TyLeBHYT, TienBNPhaiTra=@TienBNPhaiTra
                                                 WHERE MaHoaDon=@MaHoaDon;", cnn);
                cmd.Parameters.AddWithValue("@MaHoaDon", maHD);
                cmd.Parameters.AddWithValue("@MaHS", dlg.MaHS);
                cmd.Parameters.AddWithValue("@MaBN", dlg.MaBN);
                cmd.Parameters.AddWithValue("@NgayLap", dlg.NgayLap);
                cmd.Parameters.AddWithValue("@TongTien", dlg.TongTien);
                cmd.Parameters.AddWithValue("@MaBHYT", (object)dlg.MaBHYT ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@TyLeBHYT", (object)dlg.TyLeBHYT ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@TienBNPhaiTra", tienBN);
                cnn.Open(); cmd.ExecuteNonQuery(); LoadData();
            }
        }

        private void btnDelete_Click(object s, EventArgs e)
        {
            if (grid.CurrentRow == null) return;
            var drv = (DataRowView)grid.CurrentRow.DataBoundItem;
            int maHD = Convert.ToInt32(drv["MaHoaDon"]);
            if (MessageBox.Show($"Xóa hóa đơn #{maHD}?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes) return;

            using var cnn = new SqlConnection(_connStr);
            using var cmd = new SqlCommand("DELETE FROM HoaDon WHERE MaHoaDon=@Ma", cnn);
            cmd.Parameters.AddWithValue("@Ma", maHD);
            cnn.Open(); cmd.ExecuteNonQuery(); LoadData();
        }

        private decimal CalcBNPay(decimal tong, decimal? tyle)
        {
            if (tyle == null) return tong;
            return Math.Round(tong * (1 - (tyle.Value / 100m)), 0);
        }
    }

    internal class HoaDonEditDialog : Form
    {
        public int MaHS => (int)numHS.Value;
        public int MaBN => (int)numBN.Value;
        public DateTime NgayLap => dtNgay.Value.Date;
        public decimal TongTien => numTong.Value;
        public string MaBHYT => txtBHYT.Text.Trim();
        public decimal? TyLeBHYT => chkNullTyLe.Checked ? (decimal?)null : numTyLe.Value;
        public decimal? TienBNPhaiTra => chkNullBN.Checked ? (decimal?)null : numBNTra.Value;

        NumericUpDown numHS = new() { Maximum = 999999 };
        NumericUpDown numBN = new() { Maximum = 999999 };
        DateTimePicker dtNgay = new() { Format = DateTimePickerFormat.Short };
        NumericUpDown numTong = new() { Maximum = 1000000000, DecimalPlaces = 0, Minimum = 0 };
        TextBox txtBHYT = new();
        NumericUpDown numTyLe = new() { Maximum = 100, DecimalPlaces = 2, Minimum = 0 };
        CheckBox chkNullTyLe = new() { Text = "Không áp BHYT" };
        NumericUpDown numBNTra = new() { Maximum = 1000000000, DecimalPlaces = 0, Minimum = 0 };
        CheckBox chkNullBN = new() { Text = "Tự tính theo BHYT" };
        Button ok = new() { Text = "Lưu", DialogResult = DialogResult.OK };
        Button cancel = new() { Text = "Hủy", DialogResult = DialogResult.Cancel };

        public HoaDonEditDialog(int maHS = 1, int maBN = 1, DateTime? ngay = null, decimal tong = 0,
                                string bhyt = "", decimal? tyle = null, decimal? bntra = null)
        {
            Text = tong == 0 ? "Thêm hóa đơn" : "Sửa hóa đơn";
            StartPosition = FormStartPosition.CenterParent; FormBorderStyle = FormBorderStyle.FixedDialog;
            AutoSize = true; AutoSizeMode = AutoSizeMode.GrowAndShrink; Padding = new Padding(10);

            var tbl = new TableLayoutPanel { ColumnCount = 2, AutoSize = true };
            tbl.Controls.Add(new Label { Text = "Mã HS" }, 0, 0); tbl.Controls.Add(numHS, 1, 0);
            tbl.Controls.Add(new Label { Text = "Mã BN" }, 0, 1); tbl.Controls.Add(numBN, 1, 1);
            tbl.Controls.Add(new Label { Text = "Ngày lập" }, 0, 2); tbl.Controls.Add(dtNgay, 1, 2);
            tbl.Controls.Add(new Label { Text = "Tổng tiền" }, 0, 3); tbl.Controls.Add(numTong, 1, 3);
            tbl.Controls.Add(new Label { Text = "Mã BHYT" }, 0, 4); tbl.Controls.Add(txtBHYT, 1, 4);

            var ly = new FlowLayoutPanel { AutoSize = true };
            ly.Controls.Add(numTyLe); ly.Controls.Add(chkNullTyLe);
            tbl.Controls.Add(new Label { Text = "Tỷ lệ BHYT (%)" }, 0, 5); tbl.Controls.Add(ly, 1, 5);

            var bn = new FlowLayoutPanel { AutoSize = true };
            bn.Controls.Add(numBNTra); bn.Controls.Add(chkNullBN);
            tbl.Controls.Add(new Label { Text = "BN phải trả" }, 0, 6); tbl.Controls.Add(bn, 1, 6);

            var p = new FlowLayoutPanel { FlowDirection = FlowDirection.RightToLeft, Dock = DockStyle.Bottom, AutoSize = true };
            p.Controls.Add(ok); p.Controls.Add(cancel);
            Controls.Add(tbl); Controls.Add(p);

            numHS.Value = maHS; numBN.Value = maBN; dtNgay.Value = ngay ?? DateTime.Today;
            numTong.Value = tong; txtBHYT.Text = bhyt;
            if (tyle == null) chkNullTyLe.Checked = true; else numTyLe.Value = tyle.Value;
            if (bntra == null) chkNullBN.Checked = true; else numBNTra.Value = bntra.Value;

            AcceptButton = ok; CancelButton = cancel;
        }
    }
}
