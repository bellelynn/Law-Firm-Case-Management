using LawyerCaseManagement.Models;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows;

namespace LawyerCaseManagement.Services
{
    
    // Case service implementation
    public class CaseService : ICaseService
    {
        private readonly string _filePath;

        public CaseService(string filePath)
        {
            _filePath = filePath;
        }


        // Get all cases and return as a list
        public List<Case> GetCases()
        {
            var cases = new List<Case>();

            if (!File.Exists(_filePath))
            {
                return cases;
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
                        cases.Add(new Case
                        {
                            CaseId = int.Parse(parts[0]),
                            Title = parts[1].Trim(),
                            Description = parts[2].Trim(),
                            Status = parts[3].Trim(),
                            CaseType = parts[4].Trim(),
                            LawyerId = parts[5].Trim(),
                            CaseNumber = parts.Length > 6 ? parts[6].Trim() : $"C{DateTime.Now.Year}{parts[0].PadLeft(4, '0')}",
                            LawyerName = parts.Length > 7 ? parts[7].Trim() : "",
                            CreatedAt = parts.Length > 8 ? DateTime.Parse(parts[8]) : DateTime.Now,
                            UpdatedAt = parts.Length > 9 ? DateTime.Parse(parts[9]) : DateTime.Now
                        });
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error reading cases: {ex.Message}", "Error",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }

            return cases;
        }


        // Get cases for a specific lawyer
        public List<Case> GetMyCases(string lawyerId)
        {
            return GetCases()
                .Where(c => c.LawyerId == lawyerId)
                .OrderByDescending(c => c.UpdatedAt)
                .ToList();
        }


        // Search cases by keyword, lawyer ID, and case type--using linq and lambda expressions
        public List<Case> SearchCases(string keyword, string lawyerId = null, string caseType = null)
        {
            var allCases = GetCases();
            var query = allCases.AsQueryable();

            // Search by keyword in title, description, lawyer name, or case number
            if (!string.IsNullOrWhiteSpace(keyword))
            {
                keyword = keyword.ToLower();
                query = query.Where(c =>
                    c.Title.ToLower().Contains(keyword) ||
                    c.Description.ToLower().Contains(keyword) ||
                    c.LawyerName.ToLower().Contains(keyword) ||
                    c.CaseNumber.ToLower().Contains(keyword));
            }

            // Filter by lawyer ID
            if (!string.IsNullOrWhiteSpace(lawyerId))
            {
                query = query.Where(c => c.LawyerId == lawyerId);
            }

            // Filter by case type
            if (!string.IsNullOrWhiteSpace(caseType))
            {
                query = query.Where(c => c.CaseType == caseType);
            }

            return query.OrderByDescending(c => c.UpdatedAt).ToList();
        }


        // Get case by ID
        public Case GetCaseById(int caseId)
        {
            return GetCases().FirstOrDefault(c => c.CaseId == caseId);
        }

        // Create a new case
        public bool CreateCase(Case newCase)
        {
            try
            {
                if (!newCase.Validate())
                {
                    return false;
                }

                var cases = GetCases();

                // Create a new CaseId
                newCase.CaseId = cases.Any() ? cases.Max(c => c.CaseId) + 1 : 1;

                // Create a CaseNumber if not provided
                if (string.IsNullOrWhiteSpace(newCase.CaseNumber))
                {
                    newCase.CaseNumber = $"C{DateTime.Now.Year}{newCase.CaseId:D4}";
                }

                newCase.CreatedAt = DateTime.Now;
                newCase.UpdatedAt = DateTime.Now;

                cases.Add(newCase);
                SaveCases(cases);

                return true;
            }
            catch
            {
                return false;
            }
        }

        // Update an existing case
        public bool UpdateCase(Case updatedCase)
        {
            try
            {
                if (!updatedCase.Validate())
                {
                    return false;
                }

                var cases = GetCases();
                var index = cases.FindIndex(c => c.CaseId == updatedCase.CaseId);

                if (index >= 0)
                {
                    updatedCase.UpdatedAt = DateTime.Now;
                    cases[index] = updatedCase;
                    SaveCases(cases);
                    return true;
                }

                return false;
            }
            catch
            {
                return false;
            }
        }

        // get prioritized cases (e.g., Criminal cases first)
        public List<BaseCase> GetPrioritizedCases()
        {
            return GetCases()
                .Select(c => c.CaseType == "Criminal"
                ? (BaseCase)MapToCriminalCase(c)  // Map to CriminalCase
                : MapToCivilCase(c))
                .OrderByDescending(c => c.GetPriority())
                .ToList();
        }

        private CriminalCase MapToCriminalCase(Case c)
        {
            return new CriminalCase
            {
                CaseId = c.CaseId,
                CaseNumber = c.CaseNumber,
                Title = c.Title,
                Description = c.Description,
                Status = c.Status,
                CaseType = c.CaseType,
                LawyerId = c.LawyerId,
                LawyerName = c.LawyerName
            };
        }

        private CivilCase MapToCivilCase(Case c)
        {
            return new CivilCase
            {
                CaseId = c.CaseId,
                CaseNumber = c.CaseNumber,
                Title = c.Title,
                Description = c.Description,
                Status = c.Status,
                CaseType = c.CaseType,
                LawyerId = c.LawyerId,
                LawyerName = c.LawyerName
            };
        }


        // Get high priority cases (e.g., Criminal cases that are InProgress)
        public List<Case> GetHighPriorityCases()
        {
            // Use Lambda + LINQ expressions to filter and sort
            return GetCases()
                .Where(c => c.Status == "InProgress" && c.CaseType == "Criminal")
                .OrderByDescending(c => c.GetPriority())
                .Take(5)
                .ToList();
        }

        /// <summary>
        /// Save cases to the file
        /// </summary>
        private void SaveCases(List<Case> cases)
        {
            var lines = cases.Select(c =>
                $"{c.CaseId},{c.Title},{c.Description},{c.Status},{c.CaseType},{c.LawyerId},{c.CaseNumber},{c.LawyerName},{c.CreatedAt:yyyy-MM-dd HH:mm:ss},{c.UpdatedAt:yyyy-MM-dd HH:mm:ss}");

            File.WriteAllLines(_filePath, lines, Encoding.UTF8);
        }
    }
}