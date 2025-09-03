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
        public class ClientRepository : IClientRepository
        {
            private readonly string _connectionString;
        
            public ClientRepository(string connectionString)
            {
                _connectionString = connectionString;
            }
        
            public void Update(ClientInfo clientInfo)
            {
                const string updateQuery = @"
                    UPDATE [dbo].[Client] 
                    SET [Telephone] = @Telephone, [Email] = @Email, [Address] = @Address 
                    WHERE [Name] = @Name";
        
                using (var connection = new SqlConnection(_connectionString))
                {
                    connection.Open();
        
                    using (var command = new SqlCommand(updateQuery, connection))
                    {
                        AddParameterWithNullCheck(command, "@Name", clientInfo.Name);
                        AddParameterWithNullCheck(command, "@Telephone", clientInfo.Telephone);
                        AddParameterWithNullCheck(command, "@Email", clientInfo.Email);
                        AddParameterWithNullCheck(command, "@Address", clientInfo.Address);
        
                        command.ExecuteNonQuery();
                    }
                }
            }
        
            private void AddParameterWithNullCheck(SqlCommand command, string parameterName, string value)
            {
                command.Parameters.AddWithValue(parameterName, string.IsNullOrEmpty(value) ? (object)DBNull.Value : value);
            }
        }
        
        public class ClientInfo
        {
            public string Name { get; set; }
            public string Telephone { get; set; }
            public string Email { get; set; }
            public string Address { get; set; }
        }
        
        public interface IClientRepository
        {
            void Update(ClientInfo clientInfo);
        }
        
        [WebMethod]
        public void UpdateClientProfile(ClientInfo clientInfo)
        {
            var repository = new ClientRepository(ConfigurationManager.ConnectionStrings["BillionBank"].ConnectionString);
            repository.Update(clientInfo);
        }
        
}
