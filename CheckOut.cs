using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CAR_RENTAL.DAL;

using System.Windows.Forms;
using System.Data.SqlClient;
using System.Collections;

namespace CAR_RENTAL.UI
{
    public partial class CheckOut : Form
    {
        DataAccessLayercs db = new DataAccessLayercs();
        public CheckOut()
        {
            InitializeComponent();
        }

        private void CheckOut_Load(object sender, EventArgs e)
        {


            FillBookingCombo();

     
        }

        private void FillBookingCombo()
        {
            try
            {
                // إضافة الفاصلة المفقودة التي كانت تسبب خطأ في الاستعلام
                string query = "SELECT BookingID , CarID FROM Booking WHERE Status = 'Active' AND BookingID IN (SELECT BookingID FROM payment)";
                DataTable dt = db.ExecuteSelect(query);

                if (dt != null && dt.Rows.Count > 0)
                {
                    // الترتيب الصحيح: حددي الأعمدة أولاً ثم مصدر البيانات
                    cbbookingID.DisplayMember = "BookingID";
                    cbbookingID.ValueMember = "CarID";
                    cbbookingID.DataSource = dt;

                    cbbookingID.SelectedIndex = -1;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error filling Booking list: " + ex.Message);
            }
        }


        // حدث عند الضغط على أي خلية في الجدول لسحب البيانات للأدوات

        private void dgvBookings_CellClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void btnConfirm_Click(object sender, EventArgs e)
        {

            // 1. التأكد من اختيار رقم حجز
            if (cbbookingID.SelectedIndex == -1)
            {
                MessageBox.Show("الرجاء اختيار رقم الحجز أولاً");
                return;
            }

            using (SqlConnection conn = db.GetConnection())
            {
                if (conn.State == ConnectionState.Closed) conn.Open();
                SqlTransaction transaction = conn.BeginTransaction();

                try
                {
                    // 2. تحديث جدول الحجز (الخصم، الغرامة، التاريخ، الحالة)
                    string updateBooking = @"UPDATE Booking
                                   SET ActualReturnDate = @ReturnDate,
                                       ExtraCharges = @Extra,
                                       Discount = @Disc,
                                       Status = 'Completed'
                                   WHERE BookingID = @BID";

                    SqlCommand cmd1 = new SqlCommand(updateBooking, conn, transaction);
                    cmd1.Parameters.AddWithValue("@ReturnDate", dtpActulReturnDate.Value);

                    // التأكد من إرسال أرقام حتى لو كانت الخانات فارغة
                    decimal extra = 0;
                    decimal.TryParse(txtExtra.Text, out extra);
                    cmd1.Parameters.AddWithValue("@Extra", extra);

                    decimal disc = 0;
                    decimal.TryParse(txtDiscount.Text, out disc);
                    cmd1.Parameters.AddWithValue("@Disc", disc);

                    cmd1.Parameters.AddWithValue("@BID", cbbookingID.Text);
                    cmd1.ExecuteNonQuery();

                    // 3. تحديث حالة السيارة لتصبح متاحة Available
                    string carId = cbbookingID.SelectedValue.ToString();
                    string updateCar = "UPDATE Car SET Status = 'Available' WHERE CarID = @CID";
                    SqlCommand cmd2 = new SqlCommand(updateCar, conn, transaction);
                    cmd2.Parameters.AddWithValue("@CID", carId);
                    cmd2.ExecuteNonQuery();

                    transaction.Commit();
                    MessageBox.Show("تمت التسوية بنجاح وتغيير حالة السيارة لمتاحة!");

                    // تحديث القائمة لمسح الحجز المكتمل
                    FillBookingCombo();
                    txtExtra.Clear();
                    txtDiscount.Clear();
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    MessageBox.Show("حدث خطأ أثناء الحفظ: " + ex.Message);
                }
            }




        }


        private void CalculateAndDisplay()
        {
            if (cbbookingID.SelectedIndex == -1) return;
            try
            {
                string bID = cbbookingID.Text;
                // جلب البيانات الأساسية للحساب
                DataTable dt = db.ExecuteSelect("SELECT  Enddate,  Totalamount FROM Booking WHERE BookingID = '" + bID + "'");
                if (dt.Rows.Count > 0)
                {
                    DateTime expected = Convert.ToDateTime(dt.Rows[0]["Enddate"]);
                    decimal price = Convert.ToDecimal(dt.Rows[0]["Totalamount"]);
                    DateTime actual = dtpActulReturnDate.Value.Date;

                    int days = (actual - expected).Days;
                    if (days > 0)
                    { // تأخير
                        txtExtra.Text = (days * 50).ToString(); // غرامة 50 لليوم
                        txtDiscount.Text = "0";
                    }
                    else if (days < 0)
                    { // تبكير
                        txtDiscount.Text = (price * 0.10m).ToString(); // خصم 10%
                        txtExtra.Text = "0";
                    }
                    else
                    {
                        txtExtra.Text = "0"; txtDiscount.Text = "0";
                    }
                }
            }
            catch { }
        }

            private void cbbookingID_SelectedIndexChanged(object sender, EventArgs e)
        {
            CalculateAndDisplay();
        }

        private void dtpActulReturnDate_ValueChanged(object sender, EventArgs e)
        {
            CalculateAndDisplay();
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

        private void btnCars_Click_1(object sender, EventArgs e)
        {
            cars_management car = new cars_management();
            car.Show();
            this.Hide();
        }

        private void btnCUST_Click_1(object sender, EventArgs e)
        {

        
            Customers_Management cm = new Customers_Management();
            cm.Show();
            this.Hide();
        }

        private void btnBook_Click_1(object sender, EventArgs e)
        {

            Bookings_Management bm = new Bookings_Management();
            bm.Show();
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

        private void dgvBookings_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }



}


