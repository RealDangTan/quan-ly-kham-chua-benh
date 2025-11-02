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

        private void btnEdit_Click(object s, EventArgs e)
        {
            if (grid.CurrentRow == null) return;
            int ma = Convert.ToInt32(grid.CurrentRow.Cells["colMaKhoa"].Value);
            string ten = Convert.ToString(grid.CurrentRow.Cells["colTenKhoa"].Value);
            string moTa = Convert.ToString(grid.CurrentRow.Cells["colMoTa"].Value);

            using var dlg = new KhoaEditDialog(ten, moTa);
            if (dlg.ShowDialog(this) == DialogResult.OK)
            {
                try
                {
                    using var cnn = new SqlConnection(_connStr);
                    using var cmd = new SqlCommand("SuaKhoa", cnn) { CommandType = CommandType.StoredProcedure };
                    cmd.Parameters.AddWithValue("@MaKhoa", ma);
                    cmd.Parameters.AddWithValue("@TenKhoa", dlg.TenKhoa);
                    cmd.Parameters.AddWithValue("@MoTa", (object)dlg.MoTa ?? DBNull.Value);
                    cnn.Open(); cmd.ExecuteNonQuery(); LoadData();
                }
                catch (Exception ex) { MessageBox.Show("Sửa khoa lỗi.\n" + ex.Message); }
            }
        }

        private void btnDelete_Click(object s, EventArgs e)
        {
            if (grid.CurrentRow == null) return;
            int ma = Convert.ToInt32(grid.CurrentRow.Cells["colMaKhoa"].Value);
            string ten = Convert.ToString(grid.CurrentRow.Cells["colTenKhoa"].Value);

            if (MessageBox.Show($"Xóa khoa: {ten}?", "Xác nhận",
                MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                try
                {
                    using var cnn = new SqlConnection(_connStr);
                    using var cmd = new SqlCommand("XoaKhoa", cnn) { CommandType = CommandType.StoredProcedure };
                    cmd.Parameters.AddWithValue("@MaKhoa", ma);
                    cnn.Open(); cmd.ExecuteNonQuery(); LoadData();
                }
                catch (Exception ex) { MessageBox.Show("Xóa khoa lỗi.\n" + ex.Message); }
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
