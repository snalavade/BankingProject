// BEGIN GENERATED CODE BY ATOS POLARIS AI FOR DEVELOPMEN ON 8/26/2025, 7:19:00 PM

[WebMethod]
public void AddTransaction(int toAccount, int fromAccount, int amount, string user)
{
    var transaction = new Transaction(toAccount, fromAccount, amount, user);
    var databaseService = new DatabaseService();
    var fileService = new FileService();

    try
    {
        databaseService.SaveTransaction(transaction);
        fileService.LogTransaction(transaction);
    }
    catch (Exception ex)
    {
        // Log the exception
        throw;
    }
}

public class Transaction
{
    public int ToAccount { get; }
    public int FromAccount { get; }
    public int Amount { get; }
    public string Date { get; }
    public string User { get; }

    public Transaction(int toAccount, int fromAccount, int amount, string user)
    {
        ToAccount = toAccount;
        FromAccount = fromAccount;
        Amount = amount;
        Date = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
        User = user;
    }
}

public class DatabaseService
{
    private const string ConnectionString = "Server=localhost\\MSSQLSERVER01; Database=BillionBank; Integrated Security=True; Trusted_Connection=True; MultipleActiveResultSets=true;";

    public void SaveTransaction(Transaction transaction)
    {
        using (var connection = new SqlConnection(ConnectionString))
        {
            connection.Open();
            using (var command = new SqlCommand())
            {
                command.Connection = connection;
                command.CommandText = "INSERT INTO [dbo].[Transactions] ([ToAccount], [FromAccount], [Amount], [Date], [FromUser]) VALUES (@ToAccount, @FromAccount, @Amount, @Date, @FromUser)";
                
                command.Parameters.AddWithValue("@ToAccount", transaction.ToAccount);
                command.Parameters.AddWithValue("@FromAccount", transaction.FromAccount);
                command.Parameters.AddWithValue("@Amount", transaction.Amount);
                command.Parameters.AddWithValue("@Date", transaction.Date);
                command.Parameters.AddWithValue("@FromUser", transaction.User);

                command.ExecuteNonQuery();
            }
        }
    }
}

public class FileService
{
    private readonly string _logFilePath;

    public FileService()
    {
        var docPath = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
        _logFilePath = Path.Combine(docPath, "TransactionLog.csv");
    }

    public void LogTransaction(Transaction transaction)
    {
        var logEntry = $"To Account: {transaction.ToAccount}\n" +
                       $"From Account: {transaction.FromAccount}\n" +
                       $"Amount: {transaction.Amount}\n" +
                       $"Date: {transaction.Date}\n" +
                       $"Made By: {transaction.User}\n";

        File.AppendAllText(_logFilePath, logEntry);
    }
}


// END GENERATED CODE BY ATOS POLARIS AI FOR DEVELOPMENT