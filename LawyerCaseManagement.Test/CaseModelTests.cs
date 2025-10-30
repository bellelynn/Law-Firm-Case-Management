using NUnit.Framework;
using LawyerCaseManagement.Models;

namespace LawyerCaseManagement.Tests
{
    [TestFixture]

    // Case model unit tests
    // verify the functionality of Case model methods

    public class CaseModelTests
    {
        [Test]
        public void Validate_ValidCase_ReturnsTrue()
        {
            // Arrange
            var validCase = new Case
            {
                Title = "Test Case",
                LawyerName = "John Doe",
                CaseType = "Civil",
                LawyerId = "1"
            };

            // Act
            bool result = validCase.Validate();

            // Assert
            Assert.That(result, Is.True);
        }

        [Test]
        public void Validate_EmptyTitle_ReturnsFalse()
        {
            // Arrange
            var caseWithEmptyTitle = new Case
            {
                Title = "",
                LawyerName = "John Doe",
                CaseType = "Civil",
                LawyerId = "1"
            };

            // Act
            bool result = caseWithEmptyTitle.Validate();

            // Assert
            Assert.That(result, Is.False);
        }

        [Test]
        public void Validate_EmptyLawyerName_ReturnsFalse()
        {
            // Arrange
            var caseWithEmptyLawyer = new Case
            {
                Title = "Test Case",
                LawyerName = "",
                CaseType = "Civil",
                LawyerId = "1"
            };

            // Act
            bool result = caseWithEmptyLawyer.Validate();

            // Assert
            Assert.That(result, Is.False);
        }

        [Test]
        public void Validate_EmptyCaseType_ReturnsFalse()
        {
            // Arrange
            var caseWithEmptyType = new Case
            {
                Title = "Test Case",
                LawyerName = "John Doe",
                CaseType = "",
                LawyerId = "1"
            };

            // Act
            bool result = caseWithEmptyType.Validate();

            // Assert
            Assert.That(result, Is.False);
        }

        [Test]
        public void Validate_EmptyLawyerId_ReturnsFalse()
        {
            // Arrange
            var caseWithEmptyLawyerId = new Case
            {
                Title = "Test Case",
                LawyerName = "John Doe",
                CaseType = "Civil",
                LawyerId = ""
            };

            // Act
            bool result = caseWithEmptyLawyerId.Validate();

            // Assert
            Assert.That(result, Is.False);
        }

        [Test]
        public void GetPriority_CriminalInProgress_Returns3()
        {
            // Arrange
            var criminalCase = new Case
            {
                CaseType = "Criminal",
                Status = "InProgress"
            };

            // Act
            int priority = criminalCase.GetPriority();

            // Assert
            Assert.That(priority, Is.EqualTo(3));
        }

        [Test]
        public void GetPriority_CivilInProgress_Returns1()
        {
            // Arrange
            var civilCase = new Case
            {
                CaseType = "Civil",
                Status = "InProgress"
            };

            // Act
            int priority = civilCase.GetPriority();

            // Assert
            Assert.That(priority, Is.EqualTo(1));
        }

        [Test]
        public void GetPriority_ClosedCase_Returns0()
        {
            // Arrange
            var closedCase = new Case
            {
                CaseType = "Criminal",
                Status = "Closed"
            };

            // Act
            int priority = closedCase.GetPriority();

            // Assert
            Assert.That(priority, Is.EqualTo(0));
        }

        [Test]
        public void GetPriority_CivilClosed_Returns0()
        {
            // Arrange
            var civilClosed = new Case
            {
                CaseType = "Civil",
                Status = "Closed"
            };

            // Act
            int priority = civilClosed.GetPriority();

            // Assert
            Assert.That(priority, Is.EqualTo(0));
        }

        [Test]
        public void GetCaseInfo_ReturnsFormattedString()
        {
            // Arrange
            var testCase = new Case
            {
                CaseType = "Criminal",
                CaseNumber = "C20240001",
                Title = "Test Case",
                LawyerName = "John Doe"
            };

            // Act
            string info = testCase.GetCaseInfo();

            // Assert
            Assert.That(info, Does.Contain("Criminal"));
            Assert.That(info, Does.Contain("C20240001"));
            Assert.That(info, Does.Contain("Test Case"));
        }
    }
}