# Technical Document

## Functional Explanation

**Functional Documentation**

**Purpose:**
This system is designed to help users manage their bank accounts easily. It provides a simple way to add new account information into a secure database, allowing users to keep track of their financial details in one place.

**Main Features:**

1. **Add New Account:**
   - Users can create a new bank account by providing essential details such as the account number, the name of the account holder, the date the account is created, and the account balance.
   - This feature ensures that all necessary information is recorded accurately in the database, making it easier for users to manage their accounts.

2. **User-Friendly Process:**
   - The process of adding an account is straightforward. Users simply need to input the required information, and the system takes care of storing it securely.
   - This feature eliminates the need for users to worry about the technical aspects of data storage, allowing them to focus on managing their finances.

3. **Notification System:**
   - Users receive notifications confirming the successful addition of their account, enhancing their experience by keeping them informed about their actions.
   - This system ensures that users are always aware of their account status and any important updates.

**Benefits to Users:**
- Users gain peace of mind knowing their account information is safely stored and easily accessible whenever needed.
- The straightforward interface allows users of all backgrounds to manage their accounts without any technical knowledge.
- Notifications keep users engaged and informed, providing reassurance that their requests have been processed successfully.

Overall, this system streamlines the account management process, making it efficient, secure, and user-friendly for everyone.

## Class Summary

 
 ### Method Summary
 |  Modifier and Type |  Method and Args |
 | -------- | ------- |
 | public void | Account (int accountNumber, string name, string date, int balance) |

 ### Technical Explanation

**Code Summary for Documentation:**

The provided code snippet defines a C# web service named `WebServiceAccount` which facilitates the addition of new account entries to a SQL Server database. It is structured to handle incoming requests via a web method named `Account`, which accepts four parameters: `accountNumber`, `name`, `date`, and `balance`. 

Upon invocation, the service establishes a connection to the SQL Server using a connection string that specifies the server, database, and security settings. The connection is opened, allowing for interaction with the database.

The core functionality is implemented through the creation and execution of an SQL command. The command is constructed to perform an `INSERT` operation on the `Accounts` table. It includes placeholders for the account details, which are specified as parameters to prevent SQL injection attacks and ensure the integrity of the data being inserted.

Parameters (`@AccNum`, `@Name`, `@Date`, and `@Balance`) are defined and populated with the respective values passed to the web method. Each parameter is added to the SQL command, linking the method's input to the command's execution context.

Once all parameters are set, the command is executed using `ExecuteReader()`, performing the insert operation within the database. Finally, the database connection is closed to release resources.

This web service is part of a larger application that may require users to manage account data, providing a secure and efficient means of inserting records into the database. It exemplifies best practices in handling database operations, including parameterized queries and proper resource management.

## Method Summary


### Account()

**Code Summary for Documentation:**

This code snippet demonstrates how to insert a new account into a SQL Server database using ADO.NET. The connection to the database is established using a `SqlConnection` object with a connection string that specifies the server, database name, and security settings. The connection is opened to allow interaction with the database.

An `SqlCommand` object named `addAccount` is instantiated for executing the SQL insert operation. The SQL command text is defined to insert values into the `Accounts` table, specifically targeting the columns `AccountNumber`, `CreatedOn`, `CreatedBy`, and `Balance`. 

To ensure safe and secure execution, parameterized queries are employed. Four `SqlParameter` objects are created to represent the values that will be inserted into the database:
- `@AccNum` for the account number.
- `@Name` for the name of the account creator.
- `@Date` for the date the account was created.
- `@Balance` for the initial balance of the account.

Each parameter is assigned a corresponding value from the variables `accountNumber`, `name`, `date`, and `balance`, and then added to the `addAccount` command's parameters collection.

Finally, the command is executed using `ExecuteReader`, which sends the command to the database and processes the results. After executing the command, the database connection is closed to free up resources. 

This code effectively demonstrates the use of ADO.NET for database operations, showcasing best practices in parameterization to prevent SQL injection attacks and manage database connections efficiently.

## Diagrams

### Sequence Diagram

![Sequence Diagram](WebServiceAccount.asmx_sequence-diagram.png)

### Activity Diagram

![Activity Diagram](WebServiceAccount.asmx_activity-diagram.png)

## Review

**Code Review Summary**

1. **Identified Issues**:
   - The SQL command execution uses `ExecuteReader()` which is not appropriate for an `INSERT` operation. It should use `ExecuteNonQuery()` instead.
   - There is no error handling implemented. If the database connection fails or the command execution encounters an error, the web service will crash without any feedback.
   - The connection to the database is opened but not guaranteed to be closed in the event of an error, potentially leading to connection leaks.
   - The `date` parameter is being passed as a string. It should ideally be of type `DateTime` to ensure proper handling and validation of date formats.

2. **Recommendations for Improvement**:
   - Replace `ExecuteReader()` with `ExecuteNonQuery()` for executing the `INSERT` command.
   - Implement try-catch-finally blocks for better error handling and to ensure that the database connection is properly closed.
   - Consider changing the parameter type for the `date` parameter to `DateTime` to prevent invalid date formats.
   - Use `using` statements for managing the `SqlConnection` and `SqlCommand` objects. This will automatically handle resource disposal.

3. **Areas of Strength**:
   - The use of parameterized queries is a good practice that helps to prevent SQL injection attacks.
   - The method clearly defines its purpose and parameters, making it easy to understand.

4. **Potential Bugs**:
   - If the `date` string is not a valid date, it could lead to runtime errors.
   - If there are any constraints on the database (like unique constraints for account numbers), the insertion could fail, leading to unhandled exceptions.

5. **Performance Bottlenecks**:
   - Continuously opening and closing database connections can be inefficient; consider connection pooling if applicable.
   - Not using asynchronous programming could lead to blocking calls in a web service context.

6. **Security Vulnerabilities**:
   - While parameterized queries are used, further security measures such as input validation should be considered to prevent unwanted data from being inserted into the database.

7. **Overall Code Quality Assessment**: 5/10
   - The code demonstrates a basic understanding of web services and database interactions. However, it lacks robust error handling, proper resource management, and type safety, which significantly affect its reliability and maintainability.

