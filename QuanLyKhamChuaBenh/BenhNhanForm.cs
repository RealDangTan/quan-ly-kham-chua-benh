using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace QuanLyKhamChuaBenh
{
    public partial class BenhNhanForm : Form
    {
        private readonly string _connStr =
            ConfigurationManager.ConnectionStrings["DefaultConnection"].ConnectionString;

        public BenhNhanForm()
        {
            InitializeComponent();
        }

        private void BenhNhanForm_Load(object sender, EventArgs e)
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
            using (var dlg = new BenhNhanEditDialog())
            {
                if (dlg.ShowDialog(this) == DialogResult.OK)
                {
                    try
                    {
                        using (var cnn = new SqlConnection(_connStr))
                        using (var cmd = new SqlCommand("ThemBenhNhan", cnn))
                        {
                            cmd.CommandType = CommandType.StoredProcedure;
                            cmd.Parameters.AddWithValue("@HoTen", dlg.HoTen);
                            cmd.Parameters.AddWithValue("@GioiTinh", (object)dlg.GioiTinh ?? DBNull.Value);
                            cmd.Parameters.AddWithValue("@NgaySinh", (object)dlg.NgaySinh ?? DBNull.Value);
                            cmd.Parameters.AddWithValue("@DiaChi", (object)dlg.DiaChi ?? DBNull.Value);
                            cmd.Parameters.AddWithValue("@SDT", (object)dlg.SDT ?? DBNull.Value);
                            cmd.Parameters.AddWithValue("@MaBHYT", (object)dlg.MaBHYT ?? DBNull.Value);
                            cnn.Open();
                            cmd.ExecuteNonQuery();
                        }
                        LoadData();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Không thêm được bệnh nhân.\n" + ex.Message,
                            "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (grid.CurrentRow == null) return;

            int maBN = Convert.ToInt32(grid.CurrentRow.Cells["colMaBN"].Value);
            string hoTen = Convert.ToString(grid.CurrentRow.Cells["colHoTen"].Value);
            string gioiTinh = Convert.ToString(grid.CurrentRow.Cells["colGioiTinh"].Value);
            object ngaySinhObj = grid.CurrentRow.Cells["colNgaySinh"].Value;
            DateTime? ngaySinh = ngaySinhObj == DBNull.Value || ngaySinhObj == null ? (DateTime?)null : Convert.ToDateTime(ngaySinhObj);
            string diaChi = Convert.ToString(grid.CurrentRow.Cells["colDiaChi"].Value);
            string sdt = Convert.ToString(grid.CurrentRow.Cells["colSDT"].Value);
            string maBHYT = Convert.ToString(grid.CurrentRow.Cells["colMaBHYT"].Value);

            using (var dlg = new BenhNhanEditDialog(hoTen, gioiTinh, ngaySinh, diaChi, sdt, maBHYT))
            {
                if (dlg.ShowDialog(this) == DialogResult.OK)
                {
                    try
                    {
                        using (var cnn = new SqlConnection(_connStr))
                        using (var cmd = new SqlCommand("SuaBenhNhan", cnn))
                        {
                            cmd.CommandType = CommandType.StoredProcedure;
                            cmd.Parameters.AddWithValue("@MaBN", maBN);
                            cmd.Parameters.AddWithValue("@HoTen", dlg.HoTen);
                            cmd.Parameters.AddWithValue("@GioiTinh", (object)dlg.GioiTinh ?? DBNull.Value);
                            cmd.Parameters.AddWithValue("@NgaySinh", (object)dlg.NgaySinh ?? DBNull.Value);
                            cmd.Parameters.AddWithValue("@DiaChi", (object)dlg.DiaChi ?? DBNull.Value);
                            cmd.Parameters.AddWithValue("@SDT", (object)dlg.SDT ?? DBNull.Value);
                            cmd.Parameters.AddWithValue("@MaBHYT", (object)dlg.MaBHYT ?? DBNull.Value);
                            cnn.Open();
                            cmd.ExecuteNonQuery();
                        }
                        LoadData();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Không sửa được bệnh nhân.\n" + ex.Message,
                            "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (grid.CurrentRow == null) return;

            int maBN = Convert.ToInt32(grid.CurrentRow.Cells["colMaBN"].Value);
            string hoTen = Convert.ToString(grid.CurrentRow.Cells["colHoTen"].Value);

            if (MessageBox.Show($"Xóa bệnh nhân: {hoTen}?", "Xác nhận",
                MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                try
                {
                    using (var cnn = new SqlConnection(_connStr))
                    using (var cmd = new SqlCommand("XoaBenhNhan", cnn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@MaBN", maBN);
                        cnn.Open();
                        cmd.ExecuteNonQuery();
                    }
                    LoadData();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Không xóa được bệnh nhân.\n" + ex.Message,
                        "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void LoadData(string keyword = null)
        {
            try
            {
                using (var cnn = new SqlConnection(_connStr))
                using (var da = new SqlDataAdapter())
                {
                    var sql = "SELECT MaBN, HoTen, GioiTinh, NgaySinh, DiaChi, SDT, MaBHYT FROM BenhNhan";
                    if (!string.IsNullOrWhiteSpace(keyword))
                    {
                        sql += " WHERE HoTen LIKE @kw OR SDT LIKE @kw";
                    }
                    using (var cmd = new SqlCommand(sql, cnn))
                    {
                        if (!string.IsNullOrWhiteSpace(keyword))
                            cmd.Parameters.AddWithValue("@kw", "%" + keyword + "%");
                        da.SelectCommand = cmd;

                        var dt = new DataTable();
                        da.Fill(dt);
                        grid.AutoGenerateColumns = false;
                        grid.DataSource = dt;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không tải được dữ liệu.\n" + ex.Message,
                    "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }

    // ======= Dialog nhập liệu đơn giản (không cần Designer) =======
    internal class BenhNhanEditDialog : Form
    {
        public string HoTen => txtHoTen.Text.Trim();
        public string GioiTinh => cboGioiTinh.Text;
        public DateTime? NgaySinh => chkNullNgaySinh.Checked ? (DateTime?)null : dtNgaySinh.Value.Date;
        public string DiaChi => txtDiaChi.Text.Trim();
        public string SDT => txtSDT.Text.Trim();
        public string MaBHYT => txtMaBHYT.Text.Trim();

        TextBox txtHoTen = new TextBox();
        ComboBox cboGioiTinh = new ComboBox();
        DateTimePicker dtNgaySinh = new DateTimePicker() { Format = DateTimePickerFormat.Short };
        CheckBox chkNullNgaySinh = new CheckBox() { Text = "Để trống" };
        TextBox txtDiaChi = new TextBox();
        TextBox txtSDT = new TextBox();
        TextBox txtMaBHYT = new TextBox();
        Button btnOK = new Button() { Text = "Lưu", DialogResult = DialogResult.OK };
        Button btnCancel = new Button() { Text = "Hủy", DialogResult = DialogResult.Cancel };

        public BenhNhanEditDialog(
            string hoTen = "", string gioiTinh = "", DateTime? ngaySinh = null,
            string diaChi = "", string sdt = "", string maBHYT = "")
        {
            Text = string.IsNullOrEmpty(hoTen) ? "Thêm bệnh nhân" : "Sửa bệnh nhân";
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MinimizeBox = MaximizeBox = false;
            AutoSize = true;
            AutoSizeMode = AutoSizeMode.GrowAndShrink;
            Padding = new Padding(10);

            cboGioiTinh.DropDownStyle = ComboBoxStyle.DropDownList;
            cboGioiTinh.Items.AddRange(new object[] { "Nam", "Nữ", "Khác" });

            var tbl = new TableLayoutPanel() { ColumnCount = 2, AutoSize = true };
            tbl.Controls.Add(new Label() { Text = "Họ tên", AutoSize = true }, 0, 0); tbl.Controls.Add(txtHoTen, 1, 0);
            tbl.Controls.Add(new Label() { Text = "Giới tính", AutoSize = true }, 0, 1); tbl.Controls.Add(cboGioiTinh, 1, 1);
            tbl.Controls.Add(new Label() { Text = "Ngày sinh", AutoSize = true }, 0, 2);
            var pDate = new FlowLayoutPanel() { AutoSize = true };
            pDate.Controls.Add(dtNgaySinh); pDate.Controls.Add(chkNullNgaySinh);
            tbl.Controls.Add(pDate, 1, 2);
            tbl.Controls.Add(new Label() { Text = "Địa chỉ", AutoSize = true }, 0, 3); tbl.Controls.Add(txtDiaChi, 1, 3);
            tbl.Controls.Add(new Label() { Text = "SĐT", AutoSize = true }, 0, 4); tbl.Controls.Add(txtSDT, 1, 4);
            tbl.Controls.Add(new Label() { Text = "Mã BHYT", AutoSize = true }, 0, 5); tbl.Controls.Add(txtMaBHYT, 1, 5);

            var btns = new FlowLayoutPanel() { FlowDirection = FlowDirection.RightToLeft, Dock = DockStyle.Bottom, AutoSize = true };
            btns.Controls.Add(btnOK); btns.Controls.Add(btnCancel);

            Controls.Add(tbl);
            Controls.Add(btns);

            // init values
            txtHoTen.Text = hoTen;
            cboGioiTinh.SelectedItem = string.IsNullOrEmpty(gioiTinh) ? "Nam" : gioiTinh;
            if (ngaySinh.HasValue) dtNgaySinh.Value = ngaySinh.Value; else chkNullNgaySinh.Checked = true;
            txtDiaChi.Text = diaChi; txtSDT.Text = sdt; txtMaBHYT.Text = maBHYT;

            AcceptButton = btnOK;
            CancelButton = btnCancel;
        }
    }
}
