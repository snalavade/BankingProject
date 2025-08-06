using NUnit.Framework;
using ProjectMVC.Controllers;
using System.Web.Mvc;

namespace ProjectMVCTests
{
    [TestFixture]
    public class AccountControllerTests
    {
        [Test]
        public void Transfer_ReturnsView()
        {
            // Arrange
            var controller = new AccountController();

            // Act
            var result = controller.Transfer() as ViewResult;

            // Assert
            Assert.IsNotNull(result);
        }
    }
}
