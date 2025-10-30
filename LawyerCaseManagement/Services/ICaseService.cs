using System.Collections.Generic;
using LawyerCaseManagement.Models;

namespace LawyerCaseManagement.Services
{

    // Case service interface
    public interface ICaseService
    {
        // Query operations
        List<Case> GetCases();
        List<Case> GetMyCases(string lawyerId);
        List<Case> SearchCases(string keyword, string lawyerId = null, string caseType = null);
        Case GetCaseById(int caseId);

        // CRUD operations
        bool CreateCase(Case newCase);
        bool UpdateCase(Case updatedCase);

        // Case prioritization operations
        List<BaseCase> GetPrioritizedCases();
        List<Case> GetHighPriorityCases();
    }
}