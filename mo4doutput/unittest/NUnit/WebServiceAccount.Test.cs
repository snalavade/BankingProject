


using System;
using System.Data.SqlClient;
using NUnit.Framework;
using Moq;

namespace WebServiceAccount.Tests
{
    [TestFixture]
    public class WebServiceAccountTests
    {
        private WebServiceAccount _webServiceAccount;
        private Mock<SqlConnection> _mockConnection;
        private Mock<SqlCommand> _mockCommand;
        private Mock<SqlDataReader> _mockDataReader;

        [SetUp]
        public void Setup()
        {
            _webServiceAccount = new WebServiceAccount();
            _mockConnection = new Mock<SqlConnection>();
            _mockCommand = new Mock<SqlCommand>();
            _mockDataReader = new Mock<SqlDataReader>();

            _mockConnection.Setup(c => c.Open());
            _mockConnection.Setup(c => c.Close());
            _mockCommand.Setup(c => c.ExecuteReader()).Returns(_mockDataReader.Object);
        }

        [Test]
        public void Account_ValidInput_ExecutesSuccessfully()
        {
            // Arrange
            int accountNumber = 12345;
            string name = "John Doe";
            string date = "2023-05-24";
            int balance = 1000;

            // Act
            Assert.DoesNotThrow(() => _webServiceAccount.Account(accountNumber, name, date, balance));

            // Assert
            _mockConnection.Verify(c => c.Open(), Times.Once);
            _mockCommand.Verify(c => c.ExecuteReader(), Times.Once);
            _mockConnection.Verify(c => c.Close(), Times.Once);
        }

        [Test]
        public void Account_DatabaseConnectionFails_ThrowsException()
        {
            // Arrange
            int accountNumber = 12345;
            string name = "John Doe";
            string date = "2023-05-24";
            int balance = 1000;

            _mockConnection.Setup(c => c.Open()).Throws(new SqlException());

            // Act & Assert
            Assert.Throws<SqlException>(() => _webServiceAccount.Account(accountNumber, name, date, balance));
        }

        [Test]
        public void Account_InvalidInput_ThrowsArgumentException()
        {
            // Arrange
            int accountNumber = -1;
            string name = "";
            string date = "invalid-date";
            int balance = -100;

            // Act & Assert
            Assert.Throws<ArgumentException>(() => _webServiceAccount.Account(accountNumber, name, date, balance));
        }
    }
}


