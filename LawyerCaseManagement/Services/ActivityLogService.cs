using LawyerCaseManagement.Models;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;

namespace LawyerCaseManagement.Services
{
    /// <summary>
    /// Activity log service implementation
    /// </summary>
    public class ActivityLogService : IActivityLogService
    {
        private readonly string _filePath;

        public ActivityLogService(string filePath)
        {
            _filePath = filePath;

            // Make sure directory exists
            var directory = Path.GetDirectoryName(_filePath);
            if (!string.IsNullOrEmpty(directory) && !Directory.Exists(directory))
            {
                Directory.CreateDirectory(directory);
            }

            // Make sure the file exists
            if (!File.Exists(_filePath))
            {
                File.Create(_filePath).Close();
            }
        }

        // Get all activity logs
        public List<ActivityLog> GetLogs()
        {
            var logs = new List<ActivityLog>();

            if (!File.Exists(_filePath))
            {
                return logs;
            }

            try
            {
                var lines = File.ReadAllLines(_filePath, Encoding.UTF8);

                foreach (var line in lines)
                {
                    if (string.IsNullOrWhiteSpace(line)) continue;

                    var parts = line.Split(',');

                    if (parts.Length >= 6)
                    {
                        logs.Add(new ActivityLog
                        {
                            LogId = int.Parse(parts[0]),
                            CaseId = int.Parse(parts[1]),
                            Action = parts[2].Trim(),
                            Description = parts[3].Trim(),
                            PerformedBy = parts[4].Trim(),
                            Timestamp = DateTime.Parse(parts[5].Trim())
                        });
                    }
                }
            }
            catch (Exception ex)
            {
                System.Windows.MessageBox.Show($"Error reading activity logs: {ex.Message}", "Error",
                    System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Error);
            }

            return logs;
        }

        // Get logs by case ID
        public List<ActivityLog> GetLogsByCaseId(int caseId)
        {
            return GetLogs()
                .Where(l => l.CaseId == caseId)
                .OrderByDescending(l => l.Timestamp)
                .ToList();
        }

        // Add a new activity log
        public bool AddLog(ActivityLog log)
        {
            try
            {
                var allLogs = GetLogs();

                // Create next LogId
                log.LogId = allLogs.Any() ? allLogs.Max(l => l.LogId) + 1 : 1;

                // Make sure timestamp is set
                if (log.Timestamp == DateTime.MinValue)
                {
                    log.Timestamp = DateTime.Now;
                }

                // Add to list
                allLogs.Add(log);

                // Save to file
                SaveLogs(allLogs);

                return true;
            }
            catch (Exception ex)
            {
                System.Windows.MessageBox.Show($"Error adding activity log: {ex.Message}", "Error",
                    System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Error);
                return false;
            }
        }

        // Save logs to file
        private void SaveLogs(List<ActivityLog> logs)
        {
            try
            {
                var lines = logs.Select(l =>
                    $"{l.LogId},{l.CaseId},{l.Action},{l.Description},{l.PerformedBy},{l.Timestamp:yyyy-MM-dd HH:mm:ss}");

                File.WriteAllLines(_filePath, lines, Encoding.UTF8);
            }
            catch (Exception ex)
            {
                throw new Exception($"Failed to save activity logs: {ex.Message}");
            }
        }
    }
}