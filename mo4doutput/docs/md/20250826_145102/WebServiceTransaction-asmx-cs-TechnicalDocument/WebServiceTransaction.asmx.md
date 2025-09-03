# Technical Document

## Functional Explanation

**Functional Documentation**

This system helps users manage and record financial transactions between accounts. It provides a simple way to keep track of money transfers, ensuring accurate and organized financial records.

Main features:

1. Transaction Recording: Users can easily record money transfers between accounts. The system captures important details like the sender's account, recipient's account, transfer amount, and date.

2. Automatic Date Stamping: When a transaction is added, the system automatically records the current date and time, ensuring accurate timing information for each transfer.

3. User Tracking: The system keeps track of which user initiated each transaction, providing accountability and making it easier to review account activity.

4. Secure Storage: All transaction details are safely stored in a secure database, allowing for easy retrieval and review of past transfers.

5. Transaction Logging: For added security and record-keeping, the system also creates a detailed log file of all transactions. This file is saved in an easy-to-read format, providing a backup of all transfer information.

Benefits for users:

- Simplified money transfer tracking
- Accurate and automatic date recording
- Clear record of who made each transaction
- Secure storage of financial information
- Easy-to-access transaction history
- Backup log for added peace of mind

By using this system, users can effortlessly manage their financial transfers, maintain accurate records, and have a clear overview of all account activities. Whether for personal use or business purposes, this tool helps keep finances organized and transparent.

## Class Summary

 
 ### Method Summary
 |  Modifier and Type |  Method and Args |
 | -------- | ------- |
 | public void | AddTransaction (int toAccount, int fromAccount, int amount, string date, string user) |

 ### Technical Explanation

**Code Summary for Documentation:**

This code defines a web service named `WebServiceTransaction` that provides functionality to add transaction records to a database and log them in a CSV file. The service includes a single web method called `AddTransaction`.

The `AddTransaction` method takes parameters for the transaction details: recipient account, sender account, amount, date, and user. It establishes a connection to a SQL Server database named "BillionBank" using integrated security.

The method constructs an SQL INSERT statement to add the transaction details to a table named "Transactions". It uses parameterized queries to prevent SQL injection vulnerabilities. The current date and time are automatically set for the transaction.

After executing the database insertion, the method also logs the transaction details to a CSV file named "TransactionLog.csv" in the user's Documents folder. Each transaction is logged as a new line in the file, containing all the transaction details.

The code demonstrates proper use of SQL parameters, file I/O operations, and basic web service implementation. It includes error handling for database operations but lacks comprehensive exception management for file operations.

This web service can be used as part of a larger financial transaction system, providing a method for recording transactions both in a database and in a separate log file for auditing or backup purposes. The service is designed to be consumed by other applications that need to record financial transactions.

## Method Summary


### AddTransaction()

**Code Summary for Documentation:**

This code snippet demonstrates a transaction processing system that interacts with a SQL Server database and logs transaction details to a CSV file. The process begins by establishing a connection to the "BillionBank" database using a SqlConnection object. The current date and time are captured for transaction recording.

An SQL INSERT command is prepared to add a new transaction to the "Transactions" table. The command uses parameterized queries for security, with parameters for ToAccount, FromAccount, Amount, Date, and FromUser. These parameters are added to the SqlCommand object to prevent SQL injection vulnerabilities.

After executing the SQL command using ExecuteReader(), the database connection is closed. The code then proceeds to log the transaction details in a CSV file named "TransactionLog.csv" located in the user's Documents folder.

The logging process involves creating string variables for each transaction detail (to account, from account, amount, date, and user). These details are combined into a single string array, formatted for CSV structure. The File.AppendAllLines() method is used to append this new transaction information to the existing CSV file, or create a new file if it doesn't exist.

This code exemplifies best practices in database operations, including using parameterized queries for security and proper connection management. It also demonstrates file I/O operations for logging purposes. The combination of database interaction and file logging provides a comprehensive system for recording and tracking financial transactions, suitable for banking or financial applications.

## Diagrams

### Class Diagram

![Class Diagram](<WebServiceTransaction.asmx_class-diagram.png>)

### Sequence Diagram

![Sequence Diagram](<WebServiceTransaction.asmx_sequence-diagram.png>)

### Activity Diagram

![Activity Diagram](<WebServiceTransaction.asmx_activity-diagram.png>)

## Review

## Code Review Summary

### Issues and Recommendations:

1. **Security Vulnerabilities:**
   - The connection string is hardcoded, exposing sensitive database information. Use configuration files or environment variables to store connection strings.
   - SQL injection vulnerability exists. Although parameters are used, the `date` parameter is constructed using string concatenation.

2. **Error Handling:**
   - There's no error handling or try-catch blocks. Implement proper exception handling to manage potential errors.

3. **Resource Management:**
   - The `SqlConnection` and `SqlDataReader` are not properly disposed. Use `using` statements to ensure proper resource disposal.

4. **Unnecessary Code:**
   - The `SqlDataReader` is not used after execution. Consider using `ExecuteNonQuery()` instead for INSERT operations.

5. **Date Handling:**
   - The `date` parameter is overwritten, making the input date useless. Consider using the input date or remove it from the method parameters.

6. **Logging:**
   - File logging is implemented directly in the method. Consider separating this concern into a dedicated logging service.
   - The log file path is hardcoded to the user's Documents folder, which may not be suitable for a web service.

7. **Method Responsibility:**
   - The method is doing too much (database operation, file I/O). Consider separating these responsibilities.

8. **Naming Conventions:**
   - Some variable names could be more descriptive (e.g., `connectionString` should be `connection`).

9. **Performance:**
   - The method is not asynchronous, which could lead to blocking in high-concurrency scenarios.

10. **Code Organization:**
    - The code could benefit from better organization, such as separating database operations and logging into different methods or classes.

### Strengths:

- Use of parameterized queries to prevent SQL injection (except for the date parameter).
- Clear separation of parameter creation and command execution.

### Potential Bugs:

- Overwriting the `date` parameter may lead to unexpected behavior if the caller expects their input to be used.
- Lack of error handling could lead to unhandled exceptions.

### Performance Bottlenecks:

- Synchronous file I/O operations could slow down the service under high load.
- Single database connection for all operations might limit scalability.

### Overall Code Quality Assessment:

**Score: 5/10**

The code demonstrates basic functionality but lacks crucial elements such as proper error handling, security best practices, and adherence to clean code principles. Significant improvements in resource management, security, and code organization are needed to bring this up to production-quality standards.


