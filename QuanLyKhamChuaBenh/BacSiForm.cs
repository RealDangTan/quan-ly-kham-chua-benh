using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace QuanLyKhamChuaBenh
{
    public partial class BacSiForm : Form
    {
        private readonly string _connStr =
            ConfigurationManager.ConnectionStrings["DefaultConnection"].ConnectionString;

        public BacSiForm()
        {
            InitializeComponent();
        }

        private void BacSiForm_Load(object sender, EventArgs e)
        {
            // TODO: This line of code loads data into the 'quanLyKhamChuaBenhDataSet.BacSi' table. You can move, or remove it, as needed.
            this.bacSiTableAdapter.Fill(this.quanLyKhamChuaBenhDataSet.BacSi);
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
            using (var dlg = new BacSiEditDialog())
            {
                if (dlg.ShowDialog(this) == DialogResult.OK)
                {
                    try
                    {
                        using (var cnn = new SqlConnection(_connStr))
                        using (var cmd = new SqlCommand("ThemBacSi", cnn))
                        {
                            cmd.CommandType = CommandType.StoredProcedure;
                            cmd.Parameters.AddWithValue("@HoTen", dlg.HoTen);
                            cmd.Parameters.AddWithValue("@GioiTinh", (object)dlg.GioiTinh ?? DBNull.Value);
                            cmd.Parameters.AddWithValue("@NgaySinh", (object)dlg.NgaySinh ?? DBNull.Value);
                            cmd.Parameters.AddWithValue("@SDT", (object)dlg.SDT ?? DBNull.Value);
                            cmd.Parameters.AddWithValue("@MaKhoa", dlg.MaKhoa);
                            cnn.Open();
                            cmd.ExecuteNonQuery();
                        }
                        LoadData();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Không thêm được bác sĩ.\n" + ex.Message,
                            "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (grid.CurrentRow == null) return;

            int maBS = Convert.ToInt32(grid.CurrentRow.Cells["colMaBS"].Value);
            string hoTen = Convert.ToString(grid.CurrentRow.Cells["colHoTen"].Value);
            string gioiTinh = Convert.ToString(grid.CurrentRow.Cells["colGioiTinh"].Value);
            object ngaySinhObj = grid.CurrentRow.Cells["colNgaySinh"].Value;
            DateTime? ngaySinh = ngaySinhObj == DBNull.Value || ngaySinhObj == null ? (DateTime?)null : Convert.ToDateTime(ngaySinhObj);
            string sdt = Convert.ToString(grid.CurrentRow.Cells["colSDT"].Value);
            int maKhoa = grid.CurrentRow.Cells["colMaKhoa"].Value == DBNull.Value ? 0 : Convert.ToInt32(grid.CurrentRow.Cells["colMaKhoa"].Value);

            using (var dlg = new BacSiEditDialog(hoTen, gioiTinh, ngaySinh, sdt, maKhoa))
            {
                if (dlg.ShowDialog(this) == DialogResult.OK)
                {
                    try
                    {
                        using (var cnn = new SqlConnection(_connStr))
                        using (var cmd = new SqlCommand("SuaBacSi", cnn))
                        {
                            cmd.CommandType = CommandType.StoredProcedure;
                            cmd.Parameters.AddWithValue("@MaBS", maBS);
                            cmd.Parameters.AddWithValue("@HoTen", dlg.HoTen);
                            cmd.Parameters.AddWithValue("@GioiTinh", (object)dlg.GioiTinh ?? DBNull.Value);
                            cmd.Parameters.AddWithValue("@NgaySinh", (object)dlg.NgaySinh ?? DBNull.Value);
                            cmd.Parameters.AddWithValue("@SDT", (object)dlg.SDT ?? DBNull.Value);
                            cmd.Parameters.AddWithValue("@MaKhoa", dlg.MaKhoa);
                            cnn.Open();
                            cmd.ExecuteNonQuery();
                        }
                        LoadData();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Không sửa được bác sĩ.\n" + ex.Message,
                            "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (grid.CurrentRow == null) return;

            int maBS = Convert.ToInt32(grid.CurrentRow.Cells["colMaBS"].Value);
            string hoTen = Convert.ToString(grid.CurrentRow.Cells["colHoTen"].Value);

            if (MessageBox.Show($"Xóa bác sĩ: {hoTen}?", "Xác nhận",
                MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                try
                {
                    using (var cnn = new SqlConnection(_connStr))
                    using (var cmd = new SqlCommand("XoaBacSi", cnn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@MaBS", maBS);
                        cnn.Open();
                        cmd.ExecuteNonQuery();
                    }
                    LoadData();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Không xóa được bác sĩ.\n" + ex.Message,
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
                    var sql = "SELECT MaBS, HoTen, GioiTinh, NgaySinh, SDT, MaKhoa FROM BacSi";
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
    internal class BacSiEditDialog : Form
    {
        public string HoTen => txtHoTen.Text.Trim();
        public string GioiTinh => cboGioiTinh.Text;
        public DateTime? NgaySinh => chkNullNgaySinh.Checked ? (DateTime?)null : dtNgaySinh.Value.Date;
        public string SDT => txtSDT.Text.Trim();
        public int MaKhoa => (int)numMaKhoa.Value;

        TextBox txtHoTen = new TextBox();
        ComboBox cboGioiTinh = new ComboBox();
        DateTimePicker dtNgaySinh = new DateTimePicker() { Format = DateTimePickerFormat.Short };
        CheckBox chkNullNgaySinh = new CheckBox() { Text = "Để trống" };
        TextBox txtSDT = new TextBox();
        NumericUpDown numMaKhoa = new NumericUpDown() { Minimum = 1, Maximum = 999999 };
        Button btnOK = new Button() { Text = "Lưu", DialogResult = DialogResult.OK };
        Button btnCancel = new Button() { Text = "Hủy", DialogResult = DialogResult.Cancel };

        public BacSiEditDialog(string hoTen = "", string gioiTinh = "", DateTime? ngaySinh = null, string sdt = "", int maKhoa = 1)
        {
            Text = string.IsNullOrEmpty(hoTen) ? "Thêm bác sĩ" : "Sửa bác sĩ";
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
            tbl.Controls.Add(new Label() { Text = "SĐT", AutoSize = true }, 0, 3); tbl.Controls.Add(txtSDT, 1, 3);
            tbl.Controls.Add(new Label() { Text = "Mã khoa", AutoSize = true }, 0, 4); tbl.Controls.Add(numMaKhoa, 1, 4);

            var btns = new FlowLayoutPanel() { FlowDirection = FlowDirection.RightToLeft, Dock = DockStyle.Bottom, AutoSize = true };
            btns.Controls.Add(btnOK); btns.Controls.Add(btnCancel);

            Controls.Add(tbl);
            Controls.Add(btns);

            // init values
            txtHoTen.Text = hoTen;
            cboGioiTinh.SelectedItem = string.IsNullOrEmpty(gioiTinh) ? "Nam" : gioiTinh;
            if (ngaySinh.HasValue) dtNgaySinh.Value = ngaySinh.Value; else chkNullNgaySinh.Checked = true;
            txtSDT.Text = sdt;
            numMaKhoa.Value = maKhoa <= 0 ? 1 : maKhoa;

            AcceptButton = btnOK;
            CancelButton = btnCancel;
        }
    }
}
