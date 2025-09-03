# Technical Document

## Functional Explanation

**Functional Documentation**

This system provides a user-friendly way to create new bank accounts. It's designed to help bank staff easily set up accounts for customers quickly and efficiently. Here's what the system does:

1. Account Creation:
   - The system allows you to create a new bank account by entering essential information.
   - You'll need to provide the account number, the account holder's name, the date of creation, and the initial balance.

2. Easy Data Entry:
   - The system presents a simple interface where you can input all the necessary details in one go.
   - This streamlines the account creation process, saving time for both staff and customers.

3. Secure Storage:
   - Once you've entered the account information, the system safely stores it in the bank's secure database.
   - This ensures that the account details are preserved and can be accessed when needed for future transactions or inquiries.

4. Automatic Processing:
   - After you submit the account information, the system takes care of all the behind-the-scenes work.
   - It organizes and stores the data without you having to worry about the technical details.

5. Confirmation:
   - The system will let you know when the account has been successfully created.
   - This gives you peace of mind that the information has been properly recorded.

By using this system, bank staff can quickly set up new accounts for customers without having to navigate complex procedures. It's a straightforward, efficient way to manage the account creation process, ensuring accuracy and saving time for everyone involved.

## Class Summary

 
 ### Method Summary
 |  Modifier and Type |  Method and Args |
 | -------- | ------- |
 | public void | Account (int accountNumber, string name, string date, int balance) |

 ### Technical Explanation

**Code Summary for Documentation:**

This code defines a C# Web Service named `WebServiceAccount` within the `WebServiceAccount` namespace. The service provides a method `Account` for adding new account entries to a database table. Here's a summary of its functionality:

1. The `Account` method is decorated with the `[WebMethod]` attribute, making it accessible as a web service.

2. It accepts four parameters: `accountNumber` (int), `name` (string), `date` (string), and `balance` (int).

3. A SQL Server database connection is established using a hardcoded connection string.

4. An SQL INSERT command is prepared to add the account details to the `[dbo].[Accounts]` table.

5. The method uses parameterized queries to prevent SQL injection attacks. Four parameters are added to the SQL command: `@AccNum`, `@Name`, `@Date`, and `@Balance`.

6. The SQL command is executed using `ExecuteReader()`, although the reader isn't used in this method.

7. The database connection is closed after the operation.

8. The class is decorated with Web Service attributes, specifying the namespace and conformance to WS-I Basic Profile 1.1.

9. Error handling is not implemented in this method, which could be a potential improvement.

10. The code also includes an unrelated JavaScript snippet for browser notifications, which should be removed or separated from the C# code.

This web service provides a straightforward way to add new accounts to a database, but it lacks input validation, error handling, and follows a somewhat outdated pattern for database operations. For production use, it would benefit from using more modern practices such as async/await, proper connection disposal, and potentially an ORM for database interactions.

## Method Summary


### Account()

**Code Summary for Documentation:**

This code snippet demonstrates the process of inserting a new account record into a SQL Server database using C# and ADO.NET. The code establishes a connection to a local SQL Server instance named "MSSQLSERVER01" and targets the "BillionBank" database. It utilizes integrated security for authentication.

The main operation is an INSERT statement executed against the "Accounts" table. The SQL command is parameterized to prevent SQL injection vulnerabilities and improve performance. Four parameters are added to the command: AccountNumber, CreatedOn, CreatedBy, and Balance.

The code uses SqlConnection for managing the database connection, SqlCommand for defining the SQL operation, and SqlParameter for adding parameters to the command. The connection is explicitly opened before executing the command and closed afterward to ensure proper resource management.

The INSERT operation is executed using ExecuteReader(), which returns a SqlDataReader object. However, the reader is not used in this code snippet, suggesting that the method might be more appropriate for SELECT operations rather than INSERT.

It's worth noting that the code doesn't include any error handling or transaction management, which would be advisable in a production environment. Additionally, the use of hard-coded connection strings is generally not recommended for security reasons.

This code provides a basic template for database operations in C# but could be enhanced with better practices such as using connection pooling, implementing a try-catch block for exception handling, and potentially using a more appropriate method like ExecuteNonQuery() for INSERT operations.

## Diagrams

### Class Diagram

![Class Diagram](<WebServiceAccount.asmx_class-diagram.png>)

### Sequence Diagram

![Sequence Diagram](<WebServiceAccount.asmx_sequence-diagram.png>)

### Activity Diagram

![Activity Diagram](<WebServiceAccount.asmx_activity-diagram.png>)

## Review

**Code Review summary**

This code review encompasses two separate code snippets: a C# Web Service for account management and a JavaScript snippet for handling browser notifications.

C# Web Service:

1. Security Vulnerabilities:
   - The connection string is hardcoded, which is a security risk. Consider using configuration files or environment variables.
   - SQL injection vulnerability exists due to direct string concatenation in the SQL command. Use parameterized queries instead.

2. Error Handling:
   - Lack of proper error handling and exception management. Implement try-catch blocks and proper error logging.

3. Resource Management:
   - Use of `using` statements is recommended for proper disposal of `SqlConnection` and `SqlCommand` objects.

4. Code Structure:
   - The method is doing too much. Consider separating database operations into a separate data access layer.

5. Naming Conventions:
   - Inconsistent naming: `connectionString` is actually a `SqlConnection` object, not a string.

6. Performance:
   - `SqlDataReader` is created but not used. If not needed, use `ExecuteNonQuery()` instead.

7. Input Validation:
   - Lack of input validation for parameters. Implement checks for null values and data types.

JavaScript Notification Code:

1. Browser Compatibility:
   - Check for `Notification` API support before using it.

2. User Experience:
   - Consider providing a fallback or informing the user when notifications are not supported or denied.

3. Error Handling:
   - Add error handling for the promise returned by `requestPermission()`.

Recommendations:
1. Implement proper error handling and logging in both snippets.
2. Use parameterized queries in the C# code to prevent SQL injection.
3. Separate concerns in the C# code by creating a data access layer.
4. Implement input validation for all parameters in the C# method.
5. Use configuration management for sensitive information like connection strings.
6. In the JavaScript code, add checks for API support and provide user feedback.

Overall Code Quality Assessment: 5/10

The code has functional elements but lacks crucial security measures, error handling, and best practices in several areas. Significant improvements are needed to enhance its robustness, security, and maintainability.


