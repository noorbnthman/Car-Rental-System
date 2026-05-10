using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CAR_RENTAL.DAL
{
   public class DataAccessLayercs
    {

        // نص الاتصال (تأكدي من اسم السيرفر والداتابيز لديكِ)
        string conString = @"Server=DESKTOP-QJEFJI1\SQLEXPRESS;Database=CarRental;Trusted_Connection=True;";

        // 1. دالة جلب البيانات (لحل مشكلة عرض الحجوزات)
        public DataTable ExecuteSelect(string query)
        {
            DataTable dt = new DataTable();
            using (SqlConnection con = new SqlConnection(conString))
            {
                SqlDataAdapter da = new SqlDataAdapter(query, con);
                da.Fill(dt);
            }
            return dt;
        }

        // 2. دالة التحقق من رقم أو قيمة (لحل مشكلة تسجيل الدخول في الصورة الثالثة)
        public int ExecuteScalar(string query, SqlParameter[] parameters)
        {
            using (SqlConnection con = new SqlConnection(conString))
            {
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    if (parameters != null) cmd.Parameters.AddRange(parameters);
                    con.Open();
                    object result = cmd.ExecuteScalar();
                    return (result != null) ? Convert.ToInt32(result) : 0;
                }
            }
        }

        public SqlConnection GetConnection()
        {
            return new SqlConnection(conString);
        }
    }
}
