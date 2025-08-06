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
            // Create a new SQL connection to the BillionBank database.
            SqlConnection connectionString = new SqlConnection("Server=localhost\\MSSQLSERVER01; Database=BillionBank; Integrated Security=True; Trusted_Connection=True; MultipleActiveResultSets=true;");
            SqlDataReader dataReader;
            // Open the database connection.
            connectionString.Open();

            // Create a new SQL command for updating the Client table.
            SqlCommand updateProfile = new SqlCommand();
            updateProfile.Connection = connectionString;
            // Set the SQL command text with parameters for updating client information.
            updateProfile.CommandText = "UPDATE [dbo].[Client] SET [Telephone] = @Telephone, [Email] = @Email, [Address] = @Address WHERE [Name] = @Name";

            // Add parameters to the SQL command, using DBNull.Value if the input is null or empty.

            // Add Name parameter (used in WHERE clause).
            if (string.IsNullOrEmpty(name))
            {
                updateProfile.Parameters.AddWithValue("@Name", DBNull.Value);
            }
            else
            {
                updateProfile.Parameters.AddWithValue("@Name", name);
            }

            // Add Telephone parameter.
            if (string.IsNullOrEmpty(telephone))
            {
                updateProfile.Parameters.AddWithValue("@Telephone", DBNull.Value);
            }
            else
            {
                updateProfile.Parameters.AddWithValue("@Telephone", telephone);
            }

            // Add Email parameter.
            if (string.IsNullOrEmpty(email))
            {
                updateProfile.Parameters.AddWithValue("@Email", DBNull.Value);
            }
            else
            {
                updateProfile.Parameters.AddWithValue("@Email", email);
            }

            // Add Address parameter.
            if (string.IsNullOrEmpty(address))
            {
                updateProfile.Parameters.AddWithValue("@Address", DBNull.Value);
            }
            else
            {
                updateProfile.Parameters.AddWithValue("@Address", address);
            }

            // Execute the SQL command to update the client profile.
            dataReader = updateProfile.ExecuteReader();
            // Close the database connection.
            connectionString.Close();
        }
    }
}
