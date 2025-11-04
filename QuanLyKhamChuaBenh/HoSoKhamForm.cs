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

        internal class HoSoKhamEditDialog : Form
        {
            public int MaBN => (int)numBN.Value;
            public int MaBS => (int)numBS.Value;
            public int MaPhong => (int)numPhong.Value;
            public int MaBenh => (int)numBenh.Value;
            public DateTime NgayKham => dtNgayKham.Value.Date;
            public string TrieuChung => txtTrieuChung.Text.Trim();
            public string ChanDoan => txtChanDoan.Text.Trim();
            public string GhiChu => txtGhiChu.Text.Trim();

            // Controls
            NumericUpDown numBN = new() { Maximum = 999999 };
            NumericUpDown numBS = new() { Maximum = 999999 };
            NumericUpDown numPhong = new() { Maximum = 999999 };
            NumericUpDown numBenh = new() { Maximum = 999999 };
            DateTimePicker dtNgayKham = new() { Format = DateTimePickerFormat.Short };
            TextBox txtTrieuChung = new();
            TextBox txtChanDoan = new();
            TextBox txtGhiChu = new();
            Button ok = new() { Text = "Lưu", DialogResult = DialogResult.OK };
            Button cancel = new() { Text = "Hủy", DialogResult = DialogResult.Cancel };

            // Constructor KHÔNG tham số (dùng khi thêm mới)
            public HoSoKhamEditDialog()
            {
                BuildLayout();
            }

            // Constructor CÓ tham số (dùng khi sửa)
            public HoSoKhamEditDialog(int maBN, int maBS, int maPhong, DateTime ngayKham, int maBenh,
                string trieuChung, string chanDoan, string ghiChu)
            {
                BuildLayout();

                numBN.Value = maBN;
                numBS.Value = maBS;
                numPhong.Value = maPhong;
                numBenh.Value = maBenh;
                dtNgayKham.Value = ngayKham;
                txtTrieuChung.Text = trieuChung;
                txtChanDoan.Text = chanDoan;
                txtGhiChu.Text = ghiChu;
            }

            private void BuildLayout()
            {
                Text = "Chỉnh sửa hồ sơ khám";
                StartPosition = FormStartPosition.CenterParent;
                AutoSize = true;
                AutoSizeMode = AutoSizeMode.GrowAndShrink;
                Padding = new Padding(10);

                var tbl = new TableLayoutPanel { ColumnCount = 2, AutoSize = true };
                tbl.Controls.Add(new Label { Text = "Mã bệnh nhân" }, 0, 0); tbl.Controls.Add(numBN, 1, 0);
                tbl.Controls.Add(new Label { Text = "Mã bác sĩ" }, 0, 1); tbl.Controls.Add(numBS, 1, 1);
                tbl.Controls.Add(new Label { Text = "Mã phòng khám" }, 0, 2); tbl.Controls.Add(numPhong, 1, 2);
                tbl.Controls.Add(new Label { Text = "Ngày khám" }, 0, 3); tbl.Controls.Add(dtNgayKham, 1, 3);
                tbl.Controls.Add(new Label { Text = "Mã bệnh" }, 0, 4); tbl.Controls.Add(numBenh, 1, 4);
                tbl.Controls.Add(new Label { Text = "Triệu chứng" }, 0, 5); tbl.Controls.Add(txtTrieuChung, 1, 5);
                tbl.Controls.Add(new Label { Text = "Chẩn đoán" }, 0, 6); tbl.Controls.Add(txtChanDoan, 1, 6);
                tbl.Controls.Add(new Label { Text = "Ghi chú" }, 0, 7); tbl.Controls.Add(txtGhiChu, 1, 7);

                var btns = new FlowLayoutPanel { FlowDirection = FlowDirection.RightToLeft, AutoSize = true };
                btns.Controls.Add(ok);
                btns.Controls.Add(cancel);

                Controls.Add(tbl);
                Controls.Add(btns);

                AcceptButton = ok;
                CancelButton = cancel;
            }
        }


        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (grid.CurrentRow == null)
            {
                MessageBox.Show("Vui lòng chọn hồ sơ khám cần sửa.", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var drv = grid.CurrentRow.DataBoundItem as DataRowView;
            if (drv == null)
            {
                MessageBox.Show("Không thể lấy dữ liệu dòng được chọn.", "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            DataRow row = drv.Row;

            int maHS = Convert.ToInt32(row["MaHS"]);
            int maBN = row.Table.Columns.Contains("MaBN") && row["MaBN"] != DBNull.Value
                ? Convert.ToInt32(row["MaBN"]) : 0;
            int maBS = row.Table.Columns.Contains("MaBS") && row["MaBS"] != DBNull.Value
                ? Convert.ToInt32(row["MaBS"]) : 0;
            int maPhong = row.Table.Columns.Contains("MaPhong") && row["MaPhong"] != DBNull.Value
                ? Convert.ToInt32(row["MaPhong"]) : 0;
            int maBenh = row.Table.Columns.Contains("MaBenh") && row["MaBenh"] != DBNull.Value
                ? Convert.ToInt32(row["MaBenh"]) : 0;

            DateTime ngayKham = row.Table.Columns.Contains("NgayKham") && row["NgayKham"] != DBNull.Value
                ? Convert.ToDateTime(row["NgayKham"]) : DateTime.Today;

            string trieuChung = row.Table.Columns.Contains("TrieuChung") ? Convert.ToString(row["TrieuChung"]) : "";
            string chanDoan = row.Table.Columns.Contains("ChanDoan") ? Convert.ToString(row["ChanDoan"]) : "";
            string ghiChu = row.Table.Columns.Contains("GhiChu") ? Convert.ToString(row["GhiChu"]) : "";

            // Mở dialog chỉnh sửa
            using (var dlg = new HoSoKhamEditDialog(maBN, maBS, maPhong, ngayKham, maBenh, trieuChung, chanDoan, ghiChu))
            {
                if (dlg.ShowDialog(this) == DialogResult.OK)
                {
                    try
                    {
                        using (var cnn = new SqlConnection(_connStr))
                        using (var cmd = new SqlCommand("SuaHoSoKham", cnn))
                        {
                            cmd.CommandType = CommandType.StoredProcedure;
                            cmd.Parameters.AddWithValue("@MaHS", maHS);
                            cmd.Parameters.AddWithValue("@MaBN", dlg.MaBN);
                            cmd.Parameters.AddWithValue("@MaBS", dlg.MaBS);
                            cmd.Parameters.AddWithValue("@MaPhong", dlg.MaPhong);
                            cmd.Parameters.AddWithValue("@NgayKham", dlg.NgayKham);
                            cmd.Parameters.AddWithValue("@MaBenh", dlg.MaBenh);
                            cmd.Parameters.AddWithValue("@TrieuChung", (object)dlg.TrieuChung ?? DBNull.Value);
                            cmd.Parameters.AddWithValue("@ChanDoan", (object)dlg.ChanDoan ?? DBNull.Value);
                            cmd.Parameters.AddWithValue("@GhiChu", (object)dlg.GhiChu ?? DBNull.Value);
                            cnn.Open();
                            cmd.ExecuteNonQuery();
                        }

                        LoadData();
                    }
                    catch (SqlException ex)
                    {
                        // Nếu SP chưa có, fallback sang UPDATE trực tiếp
                        if (ex.Message.Contains("could not find") || ex.Message.Contains("does not exist"))
                        {
                            try
                            {
                                using (var cnn = new SqlConnection(_connStr))
                                using (var cmd = new SqlCommand(@"
UPDATE HoSoKham
SET MaBN=@MaBN, MaBS=@MaBS, MaPhong=@MaPhong, NgayKham=@NgayKham,
    MaBenh=@MaBenh, TrieuChung=@TrieuChung, ChanDoan=@ChanDoan, GhiChu=@GhiChu
WHERE MaHS=@MaHS", cnn))
                                {
                                    cmd.Parameters.AddWithValue("@MaHS", maHS);
                                    cmd.Parameters.AddWithValue("@MaBN", dlg.MaBN);
                                    cmd.Parameters.AddWithValue("@MaBS", dlg.MaBS);
                                    cmd.Parameters.AddWithValue("@MaPhong", dlg.MaPhong);
                                    cmd.Parameters.AddWithValue("@NgayKham", dlg.NgayKham);
                                    cmd.Parameters.AddWithValue("@MaBenh", dlg.MaBenh);
                                    cmd.Parameters.AddWithValue("@TrieuChung", (object)dlg.TrieuChung ?? DBNull.Value);
                                    cmd.Parameters.AddWithValue("@ChanDoan", (object)dlg.ChanDoan ?? DBNull.Value);
                                    cmd.Parameters.AddWithValue("@GhiChu", (object)dlg.GhiChu ?? DBNull.Value);
                                    cnn.Open();
                                    cmd.ExecuteNonQuery();
                                }
                                LoadData();
                            }
                            catch (Exception innerEx)
                            {
                                MessageBox.Show("Không thể sửa hồ sơ khám.\n" + innerEx.Message);
                            }
                        }
                        else
                        {
                            MessageBox.Show("Không thể sửa hồ sơ khám.\n" + ex.Message);
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Lỗi khi sửa hồ sơ khám:\n" + ex.Message,
                            "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }


        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (grid.CurrentRow == null)
            {
                MessageBox.Show("Vui lòng chọn hồ sơ khám cần xóa.", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var drv = grid.CurrentRow.DataBoundItem as DataRowView;
            if (drv == null)
            {
                MessageBox.Show("Không thể xác định dòng được chọn.", "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            DataRow row = drv.Row;
            int maHS = Convert.ToInt32(row["MaHS"]);
            int maBN = row["MaBN"] == DBNull.Value ? 0 : Convert.ToInt32(row["MaBN"]);
            string info = $"Mã hồ sơ {maHS} - Bệnh nhân {maBN}";

            if (MessageBox.Show($"Bạn có chắc muốn xóa hồ sơ khám:\n{info}?",
                "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes)
                return;

            try
            {
                using (var cnn = new SqlConnection(_connStr))
                using (var cmd = new SqlCommand("XoaHoSoKham", cnn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@MaHS", maHS);
                    cnn.Open();
                    cmd.ExecuteNonQuery();
                }

                LoadData();
                MessageBox.Show("Đã xóa hồ sơ khám thành công.", "Thành công",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (SqlException ex)
            {
                if (ex.Message.Contains("could not find") || ex.Message.Contains("does not exist"))
                {
                    try
                    {
                        using (var cnn = new SqlConnection(_connStr))
                        using (var cmd = new SqlCommand("DELETE FROM HoSoKham WHERE MaHS=@MaHS", cnn))
                        {
                            cmd.Parameters.AddWithValue("@MaHS", maHS);
                            cnn.Open();
                            cmd.ExecuteNonQuery();
                        }

                        LoadData();
                        MessageBox.Show("Đã xóa hồ sơ khám thành công (thực hiện bằng truy vấn trực tiếp).",
                            "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    catch (Exception innerEx)
                    {
                        MessageBox.Show("Không thể xóa hồ sơ khám.\n" + innerEx.Message,
                            "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                else
                {
                    MessageBox.Show("Không thể xóa hồ sơ khám.\n" + ex.Message,
                        "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không thể xóa hồ sơ khám.\n" + ex.Message,
                    "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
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
