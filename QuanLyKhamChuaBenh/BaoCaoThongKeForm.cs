using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace QuanLyKhamChuaBenh
{
    public partial class BaoCaoThongKeForm : Form
    {
        private readonly string _connStr = ConfigurationManager.ConnectionStrings["DefaultConnection"].ConnectionString;

        public BaoCaoThongKeForm() { InitializeComponent(); }

        private void BaoCaoThongKeForm_Load(object sender, EventArgs e)
        {
            // mặc định khoảng thời gian = đầu năm -> hôm nay
            dtFrom.Value = new DateTime(DateTime.Today.Year, 1, 1);
            dtTo.Value = DateTime.Today;
            RefreshAll();
        }

        private void btnRefresh_Click(object sender, EventArgs e) => RefreshAll();

        private void RefreshAll()
        {
            var from = dtFrom.Value.Date;
            var to = dtTo.Value.Date;

            LoadDoanhThu(from, to);
            LoadLuotKham(from, to);
            LoadBenhPhoBien(from, to);
        }

        private void LoadDoanhThu(DateTime from, DateTime to)
        {
            string sql = @"
                SELECT FORMAT(NgayLap, 'yyyy-MM') AS Thang,
                       SUM(COALESCE(TongTien,0)) AS DoanhThu
                FROM HoaDon
                WHERE NgayLap >= @from AND NgayLap <= @to
                GROUP BY FORMAT(NgayLap, 'yyyy-MM')
                ORDER BY Thang";
            FillGridAndChart(sql, gridDoanhThu, chartDoanhThu, "Thang", "DoanhThu", from, to, "Doanh thu theo tháng", "VNĐ");
        }

        private void LoadLuotKham(DateTime from, DateTime to)
        {
            string sql = @"
                SELECT FORMAT(NgayKham, 'yyyy-MM') AS Thang,
                       COUNT(*) AS LuotKham
                FROM HoSoKham
                WHERE NgayKham >= @from AND NgayKham <= @to
                GROUP BY FORMAT(NgayKham, 'yyyy-MM')
                ORDER BY Thang";
            FillGridAndChart(sql, gridLuotKham, chartLuotKham, "Thang", "LuotKham", from, to, "Lượt khám theo tháng", "Lượt");
        }

        private void LoadBenhPhoBien(DateTime from, DateTime to)
        {
            // Ưu tiên cột MaBenh, nếu rỗng dùng ChanDoan
            string sql = @"
                SELECT TOP 10 
                       ISNULL(CAST(MaBenh AS NVARCHAR(20)), N'Chẩn đoán khác') AS Benh,
                       COUNT(*) AS SoCa
                FROM HoSoKham
                WHERE NgayKham >= @from AND NgayKham <= @to
                GROUP BY ISNULL(CAST(MaBenh AS NVARCHAR(20)), N'Chẩn đoán khác')
                ORDER BY SoCa DESC";
            FillGridAndChart(sql, gridBenhPhoBien, chartBenhPhoBien, "Benh", "SoCa", from, to, "Bệnh/Chẩn đoán phổ biến (Top 10)", "Ca");
        }

        private void FillGridAndChart(
            string sql, DataGridView grid, Chart chart,
            string xField, string yField,
            DateTime from, DateTime to,
            string chartTitle, string yTitle)
        {
            try
            {
                using var cnn = new SqlConnection(_connStr);
                using var da = new SqlDataAdapter(sql, cnn);
                da.SelectCommand.Parameters.AddWithValue("@from", from);
                da.SelectCommand.Parameters.AddWithValue("@to", to);
                var dt = new DataTable(); da.Fill(dt);

                // grid
                grid.AutoGenerateColumns = true;
                grid.DataSource = dt;

                // chart
                chart.Series.Clear();
                chart.ChartAreas.Clear();
                chart.Titles.Clear();
                var area = new ChartArea();
                area.AxisX.Interval = 1;
                area.AxisX.MajorGrid.Enabled = false;
                area.AxisY.MajorGrid.LineDashStyle = ChartDashStyle.Dot;
                area.AxisY.Title = yTitle;
                chart.ChartAreas.Add(area);

                var s = new Series { ChartType = SeriesChartType.Column, IsValueShownAsLabel = true };
                s.XValueMember = xField;
                s.YValueMembers = yField;
                chart.Series.Add(s);
                chart.Titles.Add(chartTitle);
                chart.DataSource = dt;
                chart.DataBind();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải dữ liệu thống kê:\n" + ex.Message);
            }
        }
    }
}
