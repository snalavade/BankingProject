using NUnit.Framework;
using ProjectMVC.Controllers;
using System.Web.Mvc;

namespace ProjectMVCTests
{
    [TestFixture]
    public class HomeControllerTests
    {
        [Test]
        public void Accounts_ReturnsView()
        {
            // Arrange
            var controller = new HomeController();

            // Act
            var result = controller.Accounts() as ActionResult;

            // Assert
            Assert.IsNotNull(result);
        }
    }
}
