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
    public partial class EmployeesForm : Form
    {

        DataAccessLayercs db = new DataAccessLayercs();
        public EmployeesForm()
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
        public void LoadEmployees()
        {
            string query = "SELECT EmployeeID AS [ID], EmpName AS [Name], JobTitle AS [Role], Phone AS [Phone], Username AS [User] ,Password AS [Password] FROM Employees";
            dgvEmployee.DataSource = db.ExecuteSelect(query);
        }





        private void EmployeesForm_Load(object sender, EventArgs e)
        {
            LoadEmployees(); // تحميل البيانات

         
        }

        private void dgvEmployee_Click(object sender, EventArgs e)
        {

            // التأكد أن هناك صفاً مختاراً في الجدول
            if (dgvEmployee.SelectedRows.Count > 0)
            {
                // الحصول على الصف المختار حالياً
                DataGridViewRow row = dgvEmployee.SelectedRows[0];

                // تعبئة الخانات بناءً على ترتيب الأعمدة في صورتك
                // Cells[0] هو عمود الـ ID
                txtEmpName.Text = row.Cells[1].Value.ToString();  // Name
                txtJobTitle.Text = row.Cells[2].Value.ToString(); // Role
                txtPhone.Text = row.Cells[3].Value.ToString();    // Phone
                txtUsername.Text = row.Cells[4].Value.ToString(); // User
                txtPassword.Text = row.Cells[5].Value.ToString(); // User
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (txtEmpName.Text == "" || txtUsername.Text == "")
            {
                MessageBox.Show("Please enter the Employee Name and Username!");
                return;
            }

            string query = $@"INSERT INTO Employees (EmpName, JobTitle, Phone, Username, Password) 
                      VALUES ('{txtEmpName.Text}', '{txtJobTitle.Text}', '{txtPhone.Text}', '{txtUsername.Text}', '{txtPassword.Text}')";

            db.ExecuteScalar(query, null);
            MessageBox.Show("Employee added successfully! ✅");
            LoadEmployees();
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (dgvEmployee.SelectedRows.Count > 0)
            {
                // أخذ الـ ID من أول عمود في الصف المختار
                string id = dgvEmployee.SelectedRows[0].Cells[0].Value.ToString();

                // جملة التعديل - تأكدي أن اسم العمود في القاعدة هو ID
                string query = $@"UPDATE Employees SET
                          EmpName = '{txtEmpName.Text}',
                          JobTitle = '{txtJobTitle.Text}',
                          Phone = '{txtPhone.Text}',
                          Username = '{txtUsername.Text}',
                           Password='{txtPassword.Text}'
                          WHERE EmployeeID  = {id}";

                db.ExecuteScalar(query, null);
                MessageBox.Show("Employee updated successfully! 🔄");
                LoadEmployees(); // تحديث الجدول فوراً
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvEmployee.SelectedRows.Count > 0)
            {
                string empId = dgvEmployee.SelectedRows[0].Cells[0].Value.ToString();

                if (MessageBox.Show("Are you sure you want to delete this employee?", "Warning", MessageBoxButtons.YesNo) == DialogResult.Yes)
                {
                    try
                    {
                        // محاولة الحذف المباشر من قاعدة البيانات
                        string query = $"DELETE FROM Employees WHERE EmployeeID = {empId}";
                        db.ExecuteScalar(query, null);

                        MessageBox.Show("Deleted successfully!");
                        LoadEmployees();
                    }
                    catch (Exception ex)
                    {
                        // التحقق إذا كان سبب الخطأ هو الارتباط بجدول آخر (الحجوزات)
                        if (ex.Message.Contains("REFERENCE constraint"))
                        {
                            MessageBox.Show("This employee cannot be deleted because they are linked to another booking!");
                        }
                        else
                        {
                            MessageBox.Show("Error: " + ex.Message);
                        }
                    }
                }
            }
            MessageBox.Show("Please select an employee to delete.");
        }
  

        private void btnClear_Click(object sender, EventArgs e)
        {

            txtEmpName.Clear();
            txtJobTitle.Clear();
            txtPhone.Clear();
            txtUsername.Clear();
            txtPassword.Clear();
        }

        private void btnCUST_Click(object sender, EventArgs e)
        {
                
          Customers_Management    cus = new Customers_Management();
            cus.Show();
            this.Hide();

        }

        private void btnDash_Click_1(object sender, EventArgs e)
        {
            MainForm dash = new MainForm();
                dash.Show();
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

        private void btnCUST_Click_1(object sender, EventArgs e)
        {
        Customers_Management cus = new Customers_Management();
          cus.Show();
            this.Hide();
        }

        private void btnBook_Click(object sender, EventArgs e)
        {
         Bookings_Management boo= new Bookings_Management();
           boo.Show();
            this.Hide();
        }

        private void btnPaym_Click(object sender, EventArgs e)
        {
       PaymentManagement pay = new PaymentManagement();
          pay.Show();
            this.Hide();
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            // 1. إذا كان مربع البحث فارغاً، نعيد تحميل قائمة كل الموظفين
            if (string.IsNullOrWhiteSpace(txtSearch.Text))
            {
                // افترض أن لديكِ دالة تحمل كل الموظفين
                LoadEmployees();
                return;
            }

            try
            {
                // 2. جملة SQL للبحث في أكثر من حقل (اسم الموظف، الوظيفة، الهاتف)
                // ملاحظة: تأكدي من مطابقة أسماء الأعمدة لجدول Employee في قاعدة بياناتك
                string query = @"SELECT EmployeeID, EmpName, JobTitle, Phone 
                         FROM Employees 
                         WHERE EmpName LIKE '%" + txtSearch.Text + "%' " +
                                 "OR JobTitle LIKE '%" + txtSearch.Text + "%' " +
                                 "OR Phone LIKE '%" + txtSearch.Text + "%'";

                // 3. تنفيذ الاستعلام وتحديث الجدول (DataGridView) أمامك فوراً
                DataTable dt = db.ExecuteSelect(query);
                dgvEmployee.DataSource = dt;
            }
            catch (Exception ex)
            {
                // عرض الخطأ في حال حدوث مشكلة تقنية
                MessageBox.Show("Error during employee search: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCheck_Click(object sender, EventArgs e)
        {
            CheckOut che = new CheckOut();
            che.Show();
            this.Hide();
        }

        private void txtPhone_KeyPress(object sender, KeyPressEventArgs e)
        {
            // السماح فقط بالأرقام ومفتاح المسح (Backspace)
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true; // منع كتابة الحرف

                // إظهار رسالة تنبيه بالإنجليزية
                MessageBox.Show("Sorry, only numbers are allowed in the phone field", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

      
    }
}

