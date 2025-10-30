using System;
using System.IO;

namespace LawyerCaseManagement.Data  
{
    
    /// Static helper class for managing file storage paths and ensuring data files exist.
    public static class FileStorageHelper
    {
        // Data folder path
        private static readonly string DataDirectory = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Data");

        // Data file paths
        public static readonly string LawyersFile = Path.Combine(DataDirectory, "lawyers.txt");
        public static readonly string CasesFile = Path.Combine(DataDirectory, "cases.txt");
        public static readonly string ActivityLogsFile = Path.Combine(DataDirectory, "activity_logs.txt");


        // Static constructor to ensure data files exist
        static FileStorageHelper()
        {
            // Make sure the data directory exists
            if (!Directory.Exists(DataDirectory))
            {
                Directory.CreateDirectory(DataDirectory);
            }

            // Make sure each data file exists
            EnsureFileExists(LawyersFile);
            EnsureFileExists(CasesFile);
            EnsureFileExists(ActivityLogsFile);
        }

        // Makes sure a file exists; if not, creates it.
        private static void EnsureFileExists(string filePath)
        {
            if (!File.Exists(filePath))
            {
                File.Create(filePath).Dispose();
            }
        }

        // Gets the full file path for a given file name in the data directory.
        public static string GetFilePath(string fileName)
        {
            return Path.Combine(DataDirectory, fileName);
        }

        // Checks if the data directory exists
        public static bool DataDirectoryExists()
        {
            return Directory.Exists(DataDirectory);
        }

        // Gets the data directory path
        public static string GetDataDirectory()
        {
            return DataDirectory;
        }
    }
}