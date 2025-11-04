using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace QuanLyKhamChuaBenh
{
    public partial class PhongKhamForm : Form
    {
        private readonly string _connStr =
            ConfigurationManager.ConnectionStrings["DefaultConnection"].ConnectionString;

        public PhongKhamForm() { InitializeComponent(); }
        private void PhongKhamForm_Load(object s, EventArgs e) => LoadData();
        private void txtSearch_TextChanged(object s, EventArgs e) => LoadData(txtSearch.Text.Trim());
        private void btnRefresh_Click(object s, EventArgs e) { txtSearch.Clear(); LoadData(); }

        private void btnAdd_Click(object s, EventArgs e)
        {
            using var dlg = new PhongKhamEditDialog();
            if (dlg.ShowDialog(this) == DialogResult.OK)
            {
                try
                {
                    using var cnn = new SqlConnection(_connStr);
                    using var cmd = new SqlCommand("ThemPhongKham", cnn) { CommandType = CommandType.StoredProcedure };
                    cmd.Parameters.AddWithValue("@TenPhong", dlg.TenPhong);
                    cmd.Parameters.AddWithValue("@MaKhoa", dlg.MaKhoa);
                    cnn.Open(); cmd.ExecuteNonQuery(); LoadData();
                }
                catch (Exception ex) { MessageBox.Show("Thêm phòng lỗi.\n" + ex.Message); }
            }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (grid.CurrentRow == null)
            {
                MessageBox.Show("Vui lòng chọn phòng khám cần sửa.", "Thông báo",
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
            int maPhong = Convert.ToInt32(row["MaPhong"]);
            string tenPhong = Convert.ToString(row["TenPhong"]);
            int maKhoa = row["MaKhoa"] == DBNull.Value ? 0 : Convert.ToInt32(row["MaKhoa"]);

            using (var dlg = new PhongKhamEditDialog(tenPhong, maKhoa))
            {
                if (dlg.ShowDialog(this) == DialogResult.OK)
                {
                    try
                    {
                        using (var cnn = new SqlConnection(_connStr))
                        using (var cmd = new SqlCommand("SuaPhongKham", cnn))
                        {
                            cmd.CommandType = CommandType.StoredProcedure;
                            cmd.Parameters.AddWithValue("@MaPhong", maPhong);
                            cmd.Parameters.AddWithValue("@TenPhong", dlg.TenPhong);
                            cmd.Parameters.AddWithValue("@MaKhoa", dlg.MaKhoa);
                            cnn.Open();
                            cmd.ExecuteNonQuery();
                        }
                        LoadData();
                    }
                    catch (SqlException ex)
                    {
                        // Fallback nếu SP chưa có
                        if (ex.Message.Contains("could not find") || ex.Message.Contains("does not exist"))
                        {
                            try
                            {
                                using (var cnn = new SqlConnection(_connStr))
                                using (var cmd = new SqlCommand(@"
UPDATE PhongKham
SET TenPhong = @TenPhong, MaKhoa = @MaKhoa
WHERE MaPhong = @MaPhong", cnn))
                                {
                                    cmd.Parameters.AddWithValue("@MaPhong", maPhong);
                                    cmd.Parameters.AddWithValue("@TenPhong", dlg.TenPhong);
                                    cmd.Parameters.AddWithValue("@MaKhoa", dlg.MaKhoa);
                                    cnn.Open();
                                    cmd.ExecuteNonQuery();
                                }
                                LoadData();
                            }
                            catch (Exception innerEx)
                            {
                                MessageBox.Show("Không thể sửa phòng khám.\n" + innerEx.Message);
                            }
                        }
                        else
                        {
                            MessageBox.Show("Không thể sửa phòng khám.\n" + ex.Message);
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Lỗi khi sửa phòng khám:\n" + ex.Message,
                            "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }


        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (grid.CurrentRow == null)
            {
                MessageBox.Show("Vui lòng chọn phòng khám cần xóa.", "Thông báo",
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
            int maPhong = Convert.ToInt32(row["MaPhong"]);
            string tenPhong = Convert.ToString(row["TenPhong"]);

            if (MessageBox.Show($"Bạn có chắc muốn xóa phòng khám:\n{tenPhong} (Mã {maPhong})?",
                "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes)
                return;

            try
            {
                using (var cnn = new SqlConnection(_connStr))
                using (var cmd = new SqlCommand("XoaPhongKham", cnn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@MaPhong", maPhong);
                    cnn.Open();
                    cmd.ExecuteNonQuery();
                }

                LoadData();
                MessageBox.Show("Đã xóa phòng khám thành công.", "Thành công",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (SqlException ex)
            {
                if (ex.Message.Contains("could not find") || ex.Message.Contains("does not exist"))
                {
                    try
                    {
                        using (var cnn = new SqlConnection(_connStr))
                        using (var cmd = new SqlCommand("DELETE FROM PhongKham WHERE MaPhong=@MaPhong", cnn))
                        {
                            cmd.Parameters.AddWithValue("@MaPhong", maPhong);
                            cnn.Open();
                            cmd.ExecuteNonQuery();
                        }

                        LoadData();
                        MessageBox.Show("Đã xóa phòng khám thành công (thực hiện bằng truy vấn trực tiếp).",
                            "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    catch (Exception innerEx)
                    {
                        MessageBox.Show("Không thể xóa phòng khám.\n" + innerEx.Message,
                            "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                else
                {
                    MessageBox.Show("Không thể xóa phòng khám.\n" + ex.Message,
                        "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không thể xóa phòng khám.\n" + ex.Message,
                    "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        private void LoadData(string kw = null)
        {
            try
            {
                using var cnn = new SqlConnection(_connStr);
                using var da = new SqlDataAdapter();
                string sql = "SELECT MaPhong, TenPhong, MaKhoa FROM PhongKham";
                using var cmd = new SqlCommand(sql + (string.IsNullOrWhiteSpace(kw) ? "" : " WHERE TenPhong LIKE @kw"), cnn);
                if (!string.IsNullOrWhiteSpace(kw)) cmd.Parameters.AddWithValue("@kw", "%" + kw + "%");
                da.SelectCommand = cmd; var dt = new DataTable(); da.Fill(dt);
                grid.AutoGenerateColumns = false; grid.DataSource = dt;
            }
            catch (Exception ex) { MessageBox.Show("Không tải được dữ liệu.\n" + ex.Message); }
        }
    }

    internal class PhongKhamEditDialog : Form
    {
        public string TenPhong => txtTen.Text.Trim();
        public int MaKhoa => (int)numMaKhoa.Value;

        TextBox txtTen = new(); NumericUpDown numMaKhoa = new() { Minimum = 1, Maximum = 999999 };
        Button ok = new() { Text = "Lưu", DialogResult = DialogResult.OK };
        Button cancel = new() { Text = "Hủy", DialogResult = DialogResult.Cancel };

        public PhongKhamEditDialog(string ten = "", int makhoa = 1)
        {
            Text = string.IsNullOrEmpty(ten) ? "Thêm phòng" : "Sửa phòng";
            StartPosition = FormStartPosition.CenterParent; FormBorderStyle = FormBorderStyle.FixedDialog;
            AutoSize = true; AutoSizeMode = AutoSizeMode.GrowAndShrink; Padding = new Padding(10);

            var tbl = new TableLayoutPanel { ColumnCount = 2, AutoSize = true };
            tbl.Controls.Add(new Label { Text = "Tên phòng" }, 0, 0); tbl.Controls.Add(txtTen, 1, 0);
            tbl.Controls.Add(new Label { Text = "Mã khoa" }, 0, 1); tbl.Controls.Add(numMaKhoa, 1, 1);

            var buttons = new FlowLayoutPanel { FlowDirection = FlowDirection.RightToLeft, Dock = DockStyle.Bottom, AutoSize = true };
            buttons.Controls.Add(ok); buttons.Controls.Add(cancel);
            Controls.Add(tbl); Controls.Add(buttons);

            txtTen.Text = ten; numMaKhoa.Value = makhoa <= 0 ? 1 : makhoa;
            AcceptButton = ok; CancelButton = cancel;
        }
    }
}
