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
    public partial class Bookings_Management : Form
    {

        DataAccessLayercs db = new DataAccessLayercs();
        public Bookings_Management()
        {
            InitializeComponent();
        }



        private void btnDash_Click(object sender, EventArgs e)
        {
            MainForm mai = new MainForm();
            mai.Show();
            this.Hide();
        }

        private void btnEmp_Click(object sender, EventArgs e)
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
            Customers_Management cm = new Customers_Management();
            cm.Show();
            this.Hide();
        }

        private void btnBook_Click(object sender, EventArgs e)
        {
            Bookings_Management bm = new Bookings_Management();
            bm.Show();
            this.Hide();
        }

        private void btnPaym_Click(object sender, EventArgs e)
        {
            PaymentManagement pay = new PaymentManagement();
            pay.Show();
            this.Hide();
        }

        // دالة لتحديث جدول البيانات (DataGridView)
        public void RefreshBookingList()
        {
            try
            {
                string query = @"SELECT
                            B.BookingID AS [ID],
                            Cust.FullName AS [Customer],
                            C.Model AS [Car],
                            E.EmpName AS [Employee],
                            B.Startdate, B.Enddate, B.Totalamount, B.Status
                         FROM Booking B
                         INNER JOIN Customers Cust ON B.CustomerID = Cust.CustomerID
                         INNER JOIN Car C ON B.CarID = C.CarID
                         INNER JOIN Employees E ON B.EmployeeID = E.EmployeeID";

                dgv_BookingList.DataSource = db.ExecuteSelect(query);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading data: " + ex.Message, "System Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Bookings_Management_Load(object sender, EventArgs e)
        {
            RefreshBookingList();
            try
            {
                // 1. تعبئة قائمة العملاء
                // نجلب الاسم والـ ID من جدول العملاء
                DataTable dtCust = db.ExecuteSelect("SELECT CustomerID, FullName FROM Customers");
                cbCustomer.DataSource = dtCust;
                cbCustomer.DisplayMember = "FullName"; // النص الظاهر للموظف
                cbCustomer.ValueMember = "CustomerID";     // القيمة المخفية (الرقم) التي سنخزنها

                // 2. تعبئة قائمة السيارات
                // نجلب فقط السيارات التي حالتها 'Available' (متاحة) لكي لا نحجز سيارة محجوزة أصلاً
                DataTable dtCars = db.ExecuteSelect("SELECT CarID, Model FROM Car WHERE Status = 'Available'");
                cbCar.DataSource = dtCars;
                cbCar.DisplayMember = "Model"; // النص الظاهر (موديل السيارة)
                cbCar.ValueMember = "CarID";   // القيمة المخفية (رقم السيارة)

                // 3. تعبئة قائمة الموظفين
                DataTable dtEmp = db.ExecuteSelect("SELECT EmployeeID, EmpName FROM Employees");
                cbEmployee.DataSource = dtEmp;
                cbEmployee.DisplayMember = "EmpName"; // اسم الموظف
                cbEmployee.ValueMember = "EmployeeID";     // رقم الموظف

                // جعل الاختيارات فارغة عند بداية تشغيل الشاشة لضمان اختيار الموظف يدوياً
                cbCustomer.SelectedIndex = -1;
                cbCar.SelectedIndex = -1;
                cbEmployee.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                // رسالة بالإنجليزية في حال حدث خطأ أثناء جلب البيانات من القاعدة
                MessageBox.Show("Error loading data: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btn_Save_Click(object sender, EventArgs e)
        {// Data Validation
         // التأكد أولاً أن الموظف قام باختيار كافة البيانات المطلوبة قبل الحفظ
            if (cbCustomer.SelectedIndex == -1 || cbCar.SelectedIndex == -1 || cbEmployee.SelectedIndex == -1)
            {
                MessageBox.Show("Please select Customer, Car, and Employee.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            try
            {
                int custID = Convert.ToInt32(cbCustomer.SelectedValue);
                int carID = Convert.ToInt32(cbCar.SelectedValue);
                int empID = Convert.ToInt32(cbEmployee.SelectedValue);
                string start = dtpStart.Value.ToString("yyyy-MM-dd");
                string end = dtpEnd.Value.ToString("yyyy-MM-dd");
                decimal total = Convert.ToDecimal(txtTotal.Text);
                string status = comStatus.Text;
             

                string sql = $@"INSERT INTO Booking (CustomerID, CarID, EmployeeID, Startdate, Enddate, Totalamount, Status)
                        VALUES ({custID}, {carID}, {empID}, '{start}', '{end}', {total}, '{status}')";
                db.ExecuteSelect(sql);
                // 1. تنفيذ كود إضافة الحجز (كودك الحالي)
                // ... (كود Insert الخاص بك) ...

                // 2. كود تحديث حالة السيارة لتصبح "Rented" أو "Busy"
                if (cbCar.SelectedValue != null)
                {
                    string selectedCar = cbCar.SelectedValue.ToString();
                    string updateQuery = "UPDATE Car SET Status = 'Rented' WHERE CarID = '" + selectedCar + "'";
                    db.ExecuteSelect(updateQuery); // استخدام دالة التنفيذ الموجودة في كلاس db الخاص بكِ
                }
             
                MessageBox.Show("New booking has been created successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                RefreshBookingList();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to save booking: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            
        }

        private void btn_Delete_Click(object sender, EventArgs e)
        {
            if (dgv_BookingList.CurrentRow == null)
            {
                MessageBox.Show("Please select a booking to delete.", "Selection", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult result = MessageBox.Show("Are you sure you want to cancel and delete this booking?", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                try
                {
                    int bookingID = Convert.ToInt32(dgv_BookingList.CurrentRow.Cells["ID"].Value);
                    string sql = $"DELETE FROM Booking WHERE BookingID = {bookingID}";

                    db.ExecuteSelect(sql);
                    MessageBox.Show("Booking has been deleted.", "Done", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    RefreshBookingList();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error deleting: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btn_Update_Click(object sender, EventArgs e)
        {


            if (dgv_BookingList.CurrentRow == null) return;

            try
            {
                int bookingID = Convert.ToInt32(dgv_BookingList.CurrentRow.Cells["ID"].Value);
                string status = comStatus.Text;
                decimal total = Convert.ToDecimal(txtTotal.Text);
        

                string sql = $@"UPDATE Booking SET
                        Status = '{status}'
                      
                 WHERE BookingID = {bookingID}";

                db.ExecuteSelect(sql);
                MessageBox.Show("Booking record has been updated!", "Update Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                RefreshBookingList();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Update failed: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        private void btn_Clear_Click(object sender, EventArgs e)
        {
            cbCustomer.SelectedIndex = -1;
            cbCar.SelectedIndex = -1;
            cbEmployee.SelectedIndex = -1;
            txtTotal.Clear();

            
            MessageBox.Show("Form fields cleared.", "Ready", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void dtpEnd_ValueChanged(object sender, EventArgs e)
        {
            // 1. التأكد أن الموظف اختار سيارة أولاً عشان نعرف سعرها
            if (cbCar.SelectedValue != null)
            {
                try
                {
                    // 2. حساب عدد الأيام (تاريخ النهاية - تاريخ البداية)
                    // .Date تستخدم لضمان حساب الأيام فقط بدون الساعات
                    int days = (dtpEnd.Value.Date - dtpStart.Value.Date).Days;

                    // إذا اختار نفس اليوم أو تاريخ سابق، نعتبرها يوم واحد كحد أدنى
                    if (days <= 0) days = 1;

                    // 3. جلب سعر السيارة المختار ID حقها من قاعدة البيانات
                    int selectedCarID = Convert.ToInt32(cbCar.SelectedValue);
                    DataTable dt = db.ExecuteSelect($"SELECT DailyPrice FROM Car WHERE CarID = {selectedCarID}");

                    if (dt.Rows.Count > 0)
                    {
                        // 4. تحويل السعر المجلوب من القاعدة إلى رقم عشري
                        decimal dailyPrice = Convert.ToDecimal(dt.Rows[0]["DailyPrice"]);

                        // 5. عملية الضرب (الأيام × السعر)
                        decimal total = days * dailyPrice;

                        // 6. عرض الناتج النهائي في التكست بوكس الخاص بالمبلغ
                        txtTotal.Text = total.ToString();
                    }
                }
                catch (Exception ex)
                {
                    // رسالة بالإنجليزية في حال حدث خطأ تقني
                    MessageBox.Show("Calculation Error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
        }

        private void AutoCalculate()
        {
            try
            {
                // 1. حساب الفرق بين تاريخ النهاية وتاريخ البداية
                // استعملت الأسماء الظاهرة في الصورة (EndDate و Start Date)
                DateTime start = dtpStart.Value.Date;
                DateTime end = dtpEnd.Value.Date;

                TimeSpan difference = end - start;
                int days = difference.Days;

                // إذا كان الحجز يبدأ وينتهي في نفس اليوم، نعتبره يوماً واحداً
                if (days <= 0) days = 1;

                // 2. تحديد سعر اليوم (يمكنك تغييره حسب الحاجة)
                decimal dailyPrice = 100;

                // 3. المجموع الكلي
                decimal total = days * dailyPrice;

                // 4. وضع الناتج في خانة المجموع النهائي (Totalamount)
                txtTotal.Text = total.ToString("N0"); // N0 لظهور الرقم بشكل مرتب
            }
            catch
            {
                // نتجاهل الخطأ أثناء الكتابة لضمان عدم توقف البرنامج
            }
        }

        private void dtpActulReturnDate_ValueChanged(object sender, EventArgs e)
        {

        }

        private void btnCheck_Click(object sender, EventArgs e)
        {
         CheckOut che = new CheckOut();
            che.Show();
            this.Hide();
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            // 1. إذا كان مربع البحث فارغاً، نعيد تحميل القائمة كاملة
            if (string.IsNullOrWhiteSpace(txtSearch.Text))
            {
                // افترض أن لديكِ دالة تحمل كل الحجوزات

                RefreshBookingList();
                return;
            }

            try
            {
                // 2. جملة SQL للبحث الذكي في أكثر من حقل (رقم الحجز، اسم العميل، حالة الحجز)
                // ملاحظة: نستخدم JOIN لجلب اسم العميل من جدول Customers
                string query = @"SELECT b.BookingID, c.FullName, b.CarID, b.Startdate, b.Enddate, b.Totalamount, b.Status 
                         FROM Booking b
                         JOIN Customers c ON b.CustomerID = c.CustomerID
                         WHERE b.BookingID LIKE '%" + txtSearch.Text + "%' " +
                                 "OR c.FullName LIKE '%" + txtSearch.Text + "%' " +
                                 "OR b.Status LIKE '%" + txtSearch.Text + "%'";

                // 3. تنفيذ الاستعلام وتحديث الجدول (DataGridView) أمامك فوراً
                DataTable dt = db.ExecuteSelect(query);
                dgv_BookingList.DataSource = dt;
            }
            catch (Exception ex)
            {
                // عرض الخطأ في حال حدوث مشكلة تقنية
                MessageBox.Show("Error during search: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgv_BookingList_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            // التأكد أن النقرة تمت على صف يحتوي بيانات وليس على العناوين
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgv_BookingList.Rows[e.RowIndex];

                // نقل البيانات من خلايا الجدول إلى الأدوات على اليمين
                // ملاحظة: رقم الخلية [0] هو العمود الأول، [1] الثاني، وهكذا
                // معرفssss
                cbCustomer.Text = row.Cells[1].Value.ToString();    
                cbCar.Text = row.Cells[2].Value.ToString();     
                cbEmployee.Text = row.Cells[3].Value.ToString(); 
               dtpStart.Text = row.Cells[4].Value.ToString();   

                


                dtpEnd.Text = row.Cells[5].Value.ToString();   

               txtTotal.Text = row.Cells[6].Value.ToString();    

                comStatus.Text = row.Cells[7].Value.ToString();    // الحالة

            }
        }
    }
}


   

    




