using CAR_RENTAL.UI;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using CAR_RENTAL.DAL;
using System.Runtime.InteropServices.ComTypes;
using System.Collections;

namespace CAR_RENTAL
{
    public partial class PaymentManagement : Form
    {      // استدعاء كلاس قاعدة البيانات
        DataAccessLayercs db = new DataAccessLayercs();
        public PaymentManagement()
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

        private void btnPaym_Click(object sender, EventArgs e)
        {
            PaymentManagement pay = new PaymentManagement();
            pay.Show();
            this.Hide();

        }

        private void PaymentManagement_Load(object sender, EventArgs e)
        {
            RefreshPaymentList();
            // نجلب فقط أرقام الحجوزات التي لم تكتمل بعد (Active)
            string query = "SELECT BookingID FROM Booking WHERE Status = 'Active'";

            cbBooking.DataSource = db.ExecuteSelect(query);
            cbBooking.DisplayMember = "BookingID";
            cbBooking.ValueMember = "BookingID";

            // تصفير الاختيار في البداية
            cbBooking.SelectedIndex = -1;
        }

    
        public void RefreshPaymentList()
        {
            try
            {
                // عرض البيانات بشكل مرتب
                string query = @"SELECT
                            PaymentID AS [ID],
                            BookingID AS [Booking No],
                            PaymentDate AS [Date],
                            Amount,
                            PaymentMethod AS [Method],
                            RefundAmount AS [Refund]
                         FROM Payment";

                dgvPaymentList.DataSource = db.ExecuteSelect(query);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading payment data: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btn_save_Click(object sender, EventArgs e)
        {
            try
            {
                // التحقق من الحقول الإجبارية
                if (cbBooking.SelectedValue == null || string.IsNullOrEmpty(txtAmount.Text))
                {
                    MessageBox.Show("Please select a Booking ID and enter the Amount.", "Validation Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                int bookingID = Convert.ToInt32(cbBooking.SelectedValue);
             
                string payDate = dtpPaymentDate.Value.ToString("yyyy-MM-dd");
                decimal amount = Convert.ToDecimal(txtAmount.Text);
                string method = comMethod.Text;
                decimal refund = string.IsNullOrEmpty(txtRefund.Text) ? 0 : Convert.ToDecimal(txtRefund.Text);

                string sql = $@"INSERT INTO Payment (BookingID , PaymentDate, Amount, PaymentMethod, RefundAmount)
                        VALUES ({bookingID}, '{payDate}', {amount}, '{method}', {refund})";

                db.ExecuteSelect(sql);

                MessageBox.Show("Payment transaction has been recorded successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                RefreshPaymentList();

            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to process payment: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btn_delete_Click(object sender, EventArgs e)
        {
            if (dgvPaymentList.CurrentRow == null)
            {
                MessageBox.Show("Select a payment to delete.", "Notice", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            DialogResult result = MessageBox.Show("Are you sure you want to delete this payment record?", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                try
                {
                    int payID = Convert.ToInt32(dgvPaymentList.CurrentRow.Cells["ID"].Value);
                    db.ExecuteSelect($"DELETE FROM Payment WHERE PaymentID = {payID}");

                    MessageBox.Show("Record deleted successfully.", "Deleted", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    RefreshPaymentList();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error deleting record: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btn_update_Click(object sender, EventArgs e)
        {
            if (dgvPaymentList.CurrentRow == null) return;

            try
            {
                int payID = Convert.ToInt32(dgvPaymentList.CurrentRow.Cells["ID"].Value);

                decimal amount = Convert.ToDecimal(txtAmount.Text);
                string method = comMethod.Text;
                decimal refund = Convert.ToDecimal(txtRefund.Text);

                string sql = $@"UPDATE Payment SET
                
                        Amount = {amount},
                        PaymentMethod = '{method}',
                        RefundAmount = {refund}
                        WHERE PaymentID = {payID}";

                db.ExecuteSelect(sql);
                MessageBox.Show("Payment record updated successfully.", "Update Done", MessageBoxButtons.OK, MessageBoxIcon.Information);
                RefreshPaymentList();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Update failed: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        private void btn_clear_Click(object sender, EventArgs e)
        {
            if (dgvPaymentList.CurrentRow == null)
            {
                MessageBox.Show("Select a payment to delete.", "Notice", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            DialogResult result = MessageBox.Show("Are you sure you want to delete this payment record?", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                try
                {
                    int payID = Convert.ToInt32(dgvPaymentList.CurrentRow.Cells["ID"].Value);
                    db.ExecuteSelect($"DELETE FROM Payment WHERE PaymentID = {payID}");

                    MessageBox.Show("Record deleted successfully.", "Deleted", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    RefreshPaymentList();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error deleting record: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void dtpPaymentDate_ValueChanged(object sender, EventArgs e)
        {

        }

        private void cbBooking_SelectedIndexChanged(object sender, EventArgs e)
        {
            // نتأكد أن هناك قيمة مختارة في الـ ComboBox
            if (cbBooking.SelectedValue != null)
            {
                try
                {
                    // استعلام لجلب المبلغ الإجمالي من جدول الحجز بناءً على الرقم المختار
                    // ملاحظة: يمكنك إضافة اسم العميل هنا للعرض فقط في Label لو أردتِ
                    string query = $@"SELECT TotalAmount FROM Booking
                             WHERE BookingID = {cbBooking.SelectedValue}";

                    DataTable dt = db.ExecuteSelect(query);

                    if (dt.Rows.Count > 0)
                    {
                        // نضع المبلغ المطلوب في خانة الـ Amount تلقائياً
                        txtAmount.Text = dt.Rows[0]["TotalAmount"].ToString();
                    }
                }
                catch (Exception )
                {
                    // في حال حدوث خطأ (مثل أن القيمة المختارة ليست رقماً بعد)
                }
            }
        }

        private void dgvPaymentList_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            int selectedPaymentID = 0;
            // التأكد أننا ضغطنا على صف فيه بيانات مش العناوين
            if (e.RowIndex >= 0)
            {
                // 1. تحديد الصف المختار
                DataGridViewRow row = dgvPaymentList.Rows[e.RowIndex];

                // 2. تخزين الـ ID التلقائي في المتغير (عشان التعديل والحذف لاحقاً)
                selectedPaymentID = Convert.ToInt32(row.Cells["ID"].Value);

                // 3. توزيع البيانات على الأدوات (تأكدي من مطابقة الأسماء بين القوسين مع كود الـ Select)
                cbBooking.Text = row.Cells["Booking No"].Value.ToString();
                dtpPaymentDate.Value = Convert.ToDateTime(row.Cells["Date"].Value);
                txtAmount.Text = row.Cells["Amount"].Value.ToString();
                comMethod.Text = row.Cells["Method"].Value.ToString();
                txtRefund.Text = row.Cells["Refund"].Value.ToString();

                // كذا بمجرد نقرة واحدة، كل الخانات بتمتلي بيانات!
            }
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            // 1. إذا كان مربع البحث فارغاً، نعيد تحميل كل المدفوعات
            if (string.IsNullOrWhiteSpace(txtSearch.Text))
            {
                // افترض أن لديكِ دالة تحمل كل سجلات الدفع
                RefreshPaymentList();
                return;
            }

            try
            {
                // 2. جملة SQL للبحث في أكثر من حقل (رقم الدفعة، رقم الحجز، طريقة الدفع)
                // ملاحظة: تأكدي من مطابقة أسماء الأعمدة لجدول المدفوعات (Payment) في قاعدة بياناتك
                // استخدمت الأعمدة الشائعة (PaymentID, BookingID, PaymentMethod)
                string query = @"SELECT PaymentID, BookingID, Amount, PaymentDate, PaymentMethod 
                         FROM Payment 
                         WHERE PaymentID LIKE '%" + txtSearch.Text + "%' " +
                                 "OR BookingID LIKE '%" + txtSearch.Text + "%' " +
                                 "OR PaymentMethod LIKE '%" + txtSearch.Text + "%'";

                // 3. تنفيذ الاستعلام وتحديث الجدول (DataGridView) أمامك فوراً
                DataTable dt = db.ExecuteSelect(query);
                dgvPaymentList.DataSource = dt;
            }
            catch (Exception ex)
            {
                // عرض الخطأ في حال حدوث مشكلة تقنية
                MessageBox.Show("Error during payment search: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void pnlMenu_Paint(object sender, PaintEventArgs e)
        {

        }

        private void dgvPaymentList_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void comMethod_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void txtRefund_TextChanged(object sender, EventArgs e)
        {

        }

        private void label11_Click(object sender, EventArgs e)
        {

        }

        private void txtAmount_TextChanged(object sender, EventArgs e)
        {

        }

        private void label10_Click(object sender, EventArgs e)
        {

        }

        private void label9_Click(object sender, EventArgs e)
        {

        }

        private void label8_Click(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void btnCheck_Click(object sender, EventArgs e)
        {
            CheckOut che = new CheckOut();
            che.Show();
            this.Hide();
        }
    }
}
