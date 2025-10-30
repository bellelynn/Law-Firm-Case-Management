using NUnit.Framework;
using LawyerCaseManagement.Models;
using LawyerCaseManagement.Services;
using System;
using System.IO;
using System.Text;

namespace LawyerCaseManagement.Tests
{
    [TestFixture]

    // Authentication service unit tests
    // verify the functionality of AuthenticationService methods

    public class AuthenticationServiceTests
    {
        private IAuthenticationService _authService;
        private string _testFilePath;

        [SetUp]
        public void Setup()
        {
            // Create temporary test file with sample lawyer data
            _testFilePath = Path.Combine(Path.GetTempPath(), $"test_lawyers_{Guid.NewGuid()}.txt");

            // Write test data
            var testData = new[]
            {
                "1,Zhang Wei,zhang,password123",
                "2,Li Na,li,password456",
                "3,Wang Qiang,wang,password789"
            };

            File.WriteAllLines(_testFilePath, testData, new UTF8Encoding(false));

            _authService = new AuthenticationService(_testFilePath);
        }

        [Test]
        public void Authenticate_ValidCredentials_ReturnsLawyer()
        {
            // Act
            var lawyer = _authService.Authenticate("zhang", "password123");

            // Assert
            Assert.That(lawyer, Is.Not.Null);
            Assert.That(lawyer.LawyerId, Is.EqualTo(1));
            Assert.That(lawyer.Name, Is.EqualTo("Zhang Wei"));
            Assert.That(lawyer.Username, Is.EqualTo("zhang"));
        }

        [Test]
        public void Authenticate_InvalidUsername_ReturnsNull()
        {
            
            var lawyer = _authService.Authenticate("invalid_user", "password123");


            Assert.That(lawyer, Is.Null);
        }

        [Test]
        public void Authenticate_InvalidPassword_ReturnsNull()
        {
            
            var lawyer = _authService.Authenticate("zhang", "wrong_password");

            
            Assert.That(lawyer, Is.Null);
        }

        [Test]
        public void Authenticate_EmptyUsername_ReturnsNull()
        {
            
            var lawyer = _authService.Authenticate("", "password123");

            
            Assert.That(lawyer, Is.Null);
        }

        [Test]
        public void Authenticate_EmptyPassword_ReturnsNull()
        {
            
            var lawyer = _authService.Authenticate("zhang", "");

            
            Assert.That(lawyer, Is.Null);
        }

        [Test]
        public void Authenticate_DifferentLawyer_ReturnsCorrectLawyer()
        {
            
            var lawyer = _authService.Authenticate("li", "password456");

            
            Assert.That(lawyer, Is.Not.Null);
            Assert.That(lawyer.LawyerId, Is.EqualTo(2));
            Assert.That(lawyer.Name, Is.EqualTo("Li Na"));
        }

        [TearDown]
        public void Cleanup()
        {
            if (File.Exists(_testFilePath))
            {
                File.Delete(_testFilePath);
            }
        }
    }
}