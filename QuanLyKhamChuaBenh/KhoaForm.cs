using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace QuanLyKhamChuaBenh
{
    public partial class KhoaForm : Form
    {
        private readonly string _connStr =
            ConfigurationManager.ConnectionStrings["DefaultConnection"].ConnectionString;

        public KhoaForm() { InitializeComponent(); }
        private void KhoaForm_Load(object s, EventArgs e) => LoadData();
        private void txtSearch_TextChanged(object s, EventArgs e) => LoadData(txtSearch.Text.Trim());
        private void btnRefresh_Click(object s, EventArgs e) { txtSearch.Clear(); LoadData(); }

        private void btnAdd_Click(object s, EventArgs e)
        {
            using var dlg = new KhoaEditDialog();
            if (dlg.ShowDialog(this) == DialogResult.OK)
            {
                try
                {
                    using var cnn = new SqlConnection(_connStr);
                    using var cmd = new SqlCommand("ThemKhoa", cnn) { CommandType = CommandType.StoredProcedure };
                    cmd.Parameters.AddWithValue("@TenKhoa", dlg.TenKhoa);
                    cmd.Parameters.AddWithValue("@MoTa", (object)dlg.MoTa ?? DBNull.Value);
                    cnn.Open(); cmd.ExecuteNonQuery(); LoadData();
                }
                catch (Exception ex) { MessageBox.Show("Thêm khoa lỗi.\n" + ex.Message); }
            }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (grid.CurrentRow == null)
            {
                MessageBox.Show("Vui lòng chọn khoa cần sửa.", "Thông báo",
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
            int maKhoa = Convert.ToInt32(row["MaKhoa"]);
            string tenKhoa = Convert.ToString(row["TenKhoa"]);
            string moTa = Convert.ToString(row["MoTa"]);

            using (var dlg = new KhoaEditDialog(tenKhoa, moTa))
            {
                if (dlg.ShowDialog(this) == DialogResult.OK)
                {
                    try
                    {
                        using (var cnn = new SqlConnection(_connStr))
                        using (var cmd = new SqlCommand("SuaKhoa", cnn))
                        {
                            cmd.CommandType = CommandType.StoredProcedure;
                            cmd.Parameters.AddWithValue("@MaKhoa", maKhoa);
                            cmd.Parameters.AddWithValue("@TenKhoa", dlg.TenKhoa);
                            cmd.Parameters.AddWithValue("@MoTa", (object)dlg.MoTa ?? DBNull.Value);
                            cnn.Open();
                            cmd.ExecuteNonQuery();
                        }
                        LoadData();
                    }
                    catch (SqlException ex)
                    {
                        // Nếu SP chưa tồn tại, fallback sang câu lệnh trực tiếp
                        if (ex.Message.Contains("could not find") || ex.Message.Contains("does not exist"))
                        {
                            try
                            {
                                using (var cnn = new SqlConnection(_connStr))
                                using (var cmd = new SqlCommand("UPDATE Khoa SET TenKhoa=@TenKhoa, MoTa=@MoTa WHERE MaKhoa=@MaKhoa", cnn))
                                {
                                    cmd.Parameters.AddWithValue("@MaKhoa", maKhoa);
                                    cmd.Parameters.AddWithValue("@TenKhoa", dlg.TenKhoa);
                                    cmd.Parameters.AddWithValue("@MoTa", (object)dlg.MoTa ?? DBNull.Value);
                                    cnn.Open();
                                    cmd.ExecuteNonQuery();
                                }
                                LoadData();
                            }
                            catch (Exception innerEx)
                            {
                                MessageBox.Show("Không thể sửa khoa.\n" + innerEx.Message);
                            }
                        }
                        else
                        {
                            MessageBox.Show("Không thể sửa khoa.\n" + ex.Message);
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Lỗi khi sửa khoa:\n" + ex.Message,
                            "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (grid.CurrentRow == null)
            {
                MessageBox.Show("Vui lòng chọn khoa cần xóa.", "Thông báo",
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
            int maKhoa = Convert.ToInt32(row["MaKhoa"]);
            string tenKhoa = Convert.ToString(row["TenKhoa"]);

            if (MessageBox.Show($"Bạn có chắc muốn xóa khoa:\n{tenKhoa} (Mã {maKhoa})?",
                "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes)
                return;

            try
            {
                using (var cnn = new SqlConnection(_connStr))
                using (var cmd = new SqlCommand("XoaKhoa", cnn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@MaKhoa", maKhoa);
                    cnn.Open();
                    cmd.ExecuteNonQuery();
                }

                LoadData();
                MessageBox.Show("Đã xóa khoa thành công.", "Thành công",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (SqlException ex)
            {
                if (ex.Message.Contains("could not find") || ex.Message.Contains("does not exist"))
                {
                    try
                    {
                        using (var cnn = new SqlConnection(_connStr))
                        using (var cmd = new SqlCommand("DELETE FROM Khoa WHERE MaKhoa=@MaKhoa", cnn))
                        {
                            cmd.Parameters.AddWithValue("@MaKhoa", maKhoa);
                            cnn.Open();
                            cmd.ExecuteNonQuery();
                        }

                        LoadData();
                        MessageBox.Show("Đã xóa khoa thành công (thực hiện bằng truy vấn trực tiếp).",
                            "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    catch (Exception innerEx)
                    {
                        MessageBox.Show("Không thể xóa khoa.\n" + innerEx.Message,
                            "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                else
                {
                    MessageBox.Show("Không thể xóa khoa.\n" + ex.Message,
                        "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không thể xóa khoa.\n" + ex.Message,
                    "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        private void LoadData(string kw = null)
        {
            try
            {
                using var cnn = new SqlConnection(_connStr);
                using var da = new SqlDataAdapter();
                string sql = "SELECT MaKhoa, TenKhoa, MoTa FROM Khoa";
                using var cmd = new SqlCommand(sql + (string.IsNullOrWhiteSpace(kw) ? "" : " WHERE TenKhoa LIKE @kw"), cnn);
                if (!string.IsNullOrWhiteSpace(kw)) cmd.Parameters.AddWithValue("@kw", "%" + kw + "%");
                da.SelectCommand = cmd; var dt = new DataTable(); da.Fill(dt);
                grid.AutoGenerateColumns = false; grid.DataSource = dt;
            }
            catch (Exception ex) { MessageBox.Show("Không tải được dữ liệu.\n" + ex.Message); }
        }
    }

    internal class KhoaEditDialog : Form
    {
        public string TenKhoa => txtTen.Text.Trim();
        public string MoTa => txtMoTa.Text.Trim();

        TextBox txtTen = new(); TextBox txtMoTa = new();
        Button ok = new() { Text = "Lưu", DialogResult = DialogResult.OK };
        Button cancel = new() { Text = "Hủy", DialogResult = DialogResult.Cancel };

        public KhoaEditDialog(string ten = "", string mota = "")
        {
            Text = string.IsNullOrEmpty(ten) ? "Thêm khoa" : "Sửa khoa";
            StartPosition = FormStartPosition.CenterParent; FormBorderStyle = FormBorderStyle.FixedDialog;
            AutoSize = true; AutoSizeMode = AutoSizeMode.GrowAndShrink; Padding = new Padding(10);

            var tbl = new TableLayoutPanel { ColumnCount = 2, AutoSize = true };
            tbl.Controls.Add(new Label { Text = "Tên khoa" }, 0, 0); tbl.Controls.Add(txtTen, 1, 0);
            tbl.Controls.Add(new Label { Text = "Mô tả" }, 0, 1); tbl.Controls.Add(txtMoTa, 1, 1);

            var buttons = new FlowLayoutPanel { FlowDirection = FlowDirection.RightToLeft, Dock = DockStyle.Bottom, AutoSize = true };
            buttons.Controls.Add(ok); buttons.Controls.Add(cancel);
            Controls.Add(tbl); Controls.Add(buttons);

            txtTen.Text = ten; txtMoTa.Text = mota; AcceptButton = ok; CancelButton = cancel;
        }
    }
}
