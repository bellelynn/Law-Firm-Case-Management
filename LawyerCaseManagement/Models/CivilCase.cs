using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LawyerCaseManagement.Models
{
    public class CivilCase : BaseCase
    {
        // Override GetPriority to assign priority based on case status
        public override int GetPriority()
        {
            return Status == "InProgress" ? 1 : 0;
        }

        public override string GetCaseInfo()
        {
            return $"[Civil] {CaseNumber} - {Title} | Lawyer: {LawyerName}";
        }
    }
}
