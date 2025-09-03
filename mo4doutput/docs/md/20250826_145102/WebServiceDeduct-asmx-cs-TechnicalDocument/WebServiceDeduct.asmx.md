# Technical Document

## Functional Explanation

**Functional Documentation**

This system provides a service for managing bank account transactions, specifically for deducting money from an account. Here's what it does:

1. Account Balance Deduction:
   - The system allows you to reduce the balance of a specified bank account.
   - You can specify which account to deduct from and the amount to be deducted.

2. Automatic Balance Calculation:
   - The system automatically calculates the new balance after deducting the specified amount.
   - It ensures that the account balance is always up-to-date after each transaction.

3. Secure Transaction Processing:
   - The system securely processes the deduction, ensuring that the correct amount is subtracted from the right account.
   - It interacts with the bank's database to make these changes accurately and safely.

4. Real-time Updates:
   - Once a deduction is made, the account balance is immediately updated in the bank's records.
   - This ensures that the account holder always sees the most current balance information.

5. Easy-to-Use Service:
   - The system is designed to be straightforward, requiring only the account number and the amount to be deducted.
   - This simplicity makes it easy for other banking systems or authorized personnel to use this service when needed.

By using this system, the bank can efficiently manage account transactions, ensuring accurate and timely updates to customer balances. This contributes to maintaining reliable and up-to-date financial records for all account holders.

## Class Summary

 
 ### Method Summary
 |  Modifier and Type |  Method and Args |
 | -------- | ------- |
 | public void | Deduct (int fromAccount, int amount) |

 ### Technical Explanation

**Code Summary for Documentation:**

This code defines a web service named `WebServiceDeduct` that provides a method for deducting an amount from a bank account. The `Deduct` method takes two parameters: `fromAccount` (the account number) and `amount` (the amount to deduct).

The service connects to a SQL Server database named "BillionBank" using a hardcoded connection string. It performs the following operations:

1. Establishes a database connection.
2. Queries the current balance of the specified account.
3. Calculates the new balance by subtracting the deduction amount.
4. Updates the account balance in the database.

The code uses parameterized queries to prevent SQL injection attacks. It employs the `SqlCommand` class for executing SQL statements and the `SqlDataReader` for reading query results.

The balance retrieval is done using `ExecuteScalar()`, which returns a single value. The account update is performed using `ExecuteReader()`, although `ExecuteNonQuery()` would be more appropriate for an UPDATE operation.

Error handling and transaction management are not implemented in this code. In a production environment, these should be added to ensure data integrity and proper error reporting.

The web service is decorated with attributes specifying its namespace and conformance to WS-I Basic Profile 1.1. The `ToolboxItem` attribute is set to false, indicating that this service should not appear in the Visual Studio toolbox.

This code provides a basic framework for a bank account deduction operation but should be enhanced with proper error handling, logging, and security measures before being used in a production environment.

## Method Summary


### Deduct()

**Code Summary for Documentation:**

This code snippet demonstrates a database operation to update an account balance in a SQL Server database. It establishes a connection to a local SQL Server instance named "MSSQLSERVER01" and the "BillionBank" database using integrated security.

The code first queries the current balance of a specific account using a parameterized SQL SELECT statement. It retrieves the balance for the account number provided in the `fromAccount` variable.

After obtaining the current balance, the code prepares an UPDATE statement to modify the account balance. It creates a new SqlCommand object and sets up the command text to update the balance in the "Accounts" table for the specified account number.

The new balance is calculated by subtracting the `amount` variable from the current balance. This new balance is then added as a parameter to the UPDATE statement.

Finally, the code executes the UPDATE statement using ExecuteReader() and closes the database connection.

It's important to note that this code snippet appears to be part of a larger transaction or method, as variables like `fromAccount` and `amount` are used but not declared within the provided code. Additionally, the code doesn't include error handling or transaction management, which would be crucial for a real-world banking application.

For production use, it would be advisable to implement proper exception handling, use parameterized queries consistently, and consider using transactions to ensure data integrity, especially when dealing with financial operations.

## Diagrams

### Class Diagram

![Class Diagram](<WebServiceDeduct.asmx_class-diagram.png>)

### Sequence Diagram

![Sequence Diagram](<WebServiceDeduct.asmx_sequence-diagram.png>)

### Activity Diagram

![Activity Diagram](<WebServiceDeduct.asmx_activity-diagram.png>)

## Review

## Code Review Summary

### Issues and Recommendations:

1. **Connection Management:**
   - The `SqlConnection` is not properly disposed. Use a `using` statement to ensure proper resource management.
   - Connection string should be stored in a configuration file, not hardcoded.

2. **Error Handling:**
   - No exception handling is implemented. Add try-catch blocks to handle potential exceptions.

3. **Transaction Management:**
   - No transaction is used for the update operation. Implement a transaction to ensure data integrity.

4. **Input Validation:**
   - No validation for input parameters. Add checks for negative amounts and insufficient balance.

5. **SQL Injection Prevention:**
   - While parameterized queries are used, which is good, ensure all user inputs are properly sanitized.

6. **Unnecessary Code:**
   - `ExecuteNonQuery()` is called unnecessarily before `ExecuteScalar()`.

7. **Return Value:**
   - The method is void but should return a status or throw an exception on failure.

8. **Naming Conventions:**
   - Variable names like `connectionString` for a `SqlConnection` object are misleading.

9. **Code Duplication:**
   - SQL connection creation is duplicated. Consider extracting to a separate method.

10. **Performance:**
    - Two separate database calls are made where one could suffice.

### Strengths:

- Use of parameterized queries to prevent SQL injection.
- Clear method naming and purpose.

### Potential Bugs:

- No check for insufficient balance before deduction.
- Possible integer overflow when calculating new balance.

### Performance Bottlenecks:

- Multiple database calls where a single stored procedure could be more efficient.

### Security Vulnerabilities:

- Hardcoded connection string with server details.
- Lack of proper error handling could expose sensitive information.

### Overall Code Quality Assessment:

**Score: 5/10**

The code has a clear purpose but lacks several important aspects of robust, secure, and efficient software development practices. Implementing the suggested improvements would significantly enhance the quality and reliability of this web service method.


