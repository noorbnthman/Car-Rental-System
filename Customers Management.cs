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
    public partial class Customers_Management : Form
    {
        DataAccessLayercs db = new DataAccessLayercs();

        public Customers_Management()
        {
            InitializeComponent();
        }
        public void LoadCustomers()
        {
            // عرض بيانات العملاء في الجدول
            string query = "SELECT CustomerID AS [ID], FullName AS [Name], Address, Phone, Email FROM Customers";
            dg.DataSource = db.ExecuteSelect(query);
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            string query = $@"INSERT INTO Customers (FullName, Address, Phone, Email)
                      VALUES ('{txtFullName.Text}', '{txtAddress.Text}', '{txtPhone.Text}', '{txtEmail.Text}')";

            db.ExecuteScalar(query, null);
            MessageBox.Show("Customer saved successfully! ✅");
            LoadCustomers();
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (dg.SelectedRows.Count > 0)
            {
                string id = dg.SelectedRows[0].Cells[0].Value.ToString();
                string query = $@"UPDATE Customers SET
                          FullName = '{txtFullName.Text}',
                          Address = '{txtAddress.Text}',
                          Phone = '{txtPhone.Text}',
                          Email = '{txtEmail.Text}'
                          WHERE CustomerID = {id}";

                db.ExecuteScalar(query, null);
                MessageBox.Show("Customer updated successfully! 🔄");
                LoadCustomers();
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dg.SelectedRows.Count > 0)
            {
                string id = dg.SelectedRows[0].Cells[0].Value.ToString();

                if (MessageBox.Show("Are you sure?", "Warning", MessageBoxButtons.YesNo) == DialogResult.Yes)
                {
                    try
                    {
                        string query = $"DELETE FROM Customers WHERE CustomerID = {id}";
                        db.ExecuteScalar(query, null);
                        MessageBox.Show("Deleted successfully!");
                        LoadCustomers();
                    }
                    catch (Exception ex)
                    {
                        // إذا كان العميل مرتبطاً بحجز سابق في النظام
                        if (ex.Message.Contains("REFERENCE constraint"))
                        {
                            MessageBox.Show("This customer cannot be deleted because they are linked to another booking!");
                        }
                        else { MessageBox.Show("Error: " + ex.Message); }
                    }
                }
            }
        }

        private void dg_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dg.SelectedRows.Count > 0)
            {
                txtFullName.Text = dg.SelectedRows[0].Cells[1].Value.ToString();
                txtAddress.Text = dg.SelectedRows[0].Cells[2].Value.ToString();
                txtPhone.Text = dg.SelectedRows[0].Cells[3].Value.ToString();
                txtEmail.Text = dg.SelectedRows[0].Cells[4].Value.ToString();
            }
        }

        private void btnDash_Click(object sender, EventArgs e)
        {
            MainForm mai = new MainForm();
            mai.Show();
            this.Hide();
        }

        private void btnEmp_Click(object sender, EventArgs e)
        {
            
            EmployeesForm emp= new EmployeesForm();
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
            PaymentManagement pay= new PaymentManagement();
            pay.Show();
            this.Hide();
        }

        private void Customers_Management_Load(object sender, EventArgs e)
        {
            LoadCustomers();

        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {// افترض أن لديكِ دالة تحمل كل العملاء
         // 1. إذا كان مربع البحث فارغاً، نعيد تحميل قائمة كل العملاء
            if (string.IsNullOrWhiteSpace(txtSearch.Text))
            {
                LoadCustomers();
            return;
        }

           try
               {
        // 2. جملة SQL للبحث في أكثر من حقل (الاسم، الهاتف، الإيميل)
        // ملاحظة: قمنا بتغيير أسماء الأعمدة لتتوافق مع جدول العملاء (Customer)
        string query = @"SELECT CustomerID, FullName, Phone, Email 
                         FROM Customers 
                         WHERE FullName LIKE '%" + txtSearch.Text + "%' " +
                         "OR Phone LIKE '%" + txtSearch.Text + "%' " +
                         "OR Email LIKE '%" + txtSearch.Text + "%'";

        // 3. تنفيذ الاستعلام وتحديث الجدول (DataGridView) أمامك فوراً
        DataTable dt = db.ExecuteSelect(query);
        dg.DataSource = dt;
    }
    catch (Exception ex)
    {
        // عرض الخطأ في حال حدوث مشكلة تقنية
        MessageBox.Show("Error during customer search: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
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
