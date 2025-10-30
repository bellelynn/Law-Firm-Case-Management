using LawyerCaseManagement.Models;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace LawyerCaseManagement.Services
{
    // Authentication service class, implementing the IAuthenticationService interface
    public class AuthenticationService : IAuthenticationService
    {
        private readonly string _filePath;
        
        public AuthenticationService(string filePath) { 
            _filePath = filePath;
        }

        // Authenticates a lawyer by comparing input credentials to stored records.
        public Lawyer Authenticate(string username, string password) {

            var lines = File.ReadAllLines(_filePath, new UTF8Encoding(false));

            foreach (var line in lines)
            {
                var parts = line.Split(',');

                if (parts.Length == 4)
                {
                    string fileUsername = parts[2].Trim();
                    string filePassword = parts[3].Trim();

                    if (fileUsername == username && filePassword == password)
                    {
                        return new Lawyer
                        {
                            LawyerId = int.Parse(parts[0]),
                            Name = parts[1],
                            Username = fileUsername,
                            Password = filePassword

                        };
                    }
                }
            }

            return null; //Verification failed
        }
    }
}
