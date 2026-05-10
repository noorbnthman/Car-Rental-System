using CAR_RENTAL.DAL;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CAR_RENTAL.UI
{
    public partial class MainForm : Form
    {
        DataAccessLayercs db = new DataAccessLayercs();
        public MainForm()
        {
            InitializeComponent();
        }
       

        
        
        public void LoadBookings()
        {
            try
            {
              // استعلام يربط جدول الحجز مع الزبائن والسيارات ليظهر الأسماء بدلاً من الأرقام
                string sql = @"SELECT 
                                B.BookingID,
                                C.FullName ,
                                CR.Model AS Car,
                                B.Startdate ,
	                            B.Enddate,
	                            B.Status
                            FROM Booking B
                            JOIN Customers C ON B.CustomerID = C.CustomerID
                            JOIN Car CR ON B.CarID = CR.CarID
                            WHERE B.Status = 'Confirmed'; ";

        // وضع النتائج في الجدول الذي سميناه dgvActive
        dgvActive.DataSource = db.ExecuteSelect(sql);
            }
            catch (Exception ex)
            {
                MessageBox.Show("erroe: " + ex.Message);
            }
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            LoadBookings();
            UpdateDashboardCounters();

        }

        public void UpdateDashboardCounters()
        {
            // حساب السيارات المستأجرة (ستظهر 1 لأن Elantra مستأجرة عندك)
            lblNumRent.Text = db.ExecuteScalar("SELECT COUNT(*) FROM Car WHERE Status = 'Rented'", null).ToString();

            // حساب السيارات المتاحة (ستظهر 2 لأن Camry و S-Class متاحة)
            lblNumAvail.Text = db.ExecuteScalar("SELECT COUNT(*) FROM Car WHERE Status = 'Available'", null).ToString();

            // حساب السيارات في الصيانة (ستظهر 0)
           lblNumMaint.Text = db.ExecuteScalar("SELECT COUNT(*) FROM Car WHERE Status = 'Under Maintenance'", null).ToString();
        }

 

        private void btnDash_Click_1(object sender, EventArgs e)
        {
            MainForm mai = new MainForm();
            mai.Show();
            this.Hide();
        }

        private void btnEmp_Click_1(object sender, EventArgs e)
        {
            EmployeesForm emp = new EmployeesForm();
            emp.Show();
            this.Hide();
        }

        private void btnCars_Click(object sender, EventArgs e)
        {
            cars_management car = new cars_management();
            car.Show();
            this.Hide();
        }

        private void btnCUST_Click(object sender, EventArgs e)
        {
            Customers_Management cus = new Customers_Management();
            cus.Show();
            this.Hide();
        }

        private void btnBook_Click(object sender, EventArgs e)
        {
          Bookings_Management boo = new Bookings_Management();
            boo.Show();
            this.Hide();
        }

        private void btnPaym_Click_1(object sender, EventArgs e)
        {
          PaymentManagement pay = new PaymentManagement();
           pay.Show();
            this.Hide();
        }

        private void btnCheck_Click(object sender, EventArgs e)
        {
            CheckOut che = new CheckOut();
            che.Show();
            this.Hide();
        }
    }
}
