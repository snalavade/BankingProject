// ===== BEGIN GENERATED CODE BY ATOS POLARIS AI FOR DEVELOPMENT ON 2025-08-26 13:59:30 ========
"**Code Migration **

java
import java.sql.*;

public class WebServiceDeduct {
    public void deduct(int fromAccount, int amount) {
        String connectionUrl = "jdbc:sqlserver://localhostMSSQLSERVER01;databaseName=BillionBank;integratedSecurity=true;trustServerCertificate=true";
        try (Connection connection = DriverManager.getConnection(connectionUrl);
             PreparedStatement queryStatement = connection.prepareStatement("SELECT [Balance] FROM [dbo].[Accounts] WHERE [AccountNumber] = ?");
             PreparedStatement updateStatement = connection.prepareStatement("UPDATE [dbo].[Accounts] SET [Balance] = ? WHERE [AccountNumber] = ?")) {

            queryStatement.setInt(1, fromAccount);
            try (ResultSet resultSet = queryStatement.executeQuery()) {
                if (resultSet.next()) {
                    int balance = resultSet.getInt("Balance");
                    int deductAmount = balance - amount;

                    updateStatement.setInt(1, deductAmount);
                    updateStatement.setInt(2, fromAccount);
                    updateStatement.executeUpdate();
                } else {
                    throw new SQLException("Account not found");
                }
            }
        } catch (SQLException e) {
            throw new RuntimeException("Database operation failed", e);
        }
    }
}





// ===== END GENERATED CODE BY ATOS POLARIS AI FOR DEVELOPMENT =====
