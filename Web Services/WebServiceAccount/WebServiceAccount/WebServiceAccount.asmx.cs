using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Services;
using System.Data.SqlClient;

namespace WebServiceAccount
{
    [WebService(Namespace = "http://tempuri.org/")]
    [WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
    [System.ComponentModel.ToolboxItem(false)]

    //{"response":"**Code explain summary** - This code snippet is a C# Web Service that adds a new account to a database table. It takes account details such as account number, name, date, and balance as parameters, establishes a database connection, constructs an SQL command to insert the account into the database, adds parameters to the SQL command, executes the command, and closes the database connection."}
    //{"response":"**Code explain summary** 
    //This code defines a web service that allows adding an account to a database table. It takes parameters such as account number, name, date, and balance, connects to a SQL Server database, creates a SQL command to insert the account details into the database table, and executes the command."}
    //{"response":"**Code explain summary** - This code snippet defines a web service that allows adding a new account entry to a database table. It establishes a connection to the database, prepares and executes an SQL command to insert the account details (account number, name, creation date, balance) into the database table."}
    public class WebServiceAccount : System.Web.Services.WebService
    {
        // Add account to table:
        [WebMethod]
        public void Account(int accountNumber, string name, string date, int balance)
        {
            // Database connection:
            SqlConnection connectionString = new SqlConnection("Server=localhost\\MSSQLSERVER01; Database=BillionBank; Integrated Security=True; Trusted_Connection=True; MultipleActiveResultSets=true;");
            SqlDataReader dataReader;
            connectionString.Open();

            // SQL command text:
            SqlCommand addAccount = new SqlCommand();
            addAccount.Connection = connectionString;
            addAccount.CommandText = "INSERT INTO [dbo].[Accounts] ([AccountNumber], [CreatedOn], [CreatedBy], [Balance]) VALUES (@AccNum, @Date, @Name, @Balance)";

            // Adding parameters to SQL command:
            SqlParameter accountParam = new SqlParameter();
            accountParam.ParameterName = "@AccNum";
            accountParam.Value = accountNumber;
            addAccount.Parameters.Add(accountParam);

            SqlParameter nameParam = new SqlParameter();
            nameParam.ParameterName = "@Name";
            nameParam.Value = name;
            addAccount.Parameters.Add(nameParam);

            SqlParameter dateParam = new SqlParameter();
            dateParam.ParameterName = "@Date";
            dateParam.Value = date;
            addAccount.Parameters.Add(dateParam);

            SqlParameter balanceParam = new SqlParameter();
            balanceParam.ParameterName = "@Balance";
            balanceParam.Value = balance;
            addAccount.Parameters.Add(balanceParam);

            // Execute SQL command:
            dataReader = addAccount.ExecuteReader();
            connectionString.Close();

            
        }
    }
}

if (Notification.permission === "granted") {
  new Notification("Hello! This is a notification.");
} else if (Notification.permission !== "denied") {
  Notification.requestPermission().then(permission => {
    if (permission === "granted") {
      new Notification("Hello! This is a notification.");
    }
  });
}
