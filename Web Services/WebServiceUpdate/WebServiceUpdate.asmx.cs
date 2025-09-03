using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Services;
using System.Data.SqlClient;

namespace WebServiceUpdate
{
    [WebService(Namespace = "http://tempuri.org/")]
    [WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
    [System.ComponentModel.ToolboxItem(false)]

    public class WebServiceUpdate : System.Web.Services.WebService
    {
        // Update profile:
        [WebMethod]
        public void Update(string name, string telephone, string email, string address)
        {
            string connStr = "Server=localhost\\MSSQLSERVER01; Database=BillionBank; Integrated Security=True; Trusted_Connection=True; MultipleActiveResultSets=true;";
            using (SqlConnection connection = new SqlConnection(connStr))
            {
                connection.Open();
                using (SqlCommand cmd = new SqlCommand(
                    "UPDATE [dbo].[Client] SET [Telephone] = @Telephone, [Email] = @Email, [Address] = @Address WHERE [Name] = @Name", connection))
                {
                    cmd.Parameters.AddWithValue("@Name", string.IsNullOrEmpty(name) ? (object)DBNull.Value : name);
                    cmd.Parameters.AddWithValue("@Telephone", string.IsNullOrEmpty(telephone) ? (object)DBNull.Value : telephone);
                    cmd.Parameters.AddWithValue("@Email", string.IsNullOrEmpty(email) ? (object)DBNull.Value : email);
                    cmd.Parameters.AddWithValue("@Address", string.IsNullOrEmpty(address) ? (object)DBNull.Value : address);

                    cmd.ExecuteNonQuery();
                }
            }
        }
    }
}