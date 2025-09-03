


// BEGIN GENERATED CODE BY ATOS POLARIS AI FOR DEVELOPMENT ON 8/26/2025, 7:19:00 PM

using NUnit.Framework;
using Moq;
using System;
using System.IO;

[TestFixture]
public class TransactionServiceTests
{
    private TransactionService _transactionService;
    private Mock<DatabaseService> _mockDatabaseService;
    private Mock<FileService> _mockFileService;

    [SetUp]
    public void Setup()
    {
        _mockDatabaseService = new Mock<DatabaseService>();
        _mockFileService = new Mock<FileService>();
        _transactionService = new TransactionService(_mockDatabaseService.Object, _mockFileService.Object);
    }

    [Test]
    public void AddTransaction_ValidInput_SavesAndLogsTransaction()
    {
        // Arrange
        int toAccount = 123;
        int fromAccount = 456;
        int amount = 100;
        string user = "TestUser";

        // Act
        _transactionService.AddTransaction(toAccount, fromAccount, amount, user);

        // Assert
        _mockDatabaseService.Verify(x => x.SaveTransaction(It.IsAny<Transaction>()), Times.Once);
        _mockFileService.Verify(x => x.LogTransaction(It.IsAny<Transaction>()), Times.Once);
    }

    [Test]
    public void AddTransaction_DatabaseServiceThrowsException_ExceptionIsRethrown()
    {
        // Arrange
        int toAccount = 123;
        int fromAccount = 456;
        int amount = 100;
        string user = "TestUser";

        _mockDatabaseService.Setup(x => x.SaveTransaction(It.IsAny<Transaction>()))
            .Throws(new Exception("Database error"));

        // Act & Assert
        Assert.Throws<Exception>(() => _transactionService.AddTransaction(toAccount, fromAccount, amount, user));
        _mockFileService.Verify(x => x.LogTransaction(It.IsAny<Transaction>()), Times.Never);
    }

    [Test]
    public void AddTransaction_FileServiceThrowsException_ExceptionIsRethrown()
    {
        // Arrange
        int toAccount = 123;
        int fromAccount = 456;
        int amount = 100;
        string user = "TestUser";

        _mockFileService.Setup(x => x.LogTransaction(It.IsAny<Transaction>()))
            .Throws(new IOException("File error"));

        // Act & Assert
        Assert.Throws<IOException>(() => _transactionService.AddTransaction(toAccount, fromAccount, amount, user));
        _mockDatabaseService.Verify(x => x.SaveTransaction(It.IsAny<Transaction>()), Times.Once);
    }
}

// Helper class to make the original code testable
public class TransactionService
{
    private readonly DatabaseService _databaseService;
    private readonly FileService _fileService;

    public TransactionService(DatabaseService databaseService, FileService fileService)
    {
        _databaseService = databaseService;
        _fileService = fileService;
    }

    [WebMethod]
    public void AddTransaction(int toAccount, int fromAccount, int amount, string user)
    {
        var transaction = new Transaction(toAccount, fromAccount, amount, user);

        try
        {
            _databaseService.SaveTransaction(transaction);
            _fileService.LogTransaction(transaction);
        }
        catch (Exception ex)
        {
            // Log the exception
            throw;
        }
    }
}

// END GENERATED CODE BY ATOS POLARIS AI FOR DEVELOPMENT


This unit test code covers the `AddTransaction` method, including exception handling and various scenarios. It uses Moq for mocking dependencies and NUnit for assertions and test structure.

