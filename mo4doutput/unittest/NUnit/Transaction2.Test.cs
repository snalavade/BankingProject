"Here's the NUnit test case code for the `Transaction` class:

**Response Code**


using NUnit.Framework;
using System;

[TestFixture]
public class TransactionTests
{
    [Test]
    public void Transaction_Constructor_SetsPropertiesCorrectly()
    {
        // Arrange
        int toAccount = 123456;
        int fromAccount = 789012;
        int amount = 1000;
        string user = "John Doe";

        // Act
        var transaction = new Transaction(toAccount, fromAccount, amount, user);

        // Assert
        Assert.AreEqual(toAccount, transaction.ToAccount);
        Assert.AreEqual(fromAccount, transaction.FromAccount);
        Assert.AreEqual(amount, transaction.Amount);
        Assert.AreEqual(user, transaction.User);
        Assert.That(transaction.Date, Is.Not.Null.And.Not.Empty);

        // Verify the date format
        DateTime parsedDate;
        Assert.IsTrue(DateTime.TryParseExact(transaction.Date, "yyyy-MM-dd HH:mm:ss", null, System.Globalization.DateTimeStyles.None, out parsedDate));
    }

    [Test]
    public void Transaction_Constructor_WithNegativeAmount_ThrowsArgumentException()
    {
        // Arrange
        int toAccount = 123456;
        int fromAccount = 789012;
        int negativeAmount = -1000;
        string user = "John Doe";

        // Act & Assert
        Assert.Throws<ArgumentException>(() => new Transaction(toAccount, fromAccount, negativeAmount, user));
    }

    [Test]
    public void Transaction_Constructor_WithNullUser_ThrowsArgumentNullException()
    {
        // Arrange
        int toAccount = 123456;
        int fromAccount = 789012;
        int amount = 1000;
        string nullUser = null;

        // Act & Assert
        Assert.Throws<ArgumentNullException>(() => new Transaction(toAccount, fromAccount, amount, nullUser));
    }
}


This test class includes three test methods:

1. `Transaction_Constructor_SetsPropertiesCorrectly`: Verifies that the constructor sets all properties correctly, including the date format.
2. `Transaction_Constructor_WithNegativeAmount_ThrowsArgumentException`: Checks if the constructor throws an `ArgumentException` when a negative amount is provided.
3. `Transaction_Constructor_WithNullUser_ThrowsArgumentNullException`: Ensures that the constructor throws an `ArgumentNullException` when a null user is provided.

Note that the last two tests assume that the `Transaction` class should validate its input parameters. If these validations are not implemented in the actual `Transaction` class, you may need to adjust or remove these tests accordingly.

