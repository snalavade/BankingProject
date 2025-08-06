# Technical Document

## Functional Explanation

**Functional Documentation**

**Purpose of the System:**
This system is designed to help users easily register as clients of a banking service. It allows individuals to provide their personal information and create an account securely.

**Main Features:**

1. **Client Registration:**
   - Users can sign up by entering their name, identification number, email address, telephone number, home address, and a chosen password.
   - Users are also required to set a security question and provide an answer. This feature helps in account recovery and enhances security.

2. **Secure Data Handling:**
   - The system ensures that all the information provided by the user is stored safely and confidentially. This helps users feel secure about sharing their personal data.

3. **Easy Access:**
   - Once registered, users can easily access their accounts in the future, allowing them to manage their banking needs without hassle.

**User Benefits:**
- **Convenience:** Users can complete their registration quickly and efficiently, allowing them to start using the banking services without unnecessary delays.
- **Security:** The inclusion of a security question and password helps protect users' accounts, giving them peace of mind that their information is safe.
- **Support:** The system is designed with the user in mind, making it straightforward for anyone to register, regardless of their technical background.

**Clear Outcomes:**
- After entering all required information and submitting their registration, users will receive confirmation that their account has been created, enabling them to utilize the banking services offered by the institution.

## Class Summary

 
 ### Method Summary
 |  Modifier and Type |  Method and Args |
 | -------- | ------- |
 | public void | Client (string name, string id, string email, string telephone, string address, string password, string question, string answer) |

 ### Technical Explanation

**Code Summary for Documentation:**

This code defines a web service client in C# that enables the addition of client records to a SQL Server database. The web service is part of the `WebServiceClient` namespace and is configured to conform to the WSI Basic Profile 1.1. The main functionality is encapsulated in the `Client` method, which is marked with the `[WebMethod]` attribute, making it accessible via web requests.

The `Client` method accepts several parameters related to a client's information, including their name, ID, email, telephone number, address, password, and answers to security questions. Upon invocation, the method establishes a connection to a SQL Server database named `BillionBank` using a connection string that specifies the server and database credentials.

To insert the client's information into the database, an SQL `INSERT` command is prepared. The command text specifies the target table (`Client`) and the columns into which data will be inserted. For each parameter, a `SqlParameter` object is created to prevent SQL injection attacks and to ensure that data types are correctly handled. Each parameter is associated with its respective value and added to the `SqlCommand` object.

After preparing the command with the necessary parameters, the method executes the command via `ExecuteReader()`, which sends the SQL command to the database for execution. Finally, the database connection is closed to free up resources.

Overall, this web service client provides a straightforward interface for client record management, encapsulating database operations in a web service context while ensuring secure handling of input data through parameterization. It is essential for applications requiring client registration or onboarding processes in a banking or similar environment.

## Method Summary


### Client()

**Code Summary for Documentation:**

This code snippet demonstrates the process of inserting a new client record into a SQL Server database using ADO.NET in C#. It establishes a connection to the database, prepares an SQL command with parameters to prevent SQL injection, and executes the command to insert the client's details.

1. **Database Connection**: The `SqlConnection` object is instantiated with a connection string that specifies the server, database name, and security options. The connection is opened using `connectionString.Open()`.

2. **SQL Command Preparation**: A `SqlCommand` object named `addClient` is created. The `Connection` property is set to the established database connection, and the `CommandText` property is defined to include an SQL `INSERT` statement targeting the `Client` table. The statement includes placeholders for parameters representing the client's details.

3. **Parameter Addition**: Eight `SqlParameter` objects are created for each field in the `Client` table: `Name`, `Id`, `Email`, `Telephone`, `Address`, `Password`, `SecurityQuestion`, and `SecurityAnswer`. Each parameter is assigned a corresponding value (presumably provided from user input) and added to the `Parameters` collection of the `addClient` command.

4. **Executing the Command**: The command is executed using `dataReader = addClient.ExecuteReader()`, which sends the command to the database and processes the results. Since this is an `INSERT` operation, the reader is not typically used for results, but this syntax allows for handling potential database responses.

5. **Connection Closure**: Finally, the database connection is closed with `connectionString.Close()`, ensuring resources are released.

This approach emphasizes good practices such as parameterized queries to protect against SQL injection, maintaining database security at the application level. The design is modular, allowing easy modification of client details inputted into the database.

## Diagrams

### Sequence Diagram

![Sequence Diagram](WebServiceClient.asmx_sequence-diagram.png)

### Activity Diagram

![Activity Diagram](WebServiceClient.asmx_activity-diagram.png)

## Review

**Code Review Summary**

**Identified Issues:**
1. **SQL Connection Management:** The code does not handle exceptions or ensure that the connection is always closed, which can lead to resource leaks. The connection should be enclosed in a `using` statement to ensure proper disposal.
2. **Error Handling:** There is no error handling implemented around the database operations, which can lead to unhandled exceptions and application crashes.
3. **Password Storage:** Storing passwords as plain text in the database is a significant security risk. Passwords should be hashed and salted before storage.
4. **SQL Injection Risk:** Although parameters are being used, the handling of user input should be further validated and sanitized to prevent SQL injection attacks.
5. **DataReader Use:** The code uses `ExecuteReader` which is typically for reading data. Since this command is an `INSERT`, it should use `ExecuteNonQuery`.

**Recommendations for Improvement:**
- Use a `using` statement for the `SqlConnection` and `SqlCommand` to ensure they are properly disposed of.
- Implement try-catch blocks to handle potential exceptions during database operations.
- Hash and salt passwords before storing them in the database using a secure algorithm (e.g., SHA-256 with a salt).
- Consider using an ORM (Object-Relational Mapping) framework like Entity Framework for better management of database operations and security.
- Replace `ExecuteReader` with `ExecuteNonQuery` for executing the `INSERT` command.

**Areas of Strength:**
- The code makes good use of parameterized SQL commands, which helps mitigate SQL injection risks.
- The structure of the Web Service is clear and follows standard naming conventions.

**Potential Bugs:**
- If the database connection fails, the application will throw an exception, and the error will not be handled gracefully.
- The connection might not close properly in case of an exception being thrown before the `Close()` method is called.

**Performance Bottlenecks:**
- As the number of parameters grows, the current approach of adding parameters separately can become cumbersome. A method to encapsulate the parameter addition may improve readability and maintainability.

**Security Vulnerabilities:**
- Plain text password storage is a critical vulnerability.
- Lack of input validation can expose the application to various attacks.

**Overall Code Quality Assessment:**
**4/10** - The code has a basic structure and some good practices, but it lacks essential error handling, security measures, and resource management, which significantly impacts its quality. Improvements in these areas are necessary to enhance the overall robustness and security of the application.

