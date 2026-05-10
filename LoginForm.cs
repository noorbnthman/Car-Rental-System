using CAR_RENTAL.BLL;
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
    public partial class LoginForm : Form
    {
        public LoginForm  ()
        {
            InitializeComponent();




        }
        //عندما يمر الماوس تختفي اسم المستخدم وعدما يكون بعيد يظهر
        private void txtUsername_MouseEnter(object sender, EventArgs e)
        {
            lalUsername.Visible = false;

        }

        private void txtUsername_MouseLeave(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtUsername.Text))
            {
                lalUsername.Visible = true;

            }



        }



        //عندما يمر الماوس تختفي كلمة السر وعندما يكون بعيد يظهر
        private void txtPassword_MouseEnter_1(object sender, EventArgs e)
        {
            lalPassword.Visible = false;
            txtPassword.PasswordChar = '●';
        }

        private void txtPassword_MouseLeave_1(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtPassword.Text))
            {
                lalPassword.Visible = true;
                txtPassword.PasswordChar = '\0';
            }



        }
        //إظهار وإخفاه كلمة السر

        private void picLock_Click_1(object sender, EventArgs e)
        {
            if (txtPassword.PasswordChar == '●')
            {
                txtPassword.PasswordChar = '\0';

            }
        }

        private void bntLogin_Click(object sender, EventArgs e)
        {


            // لاستدعاء طبقة العمليات


            LoginBLL loginLogic = new LoginBLL();

            // استدعاء دالة التحقق من طبقة الـ BLL
            if (loginLogic.VerifyUser(txtUsername.Text, txtPassword.Text))
            {
                // UI: Message Box في حالة النجاح
                MessageBox.Show("Login Successful!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // الانتقال للواجهة التالية
                MainForm main = new MainForm();
                main.Show();
                this.Hide();
            }
            else
            {
                // UI: Message Box في حالة الفشل
                MessageBox.Show("Invalid Data or User not found!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void txtUsername_TextChanged(object sender, EventArgs e)
        {
            if (txtUsername.Text.Length > 0)
            {
             lalUsername.Visible = false; // تختفي فوراً بمجرد كتابة أول حرف
            }
            else
            {
               lalUsername.Visible = true; // تظهر إذا مسح المستخدم النص
            }
        }

        private void txtPassword_TextChanged(object sender, EventArgs e)
        {
            if (txtPassword.Text.Length > 0)
            {
                lalPassword.Visible = false; // تختفي فوراً بمجرد كتابة أول حرف
            }
            else
            {
               lalPassword.Visible = true; // تظهر إذا مسح المستخدم النص
            }
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
    
                







