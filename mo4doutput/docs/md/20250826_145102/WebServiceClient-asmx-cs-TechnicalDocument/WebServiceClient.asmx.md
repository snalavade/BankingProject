# Technical Document

## Functional Explanation

**Functional Documentation**

This system allows new users to create an account with Billion Bank. It provides a simple and secure way for customers to register their personal information and set up their online banking profile.

Key features and benefits:

1. Easy Account Creation: Users can quickly set up their account by providing basic personal details. This saves time and allows for immediate access to online banking services.

2. Comprehensive Profile: The system collects all necessary information in one go, including name, ID, contact details, and address. This ensures that the bank has a complete customer profile from the start.

3. Security Measures: Users can create a unique password and set up a security question and answer. This adds an extra layer of protection to their account, helping to keep their financial information safe.

4. Convenience: By allowing users to register online, the system eliminates the need to visit a physical bank branch. This is especially beneficial for those with busy schedules or limited mobility.

5. Instant Registration: Once a user submits their information, their account is created immediately. There's no waiting period, allowing for quick access to Billion Bank's services.

How it works:

1. Users enter their personal information, including name, ID number, email, phone number, and address.
2. They create a password for their account.
3. Users select a security question and provide an answer for additional account protection.
4. After submitting the information, the system creates their account instantly.
5. Users can then log in to their new Billion Bank account and start using online banking services.

This user-friendly registration process makes it easy for anyone to become a Billion Bank customer, providing a smooth start to their banking experience.

## Class Summary

 
 ### Method Summary
 |  Modifier and Type |  Method and Args |
 | -------- | ------- |
 | public void | Client (string name, string id, string email, string telephone, string address, string password, string question, string answer) |

 ### Technical Explanation

**Code Summary for Documentation:**

This code defines a web service named `WebServiceClient` in C# using the .NET framework. The service includes a single web method called `Client` that adds a new client to a database table.

The `Client` method takes eight parameters: name, id, email, telephone, address, password, security question, and security answer. These parameters represent the client's information to be stored in the database.

The method establishes a connection to a SQL Server database named "BillionBank" using a hardcoded connection string. It then prepares an SQL INSERT statement to add the client's information to the "Client" table.

To prevent SQL injection, the code uses parameterized queries. It creates SqlParameter objects for each input parameter and adds them to the SQL command. This approach ensures that user input is properly sanitized before being used in the SQL statement.

The INSERT statement is executed using the `ExecuteReader` method, although `ExecuteNonQuery` would be more appropriate for an INSERT operation as it doesn't return any results.

After executing the SQL command, the database connection is closed. However, the code lacks proper exception handling and resource management. It would benefit from using a try-catch block and a using statement to ensure proper disposal of database resources.

The web service is decorated with attributes that specify its namespace and conformance to the WS-I Basic Profile 1.1. The `ToolboxItem(false)` attribute indicates that this class should not appear in the Visual Studio toolbox.

While functional, this code could be improved by implementing better error handling, using connection pooling, and following the principle of separation of concerns by moving database operations to a separate data access layer.

## Method Summary


### Client()

**Code Summary for Documentation:**

This code snippet demonstrates the process of inserting a new client record into a SQL Server database using C# and ADO.NET. The code establishes a connection to a local SQL Server instance named "MSSQLSERVER01" and targets the "BillionBank" database.

The main operation is an INSERT statement into the "Client" table, which adds a new client with various details such as name, ID, email, telephone, address, password, security question, and answer. The code uses parameterized queries to prevent SQL injection attacks and ensure data integrity.

The SqlConnection object is created with the connection string, and then opened. A SqlCommand object is initialized with the INSERT statement, which uses parameter placeholders (@Name, @ID, etc.) for each client attribute.

For each parameter, a SqlParameter object is created, specifying the parameter name and its corresponding value. These parameter objects are then added to the SqlCommand's Parameters collection.

After all parameters are set, the SQL command is executed using ExecuteReader(). Although ExecuteReader() is typically used for SELECT queries, it's used here for an INSERT operation, which is unusual and might be unnecessary. ExecuteNonQuery() would be more appropriate for INSERT operations.

Finally, the database connection is closed. It's worth noting that the code doesn't include any error handling or using statements for proper resource management, which would be recommended in a production environment.

This code provides a basic template for inserting records into a SQL Server database using C# and ADO.NET, demonstrating key concepts such as connection management, parameterized queries, and command execution.

## Diagrams

### Class Diagram

![Class Diagram](<WebServiceClient.asmx_class-diagram.png>)

### Sequence Diagram

![Sequence Diagram](<WebServiceClient.asmx_sequence-diagram.png>)

### Activity Diagram

![Activity Diagram](<WebServiceClient.asmx_activity-diagram.png>)

## Review

## Code Review Summary

### Issues and Recommendations:

1. **Connection String Handling:**
   - The connection string is hardcoded, which is a security risk and makes the code less maintainable.
   - Recommendation: Move the connection string to a configuration file (e.g., web.config or appsettings.json).

2. **Resource Management:**
   - The `SqlConnection` and `SqlDataReader` are not properly disposed of using `using` statements.
   - Recommendation: Wrap these objects in `using` blocks to ensure proper disposal.

3. **Error Handling:**
   - There's no error handling or exception management.
   - Recommendation: Implement try-catch blocks to handle potential exceptions.

4. **Password Security:**
   - Storing plain text passwords is a significant security vulnerability.
   - Recommendation: Use password hashing (e.g., bcrypt) before storing in the database.

5. **Input Validation:**
   - There's no validation of input parameters.
   - Recommendation: Implement input validation to prevent SQL injection and ensure data integrity.

6. **Method Return Type:**
   - The `Client` method is void and doesn't return any status or result.
   - Recommendation: Consider returning a status or result to indicate success or failure.

7. **Naming Conventions:**
   - The `Client` method name is not descriptive of its action.
   - Recommendation: Rename to something like `AddClient` for clarity.

8. **Code Duplication:**
   - There's repetitive code for parameter creation.
   - Recommendation: Create a helper method to add parameters or use a more concise approach.

9. **Unnecessary SqlDataReader:**
   - `SqlDataReader` is created but not used.
   - Recommendation: Use `ExecuteNonQuery()` instead of `ExecuteReader()` for INSERT operations.

10. **Security Question Storage:**
    - Storing security questions and answers in plain text is not recommended.
    - Recommendation: Consider hashing the security answer as well.

### Strengths:

- The code uses parameterized queries, which helps prevent SQL injection attacks.
- The structure of the web service is correctly set up with appropriate attributes.

### Potential Bugs:

- If any of the input parameters are null, it may cause unexpected behavior or errors.

### Performance:

- The performance seems adequate for a simple insert operation.

### Security Vulnerabilities:

- Plain text password storage
- Hardcoded connection string
- Lack of input validation
- Plain text security question and answer storage

### Overall Code Quality Assessment:

**Score: 5/10**

The code has a functional base but requires significant improvements in security, error handling, and following best practices for resource management and code organization.


