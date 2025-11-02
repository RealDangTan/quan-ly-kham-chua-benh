using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace QuanLyKhamChuaBenh
{
    public partial class HoSoKhamForm : Form
    {
        private readonly string _connStr =
            ConfigurationManager.ConnectionStrings["DefaultConnection"].ConnectionString;

        public HoSoKhamForm()
        {
            InitializeComponent();
        }

        private void HoSoKhamForm_Load(object sender, EventArgs e)
        {
            LoadData();
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            LoadData(txtSearch.Text.Trim());
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            txtSearch.Clear();
            LoadData();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            using var dlg = new HoSoKhamEditDialog();
            if (dlg.ShowDialog(this) == DialogResult.OK)
            {
                try
                {
                    using var cnn = new SqlConnection(_connStr);
                    using var cmd = new SqlCommand("ThemHoSoKham", cnn)
                    { CommandType = CommandType.StoredProcedure };
                    cmd.Parameters.AddWithValue("@MaBN", dlg.MaBN);
                    cmd.Parameters.AddWithValue("@MaBS", dlg.MaBS);
                    cmd.Parameters.AddWithValue("@MaPhong", dlg.MaPhong);
                    cmd.Parameters.AddWithValue("@NgayKham", dlg.NgayKham);
                    cmd.Parameters.AddWithValue("@TrieuChung", dlg.TrieuChung);
                    cmd.Parameters.AddWithValue("@ChanDoan", dlg.ChanDoan);
                    cmd.Parameters.AddWithValue("@GhiChu", (object)dlg.GhiChu ?? DBNull.Value);
                    cnn.Open();
                    cmd.ExecuteNonQuery();
                    LoadData();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Thêm hồ sơ khám thất bại.\n" + ex.Message);
                }
            }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (grid.CurrentRow == null) return;
            int maHS = Convert.ToInt32(grid.CurrentRow.Cells["colMaHS"].Value);
            int maBN = Convert.ToInt32(grid.CurrentRow.Cells["colMaBN"].Value);
            int maBS = Convert.ToInt32(grid.CurrentRow.Cells["colMaBS"].Value);
            int maPhong = Convert.ToInt32(grid.CurrentRow.Cells["colMaPhong"].Value);
            DateTime ngay = Convert.ToDateTime(grid.CurrentRow.Cells["colNgayKham"].Value);
            string trieu = Convert.ToString(grid.CurrentRow.Cells["colTrieuChung"].Value);
            string cd = Convert.ToString(grid.CurrentRow.Cells["colChanDoan"].Value);
            string ghichu = Convert.ToString(grid.CurrentRow.Cells["colGhiChu"].Value);

            using var dlg = new HoSoKhamEditDialog(maBN, maBS, maPhong, ngay, trieu, cd, ghichu);
            if (dlg.ShowDialog(this) == DialogResult.OK)
            {
                try
                {
                    using var cnn = new SqlConnection(_connStr);
                    using var cmd = new SqlCommand("SuaHoSoKham", cnn)
                    { CommandType = CommandType.StoredProcedure };
                    cmd.Parameters.AddWithValue("@MaHS", maHS);
                    cmd.Parameters.AddWithValue("@MaBN", dlg.MaBN);
                    cmd.Parameters.AddWithValue("@MaBS", dlg.MaBS);
                    cmd.Parameters.AddWithValue("@MaPhong", dlg.MaPhong);
                    cmd.Parameters.AddWithValue("@NgayKham", dlg.NgayKham);
                    cmd.Parameters.AddWithValue("@TrieuChung", dlg.TrieuChung);
                    cmd.Parameters.AddWithValue("@ChanDoan", dlg.ChanDoan);
                    cmd.Parameters.AddWithValue("@GhiChu", (object)dlg.GhiChu ?? DBNull.Value);
                    cnn.Open();
                    cmd.ExecuteNonQuery();
                    LoadData();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Sửa hồ sơ khám thất bại.\n" + ex.Message);
                }
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (grid.CurrentRow == null) return;
            int maHS = Convert.ToInt32(grid.CurrentRow.Cells["colMaHS"].Value);
            if (MessageBox.Show("Xóa hồ sơ khám này?", "Xác nhận",
                MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                try
                {
                    using var cnn = new SqlConnection(_connStr);
                    using var cmd = new SqlCommand("XoaHoSoKham", cnn)
                    { CommandType = CommandType.StoredProcedure };
                    cmd.Parameters.AddWithValue("@MaHS", maHS);
                    cnn.Open();
                    cmd.ExecuteNonQuery();
                    LoadData();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Xóa hồ sơ thất bại.\n" + ex.Message);
                }
            }
        }

        private void LoadData(string keyword = null)
        {
            try
            {
                using var cnn = new SqlConnection(_connStr);
                using var da = new SqlDataAdapter();
                string sql = "SELECT MaHS, MaBN, MaBS, MaPhong, NgayKham, TrieuChung, ChanDoan, GhiChu FROM HoSoKham";
                if (!string.IsNullOrWhiteSpace(keyword))
                    sql += " WHERE ChanDoan LIKE @kw OR TrieuChung LIKE @kw";
                using var cmd = new SqlCommand(sql, cnn);
                if (!string.IsNullOrWhiteSpace(keyword))
                    cmd.Parameters.AddWithValue("@kw", "%" + keyword + "%");
                da.SelectCommand = cmd;
                var dt = new DataTable(); da.Fill(dt);
                grid.AutoGenerateColumns = false; grid.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không tải được dữ liệu.\n" + ex.Message);
            }
        }
    }

    internal class HoSoKhamEditDialog : Form
    {
        public int MaBN => (int)numBN.Value;
        public int MaBS => (int)numBS.Value;
        public int MaPhong => (int)numPhong.Value;
        public DateTime NgayKham => dtNgay.Value.Date;
        public string TrieuChung => txtTrieu.Text.Trim();
        public string ChanDoan => txtChan.Text.Trim();
        public string GhiChu => txtGhiChu.Text.Trim();

        NumericUpDown numBN = new() { Maximum = 999999 };
        NumericUpDown numBS = new() { Maximum = 999999 };
        NumericUpDown numPhong = new() { Maximum = 999999 };
        DateTimePicker dtNgay = new() { Format = DateTimePickerFormat.Short };
        TextBox txtTrieu = new(); TextBox txtChan = new(); TextBox txtGhiChu = new();
        Button ok = new() { Text = "Lưu", DialogResult = DialogResult.OK };
        Button cancel = new() { Text = "Hủy", DialogResult = DialogResult.Cancel };

        public HoSoKhamEditDialog(int bn = 1, int bs = 1, int phong = 1,
            DateTime? ngay = null, string trieu = "", string chan = "", string ghi = "")
        {
            Text = string.IsNullOrEmpty(trieu) ? "Thêm hồ sơ" : "Sửa hồ sơ";
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            AutoSize = true; AutoSizeMode = AutoSizeMode.GrowAndShrink; Padding = new Padding(10);

            var tbl = new TableLayoutPanel { ColumnCount = 2, AutoSize = true };
            tbl.Controls.Add(new Label { Text = "Mã BN" }, 0, 0); tbl.Controls.Add(numBN, 1, 0);
            tbl.Controls.Add(new Label { Text = "Mã BS" }, 0, 1); tbl.Controls.Add(numBS, 1, 1);
            tbl.Controls.Add(new Label { Text = "Mã phòng" }, 0, 2); tbl.Controls.Add(numPhong, 1, 2);
            tbl.Controls.Add(new Label { Text = "Ngày khám" }, 0, 3); tbl.Controls.Add(dtNgay, 1, 3);
            tbl.Controls.Add(new Label { Text = "Triệu chứng" }, 0, 4); tbl.Controls.Add(txtTrieu, 1, 4);
            tbl.Controls.Add(new Label { Text = "Chẩn đoán" }, 0, 5); tbl.Controls.Add(txtChan, 1, 5);
            tbl.Controls.Add(new Label { Text = "Ghi chú" }, 0, 6); tbl.Controls.Add(txtGhiChu, 1, 6);

            var p = new FlowLayoutPanel { FlowDirection = FlowDirection.RightToLeft, Dock = DockStyle.Bottom, AutoSize = true };
            p.Controls.Add(ok); p.Controls.Add(cancel);
            Controls.Add(tbl); Controls.Add(p);

            numBN.Value = bn; numBS.Value = bs; numPhong.Value = phong;
            dtNgay.Value = ngay ?? DateTime.Today;
            txtTrieu.Text = trieu; txtChan.Text = chan; txtGhiChu.Text = ghi;
            AcceptButton = ok; CancelButton = cancel;
        }
    }
}
