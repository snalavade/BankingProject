# Technical Document

## Functional Explanation

**Functional Documentation**

**Purpose of the System:**
This system is designed to help users manage their bank accounts by allowing them to deduct a specific amount from their account balance. It streamlines the process of updating account information, making it easy for users to conduct transactions securely.

**Main Features:**

1. **Account Balance Deduction:**
   Users can easily deduct funds from their bank accounts. By specifying their account number and the amount they wish to deduct, they can quickly and efficiently manage their finances.

2. **Secure Transactions:**
   The system ensures that transactions are processed securely. Users can have peace of mind knowing that their account information is handled with care and accuracy.

3. **User-Friendly Interface:**
   The service is designed to be straightforward and easy to use. Users simply need to input their account number and the amount they want to deduct, making the process hassle-free.

**Benefits to Users:**
- **Convenience:** Users can perform deductions without needing to visit a physical bank, saving time and effort.
- **Control Over Finances:** The service allows users to manage their account balances directly, giving them better control over their spending.
- **Accuracy:** By directly updating account balances, users can trust that their financial records are accurate and up to date.

**Outcomes of Using the System:**
When a user successfully completes a deduction:
- Their account balance is reduced by the specified amount.
- They receive confirmation that the transaction has been processed, ensuring they are always aware of their financial status.

Overall, this system is a valuable tool for anyone looking to manage their banking transactions efficiently.

## Class Summary

 
 ### Method Summary
 |  Modifier and Type |  Method and Args |
 | -------- | ------- |
 | public void | Deduct (int fromAccount, int amount) |

 ### Technical Explanation

**Code Summary for Documentation:**

The provided code represents a web service implemented in C# that facilitates the deduction of an account balance in a banking application. The service is defined under the namespace `WebServiceDeduct` and is decorated with attributes to specify its web service characteristics, such as the namespace and binding profile.

### Key Components:

- **Web Service Class**: `WebServiceDeduct` inherits from `System.Web.Services.WebService`, allowing it to expose methods as web services.
  
- **Deduct Method**: The primary method, `Deduct`, is a web method that accepts two integer parameters: `fromAccount` and `amount`. The goal is to deduct the specified amount from the account balance of the provided account number.

- **Database Connection**: 
  - A connection to a SQL Server database named `BillionBank` is established using `SqlConnection`, with Integrated Security enabled.
  - The connection string specifies the server and database to connect to.

- **Querying Account Balance**: 
  - A SQL command is prepared to select the current balance of the specified account using `SELECT [Balance] FROM [dbo].[Accounts] WHERE [AccountNumber] = @Account`.
  - The account number is parameterized to prevent SQL injection attacks.
  - The current balance is fetched using `ExecuteScalar()`.

- **Updating Account Balance**: 
  - A second SQL command updates the balance of the specified account by subtracting the provided `amount`.
  - The updated balance is calculated and set as a parameter in the update statement.
  - The command is executed using `ExecuteReader()`.

- **Connection Management**: Finally, the connection to the database is closed after the operation to free up resources.

### Considerations:
This implementation lacks error handling and transaction management, which are crucial for maintaining data integrity, especially in financial applications. Additionally, it does not validate whether the account has sufficient funds before performing a deduction, which could lead to negative balance scenarios.

## Method Summary


### Deduct()

**Code Summary for Documentation:**

This code snippet demonstrates a process for connecting to a SQL Server database, querying an account's balance, deducting a specified amount from that balance, and updating the account with the new balance. The connection to the database is established using the `SqlConnection` class with a specified connection string that indicates the server, database, and security settings.

The first part of the code opens the database connection and prepares a SQL command to retrieve the current balance for a specific account identified by `fromAccount`. The balance is retrieved using the `ExecuteScalar` method, which is efficient for single-value queries. The retrieved balance is stored in an integer variable `balance`.

Next, the code constructs another SQL command to update the account's balance. This command uses the `UPDATE` statement to change the balance in the `Accounts` table where the `AccountNumber` matches `fromAccount`. A parameterized query is utilized to avoid SQL injection attacks, where `@FromAccount` is set to the account number, and `@Amount` is calculated by subtracting `amount` from the retrieved `balance`.

The updated balance is executed via `ExecuteReader`, which runs the command against the database. Finally, the database connection is closed to free up resources.

It is important to note that error handling (try-catch blocks) and transaction management (commit/rollback) are not implemented in this snippet, which are crucial for robust database operations. Additionally, using `ExecuteReader` for an update operation is unconventional; `ExecuteNonQuery` would be more appropriate for commands that do not return rows.

## Diagrams

### Sequence Diagram

![Sequence Diagram](WebServiceDeduct.asmx_sequence-diagram.png)

### Activity Diagram

![Activity Diagram](WebServiceDeduct.asmx_activity-diagram.png)

## Review

**Code Review Summary**

**Identified Issues:**
1. **Resource Management:** The database connection is opened but not properly managed. If an exception occurs, the connection may not be closed, leading to potential resource leaks.
2. **Error Handling:** There is no error handling (try-catch) in place to manage exceptions during the database operations, which may result in unhandled exceptions.
3. **SQL Injection Risk:** Although parameters are used, the potential for SQL injection could be mitigated by ensuring proper use of parameters throughout the query execution process.
4. **Unnecessary Use of SqlDataReader:** The `SqlDataReader` is declared but not utilized effectively. You are using `ExecuteNonQuery` and then `ExecuteScalar`, which can be misleading and unnecessary.
5. **Concurrency Issues:** The balance deduction is not atomic. If multiple requests attempt to deduct from the same account simultaneously, it could lead to incorrect balances.

**Recommendations for Improvement:**
1. Implement `using` statements for `SqlConnection`, `SqlCommand`, and `SqlDataReader` to ensure proper disposal of resources.
2. Add error handling using try-catch blocks to gracefully handle any exceptions that may arise during database operations.
3. Consider using transactions to ensure that the balance deduction is atomic and thread-safe.
4. Remove the unnecessary `SqlDataReader` usage.

**Areas of Strength:**
1. The code generally follows the structure and organization expected in a web service.
2. Use of parameters in SQL queries is a good practice for preventing SQL injection.

**Potential Bugs:**
1. If the `amount` to deduct is greater than the `balance`, the code will allow a negative balance without checks, which may not be intended behavior.
2. If the account number does not exist, the current implementation may throw an exception without a proper user-friendly message.

**Performance Bottlenecks:**
- The current implementation opens a connection, executes two separate commands, and does not leverage transactions, which may lead to performance issues under heavy load.

**Security Vulnerabilities:**
- Lack of input validation for `fromAccount` and `amount` parameters may expose the application to invalid inputs or malicious data.

**Overall Code Quality Assessment:** 
- **Score: 4/10** 
  - The code has a fundamental structure but lacks key practices such as error handling, resource management, and validation that are essential for robust and secure applications. There is significant room for improvement in both performance and security aspects.

