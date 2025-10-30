using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LawyerCaseManagement.Models
{
    public class ActivityLog
    {
        // Activity log entity
        public int LogId { get; set; }
        public int CaseId { get; set; }
        public string Action { get; set; }
        public string Description { get; set; }
        public string PerformedBy { get; set; }
        public DateTime Timestamp { get; set; }
    }
}
