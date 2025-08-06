using NUnit.Framework;
using ProjectMVC.Controllers;
using System.Web.Mvc;

namespace ProjectMVCTests
{
    [TestFixture]
    public class ManageControllerTests
    {
        [Test]
        public void EditProfile_ReturnsView()
        {
            // Arrange
            var controller = new ManageController();

            // Act
            var result = controller.EditProfile() as ViewResult;

            // Assert
            Assert.IsNotNull(result);
        }
    }
}
