# Technical Document

## Functional Explanation

**Functional Documentation**

**Purpose:**
The WebServiceTransaction system allows users to easily manage and record financial transactions between accounts. It provides a simple way to transfer money from one account to another while keeping a detailed log of each transaction for future reference.

**Main Features:**

1. **Add Transaction:**
   - Users can initiate a transaction by specifying the accounts involved, the amount of money being transferred, the date of the transaction, and the user who is making the transaction.
   - The system ensures that each transaction is recorded accurately in a central database, which helps in maintaining precise financial records.

2. **Automatic Date and Time Recording:**
   - The system automatically captures the current date and time when a transaction is made, ensuring that users have a clear timeline of their financial activities.

3. **Transaction Logging:**
   - Each transaction is not only recorded in the database but is also saved in a user-friendly log file. This file is stored in the user’s documents folder, making it easy to access and review past transactions whenever needed.
   - The log includes important details such as the accounts involved, the amount transferred, the date of the transaction, and the user who performed the action.

**User Benefits:**
- **Convenience:** Users can perform transactions quickly and easily without needing to navigate complex processes.
- **Transparency:** With detailed logs and records, users can keep track of their financial activities effectively, helping them stay organized and informed about their account status.
- **Security:** The system maintains data integrity by securely logging transactions, ensuring that users can trust the accuracy of their financial records.

**Outcome of Actions:**
- When a user successfully adds a transaction, they can expect to see the record in both the central database and the log file. This allows for easy tracking and management of their financial dealings, leading to better financial oversight and accountability.

## Class Summary

 
 ### Method Summary
 |  Modifier and Type |  Method and Args |
 | -------- | ------- |
 | public void | AddTransaction (int toAccount, int fromAccount, int amount, string date, string user) |

 ### Technical Explanation

**Code Summary for Documentation:**

The provided C# code snippet defines a web service named `WebServiceTransaction` that facilitates the addition of financial transactions into a SQL Server database and logs transaction details to a CSV file. The web service is designed to conform to the Basic Profile 1.1 of web services and does not expose any UI elements (ToolboxItem is set to false).

### Key Components:
1. **WebMethod - AddTransaction**: This method accepts five parameters: `toAccount`, `fromAccount`, `amount`, `date`, and `user`. It processes the transaction by inserting it into the `Transactions` table of the `BillionBank` database.

2. **Database Connection**: A connection to the SQL Server is established using a connection string. The connection opens before executing the SQL command and is closed afterward to ensure proper resource management.

3. **Date Handling**: The current date is retrieved and formatted in "yyyy-mm-dd hh:mm:ss" format. This date is subsequently used in the transaction record.

4. **SQL Command Execution**: The method prepares an `INSERT` SQL command, utilizing parameterization to prevent SQL injection attacks. It adds parameters for each piece of transaction data and executes the command through `ExecuteReader`.

5. **File Logging**: After the transaction is recorded in the database, the method logs the transaction details into a CSV file located in the user's documents directory. Each transaction detail is appended on a new line in the file named `TransactionLog.csv`.

6. **Error Handling & Limitations**: The code lacks explicit error handling, which could lead to unhandled exceptions during database operations or file writing. Additionally, it does not manage potential concurrency issues that might arise when multiple transactions are processed simultaneously.

Overall, this code implements a simple transaction logging service that combines database operations with file handling to maintain a record of transactions. The design promotes security through parameterized queries, although it would benefit from enhanced error management and concurrency control.

## Method Summary


### AddTransaction()

**Code Summary for Documentation:**

The provided code is a C# implementation that handles the process of recording a financial transaction in a SQL Server database and logging the transaction details in a CSV file. 

1. **Database Connection**: The code establishes a connection to a SQL Server instance using `SqlConnection` with the specified server, database, and security settings. The connection is opened to allow for subsequent database operations.

2. **Current Date Retrieval**: The current date and time is retrieved in a specific format ("yyyy-mm-dd hh:mm:ss") to be used for the transaction record.

3. **SQL Command Preparation**: An `SqlCommand` object is created to define the SQL insert operation. The command is set to insert transaction details into the `Transactions` table, specifically populating fields for the destination account, source account, amount, date, and the user who initiated the transaction.

4. **Parameterization**: The code uses parameterized queries to prevent SQL injection attacks. Five parameters are added to the command: `@FromAccount`, `@ToAccount`, `@Date`, `@Amount`, and `@FromUser`, each being assigned values from corresponding variables.

5. **Execution of SQL Command**: The command is executed using `ExecuteReader()`, which sends the insert operation to the database. The connection is then closed to free up resources.

6. **Transaction Logging**: The code retrieves the path to the user's documents folder and prepares to log transaction details into a CSV file named "TransactionLog.csv". It constructs lines containing the transaction's relevant information and appends these lines to the file.

Overall, this code efficiently manages the recording and logging of transactions, ensuring data integrity and security through the use of parameterized queries while providing a persistent log of transaction activities.

## Diagrams

### Sequence Diagram

![Sequence Diagram](WebServiceTransaction.asmx_sequence-diagram.png)

### Activity Diagram

![Activity Diagram](WebServiceTransaction.asmx_activity-diagram.png)

## Review

**Code Review Summary**

**Identified Issues:**
1. **Database Connection Management**: The database connection is not properly managed. There is a risk of leaving the connection open if an exception occurs before the `connectionString.Close()` line.
2. **Date Formatting**: The date formatting uses "mm" instead of "MM", which can lead to incorrect date values. It should be `DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")`.
3. **Lack of Exception Handling**: There is no error handling around database operations, which may lead to application crashes or unhandled exceptions.
4. **Use of `ExecuteReader` for Insert**: The `ExecuteReader` method is not appropriate for insert operations. Use `ExecuteNonQuery` instead.
5. **Hardcoded Connection String**: The connection string is hardcoded, which is not a good practice. It should be stored in a configuration file.
6. **Insufficient Logging**: The transaction log is written to a CSV file without any error handling or validation. There should be checks to ensure that the file operations succeed.

**Recommendations for Improvement:**
- Implement a `using` statement for the `SqlConnection` and `SqlCommand` to ensure proper disposal.
- Add exception handling to manage errors during database operations and file writing.
- Change the date formatting to use "MM" for months.
- Use `ExecuteNonQuery` for executing the insert command.
- Move the connection string to a configuration file for better security and maintainability.
- Consider using a logging framework for better logging practices instead of appending to a CSV file.

**Areas of Strength:**
- The use of parameterized queries is a good practice to prevent SQL injection attacks.
- The code structure is clear and organized, making it easy to follow the flow of the transaction process.

**Potential Bugs:**
- If the `AddTransaction` method is called concurrently, it may lead to race conditions when writing to the CSV file. Consider implementing thread safety mechanisms.
- The lack of validation for input parameters (like checking if accounts exist or if the amount is valid) could lead to logical errors.

**Performance Bottlenecks:**
- Opening and closing the database connection for each transaction could be optimized by using connection pooling or keeping the connection open for batch operations.
- Writing to a file for each transaction may result in performance issues if the volume of transactions is high.

**Security Vulnerabilities:**
- The hardcoded connection string can expose sensitive information. It should be encrypted or stored securely.
- The application does not validate user input thoroughly, which could lead to various security issues.

**Overall Code Quality Assessment:**
- **Score**: 4/10.  
The code has a solid foundation but suffers from critical issues related to connection management, error handling, and performance that need to be addressed to improve quality and maintainability.

