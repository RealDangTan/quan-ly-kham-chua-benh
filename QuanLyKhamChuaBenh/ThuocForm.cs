using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace QuanLyKhamChuaBenh
{
    public partial class ThuocForm : Form
    {
        private readonly string _connStr =
            ConfigurationManager.ConnectionStrings["DefaultConnection"].ConnectionString;

        public ThuocForm()
        {
            InitializeComponent();
        }

        private void ThuocForm_Load(object sender, EventArgs e) => LoadData();

        private void txtSearch_TextChanged(object sender, EventArgs e) =>
            LoadData(txtSearch.Text.Trim());

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            txtSearch.Clear();
            LoadData();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            using (var dlg = new ThuocEditDialog())
            {
                if (dlg.ShowDialog(this) == DialogResult.OK)
                {
                    try
                    {
                        using var cnn = new SqlConnection(_connStr);
                        using var cmd = new SqlCommand("ThemThuoc", cnn) { CommandType = CommandType.StoredProcedure };
                        cmd.Parameters.AddWithValue("@TenThuoc", dlg.TenThuoc);
                        cmd.Parameters.AddWithValue("@DonViTinh", (object)dlg.DonViTinh ?? DBNull.Value);
                        cmd.Parameters.AddWithValue("@DonGia", dlg.DonGia);
                        cmd.Parameters.AddWithValue("@SoLuongTon", dlg.SoLuongTon);
                        cmd.Parameters.AddWithValue("@XuatXu", (object)dlg.XuatXu ?? DBNull.Value);
                        cnn.Open(); cmd.ExecuteNonQuery();
                        LoadData();
                    }
                    catch (Exception ex) { MessageBox.Show("Thêm thuốc thất bại.\n" + ex.Message); }
                }
            }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (grid.CurrentRow == null)
            {
                MessageBox.Show("Vui lòng chọn thuốc cần sửa.", "Thông báo",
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
            int maThuoc = Convert.ToInt32(row["MaThuoc"]);
            string tenThuoc = Convert.ToString(row["TenThuoc"]);
            string donViTinh = Convert.ToString(row["DonViTinh"]);
            int soLuongTon = row["SoLuongTon"] == DBNull.Value ? 0 : Convert.ToInt32(row["SoLuongTon"]);
            decimal donGia = row["DonGia"] == DBNull.Value ? 0 : Convert.ToDecimal(row["DonGia"]);

            using (var dlg = new ThuocEditDialog(tenThuoc, donViTinh, soLuongTon, (int)donGia))
            {
                if (dlg.ShowDialog(this) == DialogResult.OK)
                {
                    try
                    {
                        using (var cnn = new SqlConnection(_connStr))
                        using (var cmd = new SqlCommand("SuaThuoc", cnn))
                        {
                            cmd.CommandType = CommandType.StoredProcedure;
                            cmd.Parameters.AddWithValue("@MaThuoc", maThuoc);
                            cmd.Parameters.AddWithValue("@TenThuoc", dlg.TenThuoc);
                            cmd.Parameters.AddWithValue("@DonViTinh", (object)dlg.DonViTinh ?? DBNull.Value);
                            cmd.Parameters.AddWithValue("@SoLuongTon", dlg.SoLuongTon);
                            cmd.Parameters.AddWithValue("@DonGia", dlg.DonGia);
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
UPDATE Thuoc
SET TenThuoc=@TenThuoc, DonViTinh=@DonViTinh,
    SoLuongTon=@SoLuongTon, DonGia=@DonGia
WHERE MaThuoc=@MaThuoc", cnn))
                                {
                                    cmd.Parameters.AddWithValue("@MaThuoc", maThuoc);
                                    cmd.Parameters.AddWithValue("@TenThuoc", dlg.TenThuoc);
                                    cmd.Parameters.AddWithValue("@DonViTinh", (object)dlg.DonViTinh ?? DBNull.Value);
                                    cmd.Parameters.AddWithValue("@SoLuongTon", dlg.SoLuongTon);
                                    cmd.Parameters.AddWithValue("@DonGia", dlg.DonGia);
                                    cnn.Open();
                                    cmd.ExecuteNonQuery();
                                }
                                LoadData();
                            }
                            catch (Exception innerEx)
                            {
                                MessageBox.Show("Không thể sửa thuốc.\n" + innerEx.Message);
                            }
                        }
                        else
                        {
                            MessageBox.Show("Không thể sửa thuốc.\n" + ex.Message);
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Lỗi khi sửa thuốc:\n" + ex.Message,
                            "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }


        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (grid.CurrentRow == null)
            {
                MessageBox.Show("Vui lòng chọn thuốc cần xóa.", "Thông báo",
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
            int maThuoc = Convert.ToInt32(row["MaThuoc"]);
            string tenThuoc = Convert.ToString(row["TenThuoc"]);

            if (MessageBox.Show($"Bạn có chắc muốn xóa thuốc:\n{tenThuoc} (Mã {maThuoc})?",
                "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes)
                return;

            try
            {
                using (var cnn = new SqlConnection(_connStr))
                using (var cmd = new SqlCommand("XoaThuoc", cnn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@MaThuoc", maThuoc);
                    cnn.Open();
                    cmd.ExecuteNonQuery();
                }

                LoadData();
                MessageBox.Show("Đã xóa thuốc thành công.", "Thành công",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (SqlException ex)
            {
                if (ex.Message.Contains("could not find") || ex.Message.Contains("does not exist"))
                {
                    try
                    {
                        using (var cnn = new SqlConnection(_connStr))
                        using (var cmd = new SqlCommand("DELETE FROM Thuoc WHERE MaThuoc=@MaThuoc", cnn))
                        {
                            cmd.Parameters.AddWithValue("@MaThuoc", maThuoc);
                            cnn.Open();
                            cmd.ExecuteNonQuery();
                        }

                        LoadData();
                        MessageBox.Show("Đã xóa thuốc thành công (thực hiện bằng truy vấn trực tiếp).",
                            "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    catch (Exception innerEx)
                    {
                        MessageBox.Show("Không thể xóa thuốc.\n" + innerEx.Message,
                            "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                else
                {
                    MessageBox.Show("Không thể xóa thuốc.\n" + ex.Message,
                        "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không thể xóa thuốc.\n" + ex.Message,
                    "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }



        private void LoadData(string keyword = null)
        {
            try
            {
                using var cnn = new SqlConnection(_connStr);
                using var da = new SqlDataAdapter();
                var sql = "SELECT MaThuoc, TenThuoc, DonViTinh, DonGia, SoLuongTon, XuatXu FROM Thuoc";
                using var cmd = new SqlCommand(sql + (string.IsNullOrWhiteSpace(keyword) ? "" : " WHERE TenThuoc LIKE @kw"), cnn);
                if (!string.IsNullOrWhiteSpace(keyword)) cmd.Parameters.AddWithValue("@kw", "%" + keyword + "%");
                da.SelectCommand = cmd;
                var dt = new DataTable(); da.Fill(dt);
                grid.AutoGenerateColumns = false; grid.DataSource = dt;
            }
            catch (Exception ex) { MessageBox.Show("Không tải được dữ liệu.\n" + ex.Message); }
        }
    }

    internal class ThuocEditDialog : Form
    {
        public string TenThuoc => txtTen.Text.Trim();
        public string DonViTinh => txtDVT.Text.Trim();
        public decimal DonGia => numDonGia.Value;
        public int SoLuongTon => (int)numTon.Value;
        public string XuatXu => txtXX.Text.Trim();

        TextBox txtTen = new(); TextBox txtDVT = new(); NumericUpDown numDonGia = new() { Maximum = 1000000000, DecimalPlaces = 0 };
        NumericUpDown numTon = new() { Maximum = 1000000 }; TextBox txtXX = new();
        Button btnOK = new() { Text = "Lưu", DialogResult = DialogResult.OK }; Button btnCancel = new() { Text = "Hủy", DialogResult = DialogResult.Cancel };

        public ThuocEditDialog(string ten = "", string dvt = "", decimal donGia = 0, int ton = 0, string xx = "")
        {
            Text = string.IsNullOrEmpty(ten) ? "Thêm thuốc" : "Sửa thuốc";
            StartPosition = FormStartPosition.CenterParent; FormBorderStyle = FormBorderStyle.FixedDialog;
            AutoSize = true; AutoSizeMode = AutoSizeMode.GrowAndShrink; Padding = new Padding(10);

            var tbl = new TableLayoutPanel { ColumnCount = 2, AutoSize = true };
            tbl.Controls.Add(new Label { Text = "Tên thuốc" }, 0, 0); tbl.Controls.Add(txtTen, 1, 0);
            tbl.Controls.Add(new Label { Text = "Đơn vị tính" }, 0, 1); tbl.Controls.Add(txtDVT, 1, 1);
            tbl.Controls.Add(new Label { Text = "Đơn giá" }, 0, 2); tbl.Controls.Add(numDonGia, 1, 2);
            tbl.Controls.Add(new Label { Text = "Tồn kho" }, 0, 3); tbl.Controls.Add(numTon, 1, 3);
            tbl.Controls.Add(new Label { Text = "Xuất xứ" }, 0, 4); tbl.Controls.Add(txtXX, 1, 4);

            var buttons = new FlowLayoutPanel { FlowDirection = FlowDirection.RightToLeft, Dock = DockStyle.Bottom, AutoSize = true };
            buttons.Controls.Add(btnOK); buttons.Controls.Add(btnCancel);
            Controls.Add(tbl); Controls.Add(buttons);

            txtTen.Text = ten; txtDVT.Text = dvt; numDonGia.Value = donGia; numTon.Value = ton; txtXX.Text = xx;
            AcceptButton = btnOK; CancelButton = btnCancel;
        }
    }
}
