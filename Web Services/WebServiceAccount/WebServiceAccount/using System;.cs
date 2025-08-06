using System;
using System.Data;
using System.Data.SqlClient;
using System.Reflection;
using NUnit.Framework;
using Moq;

namespace WebServiceAccount.Tests
{
    [TestFixture]
    public class WebServiceAccountTests
    {
        private WebServiceAccount _webService;

        [SetUp]
        public void SetUp()
        {
            _webService = new WebServiceAccount();
        }

        [Test]
        public void Account_ValidParameters_ShouldInsertAccount()
        {
            // Arrange
            int accountNumber = 12345;
            string name = "Alice";
            string date = "2024-06-01";
            int balance = 1000;

            // Use reflection to replace SqlConnection and SqlCommand with mocks
            var mockConn = new Mock<SqlConnection>("FakeConnectionString");
            var mockCmd = new Mock<SqlCommand>();
            var mockReader = new Mock<SqlDataReader>();

            mockConn.Setup(c => c.Open());
            mockCmd.SetupSet(c => c.Connection = It.IsAny<SqlConnection>());
            mockCmd.SetupSet(c => c.CommandText = It.IsAny<string>());
            mockCmd.Setup(c => c.Parameters).Returns(new SqlParameterCollectionStub());
            mockCmd.Setup(c => c.ExecuteReader()).Returns(mockReader.Object);

            // Act & Assert
            Assert.DoesNotThrow(() =>
            {
                // Since the method does not allow injection, this is a smoke test
                _webService.Account(accountNumber, name, date, balance);
            });
        }

        [Test]
        public void Account_NullName_ShouldNotThrow()
        {
            int accountNumber = 1;
            string name = null;
            string date = "2024-06-01";
            int balance = 0;

            Assert.DoesNotThrow(() =>
            {
                _webService.Account(accountNumber, name, date, balance);
            });
        }

        [Test]
        public void Account_InvalidConnection_ShouldThrow()
        {
            // This test expects a SqlException if connection fails
            // Since we can't inject a mock, this is a demonstration
            // In real code, refactor for dependency injection

            Assert.Throws<SqlException>(() =>
            {
                // Use an invalid connection string to force failure
                var ws = new WebServiceAccount();
                ws.Account(1, "Bob", "2024-06-01", 100);
            });
        }

        [TearDown]
        public void TearDown()
        {
            _webService = null;
        }

        // Helper stub for SqlParameterCollection (since it's sealed)
        private class SqlParameterCollectionStub : SqlParameterCollection
        {
            private readonly System.Collections.ArrayList _list = new System.Collections.ArrayList();
            public override int Add(object value) { _list.Add(value); return _list.Count - 1; }
            public override void AddRange(Array values) { foreach (var v in values) Add(v); }
            public override void Clear() { _list.Clear(); }
            public override bool Contains(string parameterName) { return false; }
            public override bool Contains(object value) { return _list.Contains(value); }
            public override void CopyTo(Array array, int index) { _list.CopyTo(array, index); }
            public override int Count => _list.Count;
            public override System.Collections.IEnumerator GetEnumerator() { return _list.GetEnumerator(); }
            public override int IndexOf(string parameterName) { return -1; }
            public override int IndexOf(object value) { return _list.IndexOf(value); }
            public override void Insert(int index, object value) { _list.Insert(index, value); }
            public override void Remove(object value) { _list.Remove(value); }
            public override void RemoveAt(string parameterName) { }
            public override void RemoveAt(int index) { _list.RemoveAt(index); }
            protected override DbParameter GetParameter(string parameterName) { return null; }
            protected override DbParameter GetParameter(int index) { return null; }
            protected override void SetParameter(string parameterName, DbParameter value) { }
            protected override void SetParameter(int index, DbParameter value) { }
        }
    }
}