using NUnit.Framework;
using LawyerCaseManagement.Models;
using LawyerCaseManagement.Services;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace LawyerCaseManagement.Tests
{
    [TestFixture]

    // Case service unit tests
    // Verify the functionality of CaseService methods

    public class CaseServiceTests
    {
        private ICaseService _caseService;
        private string _testFilePath;

        [SetUp]
        public void Setup()
        {
            // Create temporary test file
            _testFilePath = Path.Combine(Path.GetTempPath(), $"test_cases_{Guid.NewGuid()}.txt");
            _caseService = new CaseService(_testFilePath);
        }

        [Test]
        public void CreateCase_ValidCase_ReturnsTrue()
        {
            // Arrange
            var newCase = new Case
            {
                Title = "Test Contract Dispute",
                Description = "Test description",
                LawyerName = "Test Lawyer",
                CaseType = "Civil",
                LawyerId = "1",
                Status = "Created"
            };

            // Act
            bool result = _caseService.CreateCase(newCase);

            // Assert
            Assert.That(result, Is.True, "Case creation should return true");
            Assert.That(newCase.CaseId, Is.GreaterThan(0), "Case ID should be greater than 0");
            Assert.That(newCase.CaseNumber, Is.Not.Empty, "Case number should be auto-generated");
        }

        [Test]
        public void CreateCase_InvalidCase_ReturnsFalse()
        {
            // Arrange
            var invalidCase = new Case
            {
                Title = "", // Invalid: empty title
                CaseType = "Civil",
                LawyerId = "1"
            };

            // Act
            bool result = _caseService.CreateCase(invalidCase);

            // Assert
            Assert.That(result, Is.False, "Creating invalid case should return false");
        }

        [Test]
        public void SearchCases_WithKeyword_ReturnsMatchingCases()
        {
            // Arrange
            var case1 = new Case
            {
                Title = "Contract Dispute",
                Description = "Business contract issue",
                LawyerName = "John Doe",
                CaseType = "Civil",
                LawyerId = "1"
            };

            var case2 = new Case
            {
                Title = "Criminal Case",
                Description = "Theft charges",
                LawyerName = "Jane Smith",
                CaseType = "Criminal",
                LawyerId = "2"
            };

            _caseService.CreateCase(case1);
            _caseService.CreateCase(case2);

            // Act
            var results = _caseService.SearchCases("Contract");

            // Assert
            Assert.That(results.Count, Is.EqualTo(1), "Should find exactly 1 matching case");
            Assert.That(results[0].Title, Is.EqualTo("Contract Dispute"));
        }

        [Test]
        public void SearchCases_ByLawyerId_ReturnsOnlyLawyerCases()
        {
            // Arrange
            _caseService.CreateCase(new Case
            {
                Title = "Case 1",
                LawyerName = "Lawyer A",
                CaseType = "Civil",
                LawyerId = "1"
            });

            _caseService.CreateCase(new Case
            {
                Title = "Case 2",
                LawyerName = "Lawyer B",
                CaseType = "Civil",
                LawyerId = "2"
            });

            _caseService.CreateCase(new Case
            {
                Title = "Case 3",
                LawyerName = "Lawyer A",
                CaseType = "Criminal",
                LawyerId = "1"
            });

            // Act
            var results = _caseService.SearchCases(null, lawyerId: "1");

            // Assert
            Assert.That(results.Count, Is.EqualTo(2), "Lawyer 1 should have 2 cases");
            Assert.That(results.All(c => c.LawyerId == "1"), Is.True, "All cases should belong to lawyer 1");
        }

        [Test]
        public void SearchCases_ByCaseType_ReturnsCorrectType()
        {
            // Arrange
            _caseService.CreateCase(new Case
            {
                Title = "Civil Case 1",
                LawyerName = "Lawyer A",
                CaseType = "Civil",
                LawyerId = "1"
            });

            _caseService.CreateCase(new Case
            {
                Title = "Criminal Case 1",
                LawyerName = "Lawyer B",
                CaseType = "Criminal",
                LawyerId = "2"
            });

            // Act
            var criminalCases = _caseService.SearchCases(null, null, caseType: "Criminal");

            // Assert
            Assert.That(criminalCases.Count, Is.EqualTo(1));
            Assert.That(criminalCases[0].CaseType, Is.EqualTo("Criminal"));
        }

        [Test]
        public void UpdateCase_ValidUpdate_ReturnsTrue()
        {
            // Arrange
            var originalCase = new Case
            {
                Title = "Original Title",
                Description = "Original Description",
                LawyerName = "Test Lawyer",
                CaseType = "Civil",
                LawyerId = "1",
                Status = "Created"
            };

            _caseService.CreateCase(originalCase);
            int caseId = originalCase.CaseId;

            originalCase.Title = "Updated Title";
            originalCase.Status = "InProgress";

            // Act
            bool result = _caseService.UpdateCase(originalCase);

            // Assert
            Assert.That(result, Is.True, "Update should succeed");

            var updatedCase = _caseService.GetCaseById(caseId);
            Assert.That(updatedCase.Title, Is.EqualTo("Updated Title"));
            Assert.That(updatedCase.Status, Is.EqualTo("InProgress"));
        }

        [Test]
        public void GetHighPriorityCases_ReturnsOnlyCriminalInProgress()
        {
            // Arrange
            _caseService.CreateCase(new Case
            {
                Title = "Criminal InProgress",
                LawyerName = "Lawyer A",
                CaseType = "Criminal",
                LawyerId = "1",
                Status = "InProgress"
            });

            _caseService.CreateCase(new Case
            {
                Title = "Criminal Created",
                LawyerName = "Lawyer A",
                CaseType = "Criminal",
                LawyerId = "1",
                Status = "Created"
            });

            _caseService.CreateCase(new Case
            {
                Title = "Civil InProgress",
                LawyerName = "Lawyer B",
                CaseType = "Civil",
                LawyerId = "2",
                Status = "InProgress"
            });

            // Act
            var highPriorityCases = _caseService.GetHighPriorityCases();

            // Assert
            Assert.That(highPriorityCases.Count, Is.EqualTo(1), "Should have only 1 high priority case");
            Assert.That(highPriorityCases[0].CaseType, Is.EqualTo("Criminal"));
            Assert.That(highPriorityCases[0].Status, Is.EqualTo("InProgress"));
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