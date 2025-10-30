using System.Collections.Generic;
using LawyerCaseManagement.Models;

namespace LawyerCaseManagement.Services
{
    /// <summary>
    /// Activity log service interface
    /// </summary>
    public interface IActivityLogService
    {
        // Get all activity logs
        List<ActivityLog> GetLogs();

        // Apply case ID to get activity logs
        List<ActivityLog> GetLogsByCaseId(int caseId);

        // Add activity log
        bool AddLog(ActivityLog log);
    }
}