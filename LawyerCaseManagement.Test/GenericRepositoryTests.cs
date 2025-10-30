using NUnit.Framework;
using LawyerCaseManagement.Models;
using LawyerCaseManagement.Services;
using System.Linq;

namespace LawyerCaseManagement.Tests
{
    [TestFixture]

    // Generic repository unit tests
    // verify the functionality of GenericRepository methods
    public class GenericRepositoryTests
    {
        [Test]
        public void Add_SingleItem_ItemAddedSuccessfully()
        {
            // Arrange
            var repository = new GenericRepository<Case>();
            var testCase = new Case
            {
                CaseId = 1,
                Title = "Test Case",
                LawyerName = "John Doe",
                CaseType = "Civil",
                LawyerId = "1"
            };

            // Act
            repository.Add(testCase);
            var result = repository.GetAll();

            // Assert
            Assert.That(result.Count, Is.EqualTo(1));
            Assert.That(result[0].Title, Is.EqualTo("Test Case"));
        }

        [Test]
        public void Add_MultipleItems_AllItemsAdded()
        {
            // Arrange
            var repository = new GenericRepository<Case>();

            repository.Add(new Case { CaseId = 1, Title = "Case 1", LawyerName = "Lawyer A", CaseType = "Civil", LawyerId = "1" });
            repository.Add(new Case { CaseId = 2, Title = "Case 2", LawyerName = "Lawyer B", CaseType = "Criminal", LawyerId = "2" });
            repository.Add(new Case { CaseId = 3, Title = "Case 3", LawyerName = "Lawyer C", CaseType = "Civil", LawyerId = "3" });

            // Act
            var allItems = repository.GetAll();

            // Assert
            Assert.That(allItems.Count, Is.EqualTo(3));
        }

        [Test]
        public void GetById_ExistingItem_ReturnsCorrectItem()
        {
            // Arrange
            var repository = new GenericRepository<Case>();
            repository.Add(new Case { CaseId = 1, Title = "Case 1", LawyerName = "Lawyer A", CaseType = "Civil", LawyerId = "1" });
            repository.Add(new Case { CaseId = 2, Title = "Case 2", LawyerName = "Lawyer B", CaseType = "Criminal", LawyerId = "2" });

            // Act
            var result = repository.GetById(c => c.CaseId == 2);

            // Assert
            Assert.That(result, Is.Not.Null);
            Assert.That(result.CaseId, Is.EqualTo(2));
            Assert.That(result.Title, Is.EqualTo("Case 2"));
        }

        [Test]
        public void GetById_NonExistentItem_ReturnsNull()
        {
            // Arrange
            var repository = new GenericRepository<Case>();
            repository.Add(new Case { CaseId = 1, Title = "Case 1", LawyerName = "Lawyer A", CaseType = "Civil", LawyerId = "1" });

            // Act
            var result = repository.GetById(c => c.CaseId == 999);

            // Assert
            Assert.That(result, Is.Null);
        }

        [Test]
        public void Remove_ExistingItem_ReturnsTrue()
        {
            // Arrange
            var repository = new GenericRepository<Case>();
            repository.Add(new Case { CaseId = 1, Title = "Case 1", LawyerName = "Lawyer A", CaseType = "Civil", LawyerId = "1" });
            repository.Add(new Case { CaseId = 2, Title = "Case 2", LawyerName = "Lawyer B", CaseType = "Criminal", LawyerId = "2" });

            // Act
            bool removed = repository.Remove(c => c.CaseId == 1);
            var remaining = repository.GetAll();

            // Assert
            Assert.That(removed, Is.True);
            Assert.That(remaining.Count, Is.EqualTo(1));
            Assert.That(remaining[0].CaseId, Is.EqualTo(2));
        }

        [Test]
        public void Remove_NonExistentItem_ReturnsFalse()
        {
            // Arrange
            var repository = new GenericRepository<Case>();
            repository.Add(new Case { CaseId = 1, Title = "Case 1", LawyerName = "Lawyer A", CaseType = "Civil", LawyerId = "1" });

            // Act
            bool removed = repository.Remove(c => c.CaseId == 999);

            // Assert
            Assert.That(removed, Is.False);
            Assert.That(repository.GetAll().Count, Is.EqualTo(1));
        }

        [Test]
        public void GenericRepository_WorksWithDifferentTypes()
        {
            // Arrange - Test with Lawyer type
            var lawyerRepository = new GenericRepository<Lawyer>();
            lawyerRepository.Add(new Lawyer { LawyerId = 1, Name = "John Doe", Username = "john", Password = "pass123" });
            lawyerRepository.Add(new Lawyer { LawyerId = 2, Name = "Jane Smith", Username = "jane", Password = "pass456" });

            // Act
            var allLawyers = lawyerRepository.GetAll();
            var specificLawyer = lawyerRepository.GetById(l => l.Username == "jane");

            // Assert
            Assert.That(allLawyers.Count, Is.EqualTo(2));
            Assert.That(specificLawyer, Is.Not.Null);
            Assert.That(specificLawyer.Name, Is.EqualTo("Jane Smith"));
        }

        [Test]
        public void GenericRepository_WorksWithActivityLog()
        {
            // Arrange - Test with ActivityLog type
            var logRepository = new GenericRepository<ActivityLog>();
            logRepository.Add(new ActivityLog
            {
                LogId = 1,
                CaseId = 1,
                Action = "Created",
                Description = "Case created",
                PerformedBy = "User A"
            });

            // Act
            var logs = logRepository.GetAll();
            var specificLog = logRepository.GetById(l => l.Action == "Created");

            // Assert
            Assert.That(logs.Count, Is.EqualTo(1));
            Assert.That(specificLog, Is.Not.Null);
            Assert.That(specificLog.CaseId, Is.EqualTo(1));
        }

        [Test]
        public void GetAll_EmptyRepository_ReturnsEmptyList()
        {
            // Arrange
            var repository = new GenericRepository<Case>();

            // Act
            var result = repository.GetAll();

            // Assert
            Assert.That(result, Is.Not.Null);
            Assert.That(result.Count, Is.EqualTo(0));
        }
    }
}