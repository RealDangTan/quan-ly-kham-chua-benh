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

        private void btnEdit_Click(object s, EventArgs e)
        {
            if (grid.CurrentRow == null) return;
            int ma = Convert.ToInt32(grid.CurrentRow.Cells["colMaBenh"].Value);
            string ten = Convert.ToString(grid.CurrentRow.Cells["colTenBenh"].Value);
            string moTa = Convert.ToString(grid.CurrentRow.Cells["colMoTa"].Value);

            using var dlg = new BenhEditDialog(ten, moTa);
            if (dlg.ShowDialog(this) == DialogResult.OK)
            {
                try
                {
                    using var cnn = new SqlConnection(_connStr);
                    using var cmd = new SqlCommand("SuaBenh", cnn) { CommandType = CommandType.StoredProcedure };
                    cmd.Parameters.AddWithValue("@MaBenh", ma);
                    cmd.Parameters.AddWithValue("@TenBenh", dlg.TenBenh);
                    cmd.Parameters.AddWithValue("@MoTa", (object)dlg.MoTa ?? DBNull.Value);
                    cnn.Open(); cmd.ExecuteNonQuery(); LoadData();
                }
                catch (Exception ex) { MessageBox.Show("Sửa bệnh lỗi.\n" + ex.Message); }
            }
        }

        private void btnDelete_Click(object s, EventArgs e)
        {
            if (grid.CurrentRow == null) return;
            int ma = Convert.ToInt32(grid.CurrentRow.Cells["colMaBenh"].Value);
            string ten = Convert.ToString(grid.CurrentRow.Cells["colTenBenh"].Value);

            if (MessageBox.Show($"Xóa bệnh: {ten}?", "Xác nhận",
                MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                try
                {
                    using var cnn = new SqlConnection(_connStr);
                    using var cmd = new SqlCommand("XoaBenh", cnn) { CommandType = CommandType.StoredProcedure };
                    cmd.Parameters.AddWithValue("@MaBenh", ma);
                    cnn.Open(); cmd.ExecuteNonQuery(); LoadData();
                }
                catch (Exception ex) { MessageBox.Show("Xóa bệnh lỗi.\n" + ex.Message); }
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
