# Technical Document

## Functional Explanation

**Functional Documentation**

**Purpose of the System:**
This system provides a simple and efficient way for users to update their personal information, such as their name, telephone number, email address, and home address. Users can easily keep their profiles current, ensuring that their contact information is accurate and up to date.

**Main Features:**

1. **Profile Update:**
   - Users can enter their new or updated information through a straightforward form.
   - The system allows for changes to any of the following details: name, telephone, email, and address.
   - If users do not have certain information, they can simply leave those fields blank, and the system will handle it appropriately.

2. **User-Friendly Experience:**
   - The process of updating information is designed to be quick and easy, requiring minimal effort from users.
   - Users can update their profiles at any time, ensuring they always have control over their personal information.

3. **Data Handling:**
   - The system ensures that any information that is not provided is effectively managed, so users do not need to worry about missing fields.

**Benefits to Users:**
- By allowing users to update their information easily, the system helps maintain accurate records, which is essential for communication and service delivery.
- Users can feel confident that they will be contacted at the right number or address whenever necessary, enhancing their overall experience with the service.
- The ability to update personal information at their convenience empowers users, giving them ownership of their data.

**Outcome:**
When users submit their updated information, the system processes the changes and ensures that their profiles reflect the most current details. This leads to better communication and fewer issues related to outdated information.

## Class Summary

 
 ### Method Summary
 |  Modifier and Type |  Method and Args |
 | -------- | ------- |
 | public void | Update (string name, string telephone, string email, string address) |

 ### Technical Explanation

**Code Summary for Documentation:** 

The provided C# code defines a web service called `WebServiceUpdate` that facilitates the updating of client profiles in a SQL Server database. This service is part of an ASP.NET application and utilizes the Web Services framework for communication. 

The `Update` method is a public web method that accepts four string parameters: `name`, `telephone`, `email`, and `address`. Upon invocation, the method establishes a connection to the `BillionBank` database located on a local SQL Server instance. The connection is configured to use Windows Authentication.

Within the `Update` method, an SQL command is prepared to update the `Client` table, specifically modifying the `Telephone`, `Email`, and `Address` fields based on the provided `name`. The command employs parameterized queries to prevent SQL injection attacks. 

For each parameter, the method checks if the input is either null or an empty string. If so, it assigns `DBNull.Value` to the corresponding SQL parameter, allowing the database to handle null values appropriately. This ensures that if any of the input fields are not provided, the existing values in the database remain unchanged for those fields.

The method then executes the SQL command using `ExecuteReader`, which is typically used for queries that return data. However, in this context, it is used to execute the update command, which is somewhat unconventional since an `ExecuteNonQuery` would generally be more appropriate for update operations. Finally, the method closes the database connection to free up resources.

This web service is essential for applications requiring client profile management, providing a straightforward interface for modifying user information stored in the database.

## Method Summary


### Update()

**Code Summary for Documentation:**

The provided code snippet establishes a connection to a SQL Server database named "BillionBank" using the `SqlConnection` class. It opens the connection and prepares an SQL command to update client information in the `Client` table. The command is structured to set the `Telephone`, `Email`, and `Address` fields based on the provided input while using a `WHERE` clause to identify which client's information to update based on the `Name` field.

Before executing the update command, the code checks each input parameter (`name`, `telephone`, `email`, and `address`) for null or empty values. If any of these parameters are null or empty, it assigns `DBNull.Value` to the respective SQL command parameter. This ensures that the update reflects the intended changes accurately, whether that means setting a field to a new value or leaving it unchanged.

The command text for the SQL update operation is defined as:
```sql
UPDATE [dbo].[Client] 
SET [Telephone] = @Telephone, [Email] = @Email, [Address] = @Address 
WHERE [Name] = @Name
```
This means that the specified fields will be updated only for the client whose name matches the provided `@Name` parameter.

After preparing the command with the necessary parameters, the code executes the update using `ExecuteReader()`, which runs the command against the database. Finally, the database connection is closed to free up resources.

This code is essential for modifying client profiles in the database while gracefully handling potential null inputs, ensuring robust and error-free database operations.

## Diagrams

### Sequence Diagram

![Sequence Diagram](WebServiceUpdate.asmx_sequence-diagram.png)

### Activity Diagram

![Activity Diagram](WebServiceUpdate.asmx_activity-diagram.png)

## Review

**Code Review Summary**

**Identified Issues:**
1. **SQL Connection Management:** The SQL connection is not properly managed. The connection should be enclosed in a `using` statement to ensure it is closed and disposed of properly, even if an exception occurs.
2. **Potential SQL Injection:** Although parameters are used, the approach of using `DBNull.Value` for empty strings may still lead to unintended behavior. If the `WHERE` clause parameter does not match any records, the operation will not update any rows, which could be misleading.
3. **DataReader Usage:** The `SqlDataReader` is being created but never utilized for reading data. Instead, `ExecuteNonQuery()` should be used since the intention is to update data.
4. **Error Handling:** There is no error handling implemented. Exceptions during database operations should be caught and handled appropriately to avoid application crashes and to provide meaningful feedback to the user.

**Recommendations for Improvement:**
1. Use a `using` statement for `SqlConnection` and `SqlCommand` to ensure they are disposed of properly.
2. Consider returning a status message or boolean indicating whether the update was successful or if no records were updated.
3. Implement error handling using try-catch blocks to gracefully handle exceptions and log errors as necessary.
4. Validate input parameters to ensure they meet expected formats before executing the SQL command to improve security and data integrity.

**Areas of Strength:**
- The use of parameterized queries is a good practice, as it helps prevent SQL injection attacks.
- The overall structure of the web service follows standard practices for ASP.NET web services.

**Potential Bugs:**
- If the `name` parameter is empty or null, the update command will not execute as intended, as it will not match any records.
- If any database operation fails, the current implementation will not provide any feedback, leading to a poor user experience.

**Performance Bottlenecks:**
- The use of `ExecuteReader()` for an update operation is not optimal. `ExecuteNonQuery()` should be used instead, which is designed for executing commands that do not return rows.

**Security Vulnerabilities:**
- While parameterized queries are used, the lack of input validation and error handling can lead to security vulnerabilities. It is important to sanitize inputs and handle exceptions properly.

**Overall Code Quality Assessment:**
On a scale of 1 to 10, the overall code quality is assessed at **4**. The code demonstrates basic functionality and uses good practices such as parameterized queries, but it lacks proper error handling, resource management, and input validation, which are critical for robust and secure application development.

