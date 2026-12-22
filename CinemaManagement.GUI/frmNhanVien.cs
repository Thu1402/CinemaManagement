using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CinemaManagement.CinemaManagement.GUI
{
    public partial class frmNhanVien : Form
    {
        string cnn = @"Data Source=DESKTOP-9V7QK8M\SQLEXPRESS;Initial Catalog=QuanLyRapChieuPhim;Integrated Security=True";
        public frmNhanVien()
        {
            InitializeComponent();
        }

        private void frmNhanVien_Load(object sender, EventArgs e)
        {
            cboChucVu_SelectedIndexChanged();
            LoadRapChieu();
        }
        private void cboChucVu_SelectedIndexChanged()
        {
            //chức vụ quyền
            string selectedValue = cboChucVu.SelectedItem.ToString();
            // Thực hiện các hành động dựa trên giá trị được chọn
            switch (selectedValue)
            {
                case "Quản lý":
                    // Thực hiện hành động cho vai trò Quản lý
                    break;
                case "Nhân viên bán hàng":
                    // Thực hiện hành động cho vai trò Nhân viên bán hàng
                    break;
                default:
                    // Xử lý cho các trường hợp khác nếu cần
                    break;
            }

            //trạng thái làm việc
            string selectedTrangThai = cboTrangThaiNV.SelectedItem.ToString();
            switch (selectedTrangThai)
            {
                case "Đang làm việc":
                    // Thực hiện hành động cho trạng thái Đang làm việc
                    break;
                case "Đã nghỉ việc":
                    // Thực hiện hành động cho trạng thái Đã nghỉ việc
                    break;
                default:
                    // Xử lý cho các trường hợp khác nếu cần
                    break;
            }
            //thiết lập lương
            numLuong.MaximumSize = new Size(10000000, 0); 
        }


        private void LoadRapChieu()
        {
            using (var context = new SqlConnection(cnn))
            {   
                string sql = "SELECT * FROM RapChieux WHERE TrangThai = 1"; // Lọc các rạp đang hoạt động
                SqlDataAdapter adapter = new SqlDataAdapter(sql, context);
                DataTable dataTable = new DataTable();
                adapter.Fill(dataTable);

                cboRapChieu.DataSource = dataTable;
                cboRapChieu.DisplayMember = "TenRap";
                cboRapChieu.ValueMember = "MaRap";
            }
        }
    }
}
