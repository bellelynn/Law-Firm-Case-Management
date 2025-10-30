using NUnit.Framework;
using LawyerCaseManagement.Models;
using LawyerCaseManagement.Services;
using System;
using System.IO;
using System.Linq;

namespace LawyerCaseManagement.Tests
{
    [TestFixture]

    // Activity log service unit tests
    // verify the functionality of ActivityLogService methods
    public class ActivityLogServiceTests
    {
        private IActivityLogService _logService;
        private string _testFilePath;

        [SetUp]
        public void Setup()
        {
            _testFilePath = Path.Combine(Path.GetTempPath(), $"test_logs_{Guid.NewGuid()}.txt");
            _logService = new ActivityLogService(_testFilePath);
        }

        [Test]
        public void AddLog_ValidLog_ReturnsTrue()
        {
            // Arrange
            var log = new ActivityLog
            {
                CaseId = 1,
                Action = "Created",
                Description = "Test log",
                PerformedBy = "Test User"
            };

            // Act
            bool result = _logService.AddLog(log);

            // Assert
            Assert.That(result, Is.True);
            Assert.That(log.LogId, Is.GreaterThan(0));
        }

        [Test]
        public void AddLog_AutoGeneratesLogId()
        {
            // Arrange
            var log1 = new ActivityLog
            {
                CaseId = 1,
                Action = "Created",
                Description = "First log",
                PerformedBy = "User A"
            };

            var log2 = new ActivityLog
            {
                CaseId = 1,
                Action = "Updated",
                Description = "Second log",
                PerformedBy = "User A"
            };

            // Act
            _logService.AddLog(log1);
            _logService.AddLog(log2);

            // Assert
            Assert.That(log1.LogId, Is.EqualTo(1));
            Assert.That(log2.LogId, Is.EqualTo(2));
        }

        [Test]
        public void AddLog_AutoSetsTimestamp()
        {
            // Arrange
            var log = new ActivityLog
            {
                CaseId = 1,
                Action = "Created",
                Description = "Test log",
                PerformedBy = "Test User"
                // Timestamp not set
            };

            var beforeAdd = DateTime.Now;

            // Act
            _logService.AddLog(log);

            var afterAdd = DateTime.Now;

            // Assert
            Assert.That(log.Timestamp, Is.GreaterThanOrEqualTo(beforeAdd));
            Assert.That(log.Timestamp, Is.LessThanOrEqualTo(afterAdd));
        }

        [Test]
        public void GetLogsByCaseId_ReturnsCorrectLogs()
        {
            // Arrange
            _logService.AddLog(new ActivityLog
            {
                CaseId = 1,
                Action = "Created",
                Description = "Case 1 created",
                PerformedBy = "User A"
            });

            _logService.AddLog(new ActivityLog
            {
                CaseId = 2,
                Action = "Created",
                Description = "Case 2 created",
                PerformedBy = "User B"
            });

            _logService.AddLog(new ActivityLog
            {
                CaseId = 1,
                Action = "Updated",
                Description = "Case 1 updated",
                PerformedBy = "User A"
            });

            // Act
            var case1Logs = _logService.GetLogsByCaseId(1);

            // Assert
            Assert.That(case1Logs.Count, Is.EqualTo(2));
            Assert.That(case1Logs.All(l => l.CaseId == 1), Is.True);
        }

        [Test]
        public void GetLogsByCaseId_ReturnsOrderedByTimestampDescending()
        {
            // Arrange
            _logService.AddLog(new ActivityLog
            {
                CaseId = 1,
                Action = "Created",
                Description = "First action",
                PerformedBy = "User A",
                Timestamp = DateTime.Now.AddMinutes(-10)
            });

            System.Threading.Thread.Sleep(10); // Ensure different timestamps

            _logService.AddLog(new ActivityLog
            {
                CaseId = 1,
                Action = "Updated",
                Description = "Second action",
                PerformedBy = "User A",
                Timestamp = DateTime.Now.AddMinutes(-5)
            });

            System.Threading.Thread.Sleep(10);

            _logService.AddLog(new ActivityLog
            {
                CaseId = 1,
                Action = "Closed",
                Description = "Third action",
                PerformedBy = "User A",
                Timestamp = DateTime.Now
            });

            // Act
            var logs = _logService.GetLogsByCaseId(1);

            // Assert
            Assert.That(logs.Count, Is.EqualTo(3));
            Assert.That(logs[0].Action, Is.EqualTo("Closed")); // Most recent first
            Assert.That(logs[1].Action, Is.EqualTo("Updated"));
            Assert.That(logs[2].Action, Is.EqualTo("Created")); // Oldest last
        }

        [Test]
        public void GetLogsByCaseId_NonExistentCase_ReturnsEmptyList()
        {
            // Arrange
            _logService.AddLog(new ActivityLog
            {
                CaseId = 1,
                Action = "Created",
                Description = "Case 1 log",
                PerformedBy = "User A"
            });

            // Act
            var logs = _logService.GetLogsByCaseId(999); // Non-existent case

            // Assert
            Assert.That(logs.Count, Is.EqualTo(0));
        }

        [Test]
        public void GetLogs_ReturnsAllLogs()
        {
            // Arrange
            _logService.AddLog(new ActivityLog
            {
                CaseId = 1,
                Action = "Created",
                Description = "Case 1 log",
                PerformedBy = "User A"
            });

            _logService.AddLog(new ActivityLog
            {
                CaseId = 2,
                Action = "Created",
                Description = "Case 2 log",
                PerformedBy = "User B"
            });

            _logService.AddLog(new ActivityLog
            {
                CaseId = 3,
                Action = "Updated",
                Description = "Case 3 log",
                PerformedBy = "User C"
            });

            // Act
            var allLogs = _logService.GetLogs();

            // Assert
            Assert.That(allLogs.Count, Is.EqualTo(3));
        }

        [TearDown]
        public void Cleanup()
        {
            try
            {
                if (File.Exists(_testFilePath))
                {
                    File.Delete(_testFilePath);
                }
            }
            catch
            {
                // Ignore cleanup errors
            }
        }
    }
}