using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CAR_RENTAL.DAL;
using CAR_RENTAL.UI;
namespace CAR_RENTAL.BLL
{
    public class LoginBLL
    {
         DataAccessLayercs  dal = new DataAccessLayercs();

        public bool VerifyUser(string username, string password)
        {
            // --- مرحلة الـ Data Validation (التحقق قبل الإرسال للقاعدة) ---
            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
                return false;

            // استعلام التحقق من جدول Employees
            string query = "SELECT COUNT(*) FROM Employees WHERE Username = @user AND Password = @pass";

            SqlParameter[] parameters = new SqlParameter[2];
            parameters[0] = new SqlParameter("@user", username);
            parameters[1] = new SqlParameter("@pass", password);

            int result = dal.ExecuteScalar(query, parameters);
            return result > 0;
        }
    }
}

