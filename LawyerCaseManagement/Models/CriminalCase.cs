using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LawyerCaseManagement.Models
{
    public class CriminalCase : BaseCase
    {
        // Override GetPriority to assign higher priority for criminal cases
        public override int GetPriority()
        {
            return Status == "InProgress" ? 3 : 0;
        }

        public override string GetCaseInfo()
        {
            return $"[Criminal] {CaseNumber} - {Title} | Lawyer: {LawyerName}";
        }
    }
}
