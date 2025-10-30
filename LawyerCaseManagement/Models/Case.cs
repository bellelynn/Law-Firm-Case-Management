using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LawyerCaseManagement.Models
{
    // class case
    public class Case
    {
        // Case entity representing a legal case

        public int CaseId { get; set; }
        public string CaseNumber { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string Status { get; set; } = "Created"; // Created, InProgress, UnderReview, Resolved, Closed
        public string CaseType { get; set; } = string.Empty; // Criminal or Civil
        public string LawyerId { get; set; } = string.Empty;
        public string LawyerName { get; set; } = string.Empty; // Lawyer 's name
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public DateTime UpdatedAt { get; set; } = DateTime.Now;

        // Navigation properties
        public Lawyer? Lawyer { get; set; }
        public ICollection<ActivityLog> ActivityLogs { get; set; } = new List<ActivityLog>();

        // Get case information summary
        public string GetCaseInfo()
        {
            string lawyerName = Lawyer?.Name ?? "Unknown Lawyer";
            return $"[{CaseType}] {CaseNumber} - {Title} | Lawyer: {LawyerName} | Lawyer: {lawyerName}";
        }

        // Get case priority
        public int GetPriority()
        {
            // Criminal cases in progress have highest priority
            if (CaseType == "Criminal" && Status == "InProgress")
            {
                return 3;
            }
            else if (Status == "InProgress")
            {
                return 1;
            }
            return 0;
        }

        // Validate case data before creation or update
        public bool Validate()
        {
            if (string.IsNullOrWhiteSpace(Title)) return false;
            if (string.IsNullOrWhiteSpace(LawyerName)) return false;
            if (string.IsNullOrWhiteSpace(CaseType)) return false;
            if (string.IsNullOrWhiteSpace(LawyerId)) return false;
            return true;
        }

    }
}


