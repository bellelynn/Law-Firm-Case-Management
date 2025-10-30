using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.NetworkInformation;
using System.Text;
using System.Threading.Tasks;
using LawyerCaseManagement.Models;

namespace LawyerCaseManagement.Services
{
    // Define authentication service interface
    public interface IAuthenticationService
    {
        Lawyer Authenticate(string username, string password);
    }
}
