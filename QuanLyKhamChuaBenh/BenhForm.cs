using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace QuanLyKhamChuaBenh
{
    public partial class BenhForm : Form
    {
        private readonly string _connStr =
            ConfigurationManager.ConnectionStrings["DefaultConnection"].ConnectionString;

        public BenhForm() { InitializeComponent(); }
        private void BenhForm_Load(object s, EventArgs e) => LoadData();
        private void txtSearch_TextChanged(object s, EventArgs e) => LoadData(txtSearch.Text.Trim());
        private void btnRefresh_Click(object s, EventArgs e) { txtSearch.Clear(); LoadData(); }

        private void btnAdd_Click(object s, EventArgs e)
        {
            using var dlg = new BenhEditDialog();
            if (dlg.ShowDialog(this) == DialogResult.OK)
            {
                try
                {
                    using var cnn = new SqlConnection(_connStr);
                    using var cmd = new SqlCommand("ThemBenh", cnn) { CommandType = CommandType.StoredProcedure };
                    cmd.Parameters.AddWithValue("@TenBenh", dlg.TenBenh);
                    cmd.Parameters.AddWithValue("@MoTa", (object)dlg.MoTa ?? DBNull.Value);
                    cnn.Open(); cmd.ExecuteNonQuery(); LoadData();
                }
                catch (Exception ex) { MessageBox.Show("Thêm bệnh lỗi.\n" + ex.Message); }
            }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (grid.CurrentRow == null)
            {
                MessageBox.Show("Vui lòng chọn bệnh cần sửa.", "Thông báo",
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
            int maBenh = Convert.ToInt32(row["MaBenh"]);
            string tenBenh = Convert.ToString(row["TenBenh"]);
            string moTa = Convert.ToString(row["MoTa"]);

            using (var dlg = new BenhEditDialog(tenBenh, moTa))
            {
                if (dlg.ShowDialog(this) == DialogResult.OK)
                {
                    try
                    {
                        using (var cnn = new SqlConnection(_connStr))
                        using (var cmd = new SqlCommand("SuaBenh", cnn))
                        {
                            cmd.CommandType = CommandType.StoredProcedure;
                            cmd.Parameters.AddWithValue("@MaBenh", maBenh);
                            cmd.Parameters.AddWithValue("@TenBenh", dlg.TenBenh);
                            cmd.Parameters.AddWithValue("@MoTa", (object)dlg.MoTa ?? DBNull.Value);
                            cnn.Open();
                            cmd.ExecuteNonQuery();
                        }
                        LoadData();
                    }
                    catch (SqlException ex)
                    {
                        if (ex.Message.Contains("could not find") || ex.Message.Contains("does not exist"))
                        {
                            // fallback nếu chưa có procedure
                            try
                            {
                                using (var cnn = new SqlConnection(_connStr))
                                using (var cmd = new SqlCommand(@"
UPDATE Benh
SET TenBenh=@TenBenh, MoTa=@MoTa
WHERE MaBenh=@MaBenh", cnn))
                                {
                                    cmd.Parameters.AddWithValue("@MaBenh", maBenh);
                                    cmd.Parameters.AddWithValue("@TenBenh", dlg.TenBenh);
                                    cmd.Parameters.AddWithValue("@MoTa", (object)dlg.MoTa ?? DBNull.Value);
                                    cnn.Open();
                                    cmd.ExecuteNonQuery();
                                }
                                LoadData();
                            }
                            catch (Exception innerEx)
                            {
                                MessageBox.Show("Không thể sửa bệnh.\n" + innerEx.Message);
                            }
                        }
                        else
                        {
                            MessageBox.Show("Không thể sửa bệnh.\n" + ex.Message);
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Lỗi khi sửa bệnh:\n" + ex.Message,
                            "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }


        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (grid.CurrentRow == null)
            {
                MessageBox.Show("Vui lòng chọn bệnh cần xóa.", "Thông báo",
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
            int maBenh = Convert.ToInt32(row["MaBenh"]);
            string tenBenh = Convert.ToString(row["TenBenh"]);

            if (MessageBox.Show($"Bạn có chắc muốn xóa bệnh:\n{tenBenh} (Mã {maBenh})?",
                "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes)
                return;

            try
            {
                using (var cnn = new SqlConnection(_connStr))
                using (var cmd = new SqlCommand("XoaBenh", cnn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@MaBenh", maBenh);
                    cnn.Open();
                    cmd.ExecuteNonQuery();
                }

                LoadData();
                MessageBox.Show("Đã xóa bệnh thành công.", "Thành công",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (SqlException ex)
            {
                if (ex.Message.Contains("could not find") || ex.Message.Contains("does not exist"))
                {
                    // fallback xóa trực tiếp
                    try
                    {
                        using (var cnn = new SqlConnection(_connStr))
                        using (var cmd = new SqlCommand("DELETE FROM Benh WHERE MaBenh=@MaBenh", cnn))
                        {
                            cmd.Parameters.AddWithValue("@MaBenh", maBenh);
                            cnn.Open();
                            cmd.ExecuteNonQuery();
                        }

                        LoadData();
                        MessageBox.Show("Đã xóa bệnh thành công (thực hiện bằng truy vấn trực tiếp).",
                            "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    catch (Exception innerEx)
                    {
                        MessageBox.Show("Không thể xóa bệnh.\n" + innerEx.Message,
                            "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                else
                {
                    MessageBox.Show("Không thể xóa bệnh.\n" + ex.Message,
                        "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không thể xóa bệnh.\n" + ex.Message,
                    "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        private void LoadData(string kw = null)
        {
            try
            {
                using var cnn = new SqlConnection(_connStr);
                using var da = new SqlDataAdapter();
                string sql = "SELECT MaBenh, TenBenh, MoTa FROM Benh";
                using var cmd = new SqlCommand(sql + (string.IsNullOrWhiteSpace(kw) ? "" : " WHERE TenBenh LIKE @kw"), cnn);
                if (!string.IsNullOrWhiteSpace(kw)) cmd.Parameters.AddWithValue("@kw", "%" + kw + "%");
                da.SelectCommand = cmd; var dt = new DataTable(); da.Fill(dt);
                grid.AutoGenerateColumns = false; grid.DataSource = dt;
            }
            catch (Exception ex) { MessageBox.Show("Không tải được dữ liệu.\n" + ex.Message); }
        }
    }

    internal class BenhEditDialog : Form
    {
        public string TenBenh => txtTen.Text.Trim();
        public string MoTa => txtMoTa.Text.Trim();

        TextBox txtTen = new(); TextBox txtMoTa = new();
        Button ok = new() { Text = "Lưu", DialogResult = DialogResult.OK };
        Button cancel = new() { Text = "Hủy", DialogResult = DialogResult.Cancel };

        public BenhEditDialog(string ten = "", string moTa = "")
        {
            Text = string.IsNullOrEmpty(ten) ? "Thêm bệnh" : "Sửa bệnh";
            StartPosition = FormStartPosition.CenterParent; FormBorderStyle = FormBorderStyle.FixedDialog;
            AutoSize = true; AutoSizeMode = AutoSizeMode.GrowAndShrink; Padding = new Padding(10);

            var tbl = new TableLayoutPanel { ColumnCount = 2, AutoSize = true };
            tbl.Controls.Add(new Label { Text = "Tên bệnh" }, 0, 0); tbl.Controls.Add(txtTen, 1, 0);
            tbl.Controls.Add(new Label { Text = "Mô tả" }, 0, 1); tbl.Controls.Add(txtMoTa, 1, 1);

            var buttons = new FlowLayoutPanel { FlowDirection = FlowDirection.RightToLeft, Dock = DockStyle.Bottom, AutoSize = true };
            buttons.Controls.Add(ok); buttons.Controls.Add(cancel);
            Controls.Add(tbl); Controls.Add(buttons);

            txtTen.Text = ten; txtMoTa.Text = moTa; AcceptButton = ok; CancelButton = cancel;
        }
    }
}
