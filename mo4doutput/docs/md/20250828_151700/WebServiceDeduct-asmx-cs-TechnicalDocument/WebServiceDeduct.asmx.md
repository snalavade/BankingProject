# Technical Document

## Functional Explanation

**Functional Documentation**

This system provides a convenient way for users to manage their bank account transactions. Specifically, it allows users to deduct money from their account balance. Here's how it works:

1. Account Balance Deduction:
   - Users can easily reduce the balance of their bank account.
   - This feature is useful for making payments, transferring money, or adjusting account balances.

2. Simple Process:
   - To use this feature, users only need to provide two pieces of information:
     1. The account number they want to deduct money from
     2. The amount they wish to deduct

3. Automatic Balance Update:
   - Once the user provides the necessary information, the system takes care of the rest.
   - It automatically calculates the new balance by subtracting the specified amount from the current account balance.
   - The account balance is then immediately updated in the bank's records.

4. Secure and Reliable:
   - The system ensures that all transactions are processed securely and accurately.
   - It interacts directly with the bank's database to retrieve and update account information.

5. User Benefits:
   - Quick and easy way to manage account balances
   - Reduces the need for manual calculations or visiting a bank branch
   - Provides a foundation for various financial operations like bill payments or fund transfers

This feature streamlines the process of adjusting account balances, making it easier for users to manage their finances efficiently and conveniently.

## Class Summary

 
 ### Method Summary
 |  Modifier and Type |  Method and Args |
 | -------- | ------- |
 | public void | Deduct (int fromAccount, int amount) |

 ### Technical Explanation

**Code Summary for Documentation:**

This code defines a web service named `WebServiceDeduct` that provides a method for deducting an amount from a bank account. The `Deduct` method takes two parameters: `fromAccount` (the account number) and `amount` (the amount to deduct).

The service connects to a SQL Server database named "BillionBank" using integrated security. It performs the following operations:

1. Establishes a database connection.
2. Queries the current balance of the specified account.
3. Calculates the new balance by subtracting the deduction amount.
4. Updates the account balance in the database.

The code uses parameterized queries to prevent SQL injection attacks. It first retrieves the current balance using a SELECT query, then updates the balance using an UPDATE query. Both queries use parameters to safely handle user input.

The service is designed to be consumed by other applications, allowing them to perform deductions on bank accounts. It's important to note that this implementation doesn't include error handling or transaction management, which would be crucial in a production environment.

The web service is configured with a namespace of "http://tempuri.org/" and conforms to the WS-I Basic Profile 1.1. It's marked as not being a toolbox item, indicating it's not intended for direct use in visual designers.

This service represents a critical financial operation and should be thoroughly tested and secured before deployment. Additional features like logging, error handling, and proper authorization should be implemented for a robust production-ready service.

## Method Summary


### Deduct()

**Code Summary for Documentation:**

This code snippet demonstrates database operations using SQL Server in C#. It establishes a connection to a local SQL Server database named "BillionBank" using integrated security. The code performs two main operations:

1. Querying an account balance:
   - A SELECT query retrieves the balance for a specific account number.
   - The account number is passed as a parameter to prevent SQL injection.
   - The balance is stored in an integer variable.

2. Updating the account balance:
   - An UPDATE query modifies the balance of the specified account.
   - The new balance is calculated by subtracting a given amount from the current balance.
   - Parameters are used for the account number and the new balance amount.

The code utilizes SqlConnection for database connectivity, SqlCommand for executing SQL queries, and SqlDataReader for reading query results. It demonstrates proper use of parameterized queries to enhance security and prevent SQL injection vulnerabilities.

The connection is opened at the beginning of the operations and closed at the end, ensuring proper resource management. The code showcases how to add parameters to SQL commands, execute different types of queries (SELECT and UPDATE), and handle query results.

This implementation is part of a banking system, specifically handling balance retrieval and updates for account transactions. It's important to note that error handling and transaction management are not included in this snippet and should be implemented in a production environment to ensure data integrity and handle potential exceptions.

## Diagrams

### Sequence Diagram

![Sequence Diagram](<WebServiceDeduct.asmx_sequence-diagram.png>)

### Activity Diagram

![Activity Diagram](<WebServiceDeduct.asmx_activity-diagram.png>)

## Review

## Code Review Summary

### Issues and Recommendations:

1. **Connection String Handling:**
   - The connection string is hardcoded, which is a security risk.
   - Recommendation: Move the connection string to a configuration file or use environment variables.

2. **Resource Management:**
   - The `SqlConnection` and `SqlDataReader` are not properly disposed.
   - Recommendation: Use `using` statements for proper resource disposal.

3. **Error Handling:**
   - There's no exception handling or error checking.
   - Recommendation: Implement try-catch blocks and proper error handling.

4. **Transaction Management:**
   - No transaction is used for the update operation.
   - Recommendation: Implement a transaction to ensure data integrity.

5. **Unnecessary Query Execution:**
   - `ExecuteNonQuery()` is called unnecessarily before `ExecuteScalar()`.
   - Recommendation: Remove the redundant `ExecuteNonQuery()` call.

6. **Potential Race Condition:**
   - The balance is queried and then updated in separate operations, which could lead to race conditions.
   - Recommendation: Use a single atomic update operation or implement proper locking.

7. **Naming Conventions:**
   - Some variable names could be more descriptive (e.g., `connectionString` for a `SqlConnection` object).
   - Recommendation: Use more meaningful names like `connection` instead of `connectionString`.

8. **Input Validation:**
   - There's no validation for the `amount` parameter.
   - Recommendation: Add checks to ensure the amount is positive and doesn't exceed the balance.

9. **Return Value:**
   - The method is void and doesn't return any status or result.
   - Recommendation: Consider returning a status or the new balance.

10. **SQL Injection Prevention:**
    - While parameterized queries are used, which is good, ensure all user inputs are properly sanitized.

### Strengths:

- Use of parameterized queries to prevent SQL injection.
- Separation of concerns with different SQL commands for different operations.

### Potential Bugs:

- Possible negative balance if amount exceeds current balance.
- Potential data inconsistency due to lack of transaction management.

### Performance Bottlenecks:

- Multiple database calls could be optimized into a single operation.

### Security Vulnerabilities:

- Hardcoded connection string exposes database details.
- Lack of proper error handling could expose sensitive information.

### Overall Code Quality Assessment:

5/10 - The code has some good practices like using parameterized queries, but it lacks crucial elements such as proper resource management, error handling, and transaction management. There's significant room for improvement in terms of security, robustness, and adherence to best practices.


