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
using TheArtOfDevHtmlRenderer.Adapters.Entities;

namespace CAR_RENTAL.UI
{   

  
    public partial class cars_management : Form
    {
    
     DataAccessLayercs db = new DataAccessLayercs();
        public cars_management()
        {
            InitializeComponent();
        }

        private void cars_management_Load(object sender, EventArgs e)
        {
            RefreshCarList();
            FillCarComboBoxes();
        }
        // --- [ 1. دالة عرض البيانات - READ ] ---
        public void RefreshCarList()
        {
            try
            {
                // استعلام SQL احترافي يربط الجداول لجلب الأسماء بدل الأرقام
                // We use INNER JOIN to show Brand Name and Color Name instead of IDs
                string query = @"SELECT
                            C.CarID AS [ID],
                            C.Model,
                            C.Year,
                            C.DailyPrice AS [DailyPrice],
                            C.Platenumber AS [Plate No],
                            C.Status,
                            B.BrandName AS [Brand],
                            Col.ColorName AS [Color]
                         FROM Car C 
                         INNER JOIN Brand B ON C.Brand_ID = B.Brand_ID
                         INNER JOIN Color Col ON C.Color_ID = Col.Color_ID";

                // تنفيذ الاستعلام وجلب البيانات في DataTable
                DataTable dt = db.ExecuteSelect(query);

                // عرض البيانات في الجدول الموجود في الصورة (DataGridView)
                dgvCarList.DataSource = dt;

                // تحسين مظهر الجدول (اختياري)
                dgvCarList.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error while loading car list: " + ex.Message, "Data Load Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnEmp_Click(object sender, EventArgs e)
        {
         EmployeesForm emp = new EmployeesForm();
            emp.Show();
            this.Hide();

        }

        private void btnDash_Click(object sender, EventArgs e)
        {
            MainForm mai = new MainForm();
            mai.Show();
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

        private void btn_Save_Click(object sender, EventArgs e)
        { 
            
            // 1. التحقق من أن الحقول ليست فارغة (Validation) لتقوية الكود
            if (string.IsNullOrEmpty(txtModel.Text) || string.IsNullOrEmpty(txtplate.Text) || string.IsNullOrEmpty(txtDailyPrice.Text))
            {
                MessageBox.Show("Please fill in all mandatory fields before saving.", "Missing Information", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                // 2. سحب البيانات من الأدوات الموجودة في الصورة
                string model = txtModel.Text;
                int year = Convert.ToInt32(txtYear.Text);
                decimal price = Convert.ToDecimal(txtDailyPrice.Text);
                string plate = txtplate.Text;
                string status =com_Status.Text; // ComboBox

                // استخدام SelectedValue لأننا نربط مع جداول خارجية (Brand & Color)
                int brandId = Convert.ToInt32(com_Brand.SelectedValue);
                int colorId = Convert.ToInt32(comColor.SelectedValue);

                // 3. نص الاستعلام (SQL Query) مطابق تماماً لأسماء الأعمدة التي اتفقنا عليها
                string query = $"INSERT INTO Car (Model, Year, DailyPrice, Platenumber, Status, Color_ID, Brand_ID) " +
                               $"VALUES ('{model}', {year}, {price}, '{plate}', '{status}', {colorId}, {brandId})";

                // 4. تنفيذ الكود عبر كلاس قاعدة البيانات الخاص بكِ
                db.ExecuteSelect(query);

                // 5. رسالة النجاح بالإنجليزية
                MessageBox.Show("Vehicle details have been saved successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // تحديث الجدول وتنظيف الحقول
                RefreshCarList();
                ClearFields();
            }
            catch (Exception ex)
            {
                // رسالة الخطأ بالإنجليزية في حال حدوث مشكلة
                MessageBox.Show("An error occurred while saving the record: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btn_Update_Click(object sender, EventArgs e)
        {
           
        }

        private void  btn_Delete_Click(object sender, EventArgs e)
        {
        }

        private void ClearFields()
        {
            
        }

        private void btn_Clear_Click(object sender, EventArgs e)
        {
            txtModel.Clear();
            txtYear.Clear();
            txtDailyPrice.Clear();
            txtplate.Clear();
            com_Status.SelectedIndex = -1;
            com_Brand.SelectedIndex = -1;
            comColor.SelectedIndex = -1;

            MessageBox.Show("All input fields have been cleared.", "Form Reset", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }



        private void FillCarComboBoxes()
        {
            try
            {
                // 1. نجيب بيانات الماركات من جدول Brand
                string queryBrand = "SELECT Brand_ID, BrandName FROM Brand";
                DataTable dtBrand = db.ExecuteSelect(queryBrand);

                com_Brand.DataSource = dtBrand;
                com_Brand.DisplayMember = "BrandName"; // الاسم اللي بيشوفه المستخدم (Toyota مثلاً)
                com_Brand.ValueMember = "Brand_ID";     // الرقم اللي بيتحفظ في قاعدة البيانات

                // 2. نجيب بيانات الألوان من جدول Color
                string queryColor = "SELECT Color_ID, ColorName FROM Color";
                DataTable dtColor = db.ExecuteSelect(queryColor);

                comColor.DataSource = dtColor;
                comColor.DisplayMember = "ColorName"; // مثل (Red)
                comColor.ValueMember = "Color_ID";

                // عشان الكومبو بوكس يبدأ فاضي وما يختار شيء تلقائياً
                com_Brand.SelectedIndex = -1;
                comColor.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error filling lists: " + ex.Message);
            }
        }

        private void btn_Update_Click_1(object sender, EventArgs e)
        { // التأكد من اختيار سيارة أولاً
            if (dgvCarList.CurrentRow == null)
            {
                MessageBox.Show("Please select a car from the list to update.", "Selection Required", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return;
            }

            try
            {
                // الحصول على ID السيارة المختارة من الجدول
                int carID = Convert.ToInt32(dgvCarList.CurrentRow.Cells[0].Value);
                string model = txtModel.Text;
                int year = Convert.ToInt32(txtYear.Text);
                decimal price = Convert.ToDecimal(txtDailyPrice.Text);
                string plate = txtplate.Text;
                string status = com_Status.Text;
                int brandId = Convert.ToInt32(com_Brand.SelectedValue);
                int colorId = Convert.ToInt32(comColor.SelectedValue);

                // جملة التحديث
                string query = $@"UPDATE Car SET
                            Model = '{model}',
                            Year = {year},
                           DailyPrice= {price},
                            Platenumber = '{plate}',
                            Status = '{status}',
                            Brand_ID = {brandId},
                            Color_ID = {colorId}
                          WHERE CarID = {carID}";

                db.ExecuteSelect(query);

                // رسالة نجاح
                MessageBox.Show("Vehicle information has been updated successfully!", "Update Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                RefreshCarList(); // لتحديث البيانات في الجدول فوراً
            }
            catch (Exception ex)
            {
                MessageBox.Show("Update failed: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        private void btn_Delete_Click_1(object sender, EventArgs e)
        {
            // التأكد من اختيار سجل للحذف
            if (dgvCarList.CurrentRow == null)
            {
                MessageBox.Show("Please select a record to delete.", "Selection Required", MessageBoxButtons.OK, MessageBoxIcon.Hand);
                return;
            }

            // رسالة تأكيد قبل الحذف (Confirmation Message)
            DialogResult confirm = MessageBox.Show("Are you sure you want to delete this vehicle permanently?", "Confirm Delete", MessageBoxButtons.OKCancel, MessageBoxIcon.Warning);

            if (confirm == DialogResult.OK)
            {
                try
                {
                    int carID = Convert.ToInt32(dgvCarList.CurrentRow.Cells[0].Value);
                    string query = $"DELETE FROM Car WHERE CarID = {carID}";

                    db.ExecuteSelect(query);

                    MessageBox.Show("The vehicle record has been deleted successfully.", "Record Removed", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    RefreshCarList();

                }
                catch (Exception)
                {
                    MessageBox.Show("Delete operation failed. The car might be linked to a booking.", "Database Constraint", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void dgvCarList_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            // التأكد أن النقرة تمت على صف يحتوي بيانات وليس على العناوين
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvCarList.Rows[e.RowIndex];

                // نقل البيانات من خلايا الجدول إلى الأدوات على اليمين
                // ملاحظة: رقم الخلية [0] هو العمود الأول، [1] الثاني، وهكذا
              // معرفssss
                txtModel.Text = row.Cells[1].Value.ToString();    // موديل السيارة
                txtYear.Text = row.Cells[2].Value.ToString();     // السنة
                txtDailyPrice.Text = row.Cells[3].Value.ToString();    // السعر اليومي
               txtplate .Text= row.Cells[4].Value.ToString();    // رقم اللوحة

                // بالنسبة للكومبو بوكس (الحالة)
           
                
               com_Status.Text = row.Cells[5].Value.ToString();    // الحالة

                com_Brand.Text = row.Cells[6].Value.ToString();    // الحالة

              comColor.Text = row.Cells[7].Value.ToString();    // الحالة

            }
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            // 1. إذا كان مربع البحث فارغاً، نعيد تحميل كل السيارات
            if (string.IsNullOrWhiteSpace(txtSearch.Text))
            {
                // افترض أن لديكِ دالة تحمل كل السيارات
                RefreshCarList();
                return;
            }

            try
            {
                // 2. جملة SQL للبحث في أكثر من حقل (الماركة، الموديل، رقم اللوحة)
                // ملاحظة: قمنا بتغيير أسماء الأعمدة لتتوافق مع جدول السيارات (Car)
                string query = @"SELECT CarID, Brand_ID, Model, Year, Platenumber, Status 
                         FROM Car 
                         WHERE Brand_ID LIKE '%" + txtSearch.Text + "%' " +
                                 "OR Model LIKE '%" + txtSearch.Text + "%' " +
                                 "OR Platenumber LIKE '%" + txtSearch.Text + "%'";

                // 3. تنفيذ الاستعلام وتحديث الجدول (DataGridView) أمامك فوراً
                DataTable dt = db.ExecuteSelect(query);
                dgvCarList.DataSource = dt;
            }
            catch (Exception ex)
            {
                // عرض الخطأ في حال حدوث مشكلة تقنية
                MessageBox.Show("Error during car search: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCheck_Click(object sender, EventArgs e)
        {
            CheckOut che = new CheckOut();
            che.Show();
            this.Hide();
        }

        private void cars_management_TextChanged(object sender, EventArgs e)
        {
            
        }
    }












        

        

      
    
    
}
