using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LawyerCaseManagement.Models
{
    // Abstract BaseCase class representing common properties and methods for different case types.
    public abstract class BaseCase
    {
        public int CaseId { get; set; }
        public string CaseNumber { get; set; }
        public string Title { get; set; }
        public string CaseType { get; set; }
        public string LawyerName { get; set; }
        public string Status { get; set; }
        public string? Description { get; set; }
        public string LawyerId { get; set; } = string.Empty;

        // Virtual method: Get case information summary - can be overridden by subclasses
        public virtual string GetCaseInfo()
        {
            return $"[{CaseType}] {CaseNumber} - {Title} (客户: {LawyerName})";
        }

        // Virtual method: Get case priority - can be overridden by subclasses
        public virtual int GetPriority()
        {
            return Status == "InProgress" ? 1 : 0;
        }
    }
}

