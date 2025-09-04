//using MongoDB.Bson.IO;
using System.DirectoryServices.AccountManagement;

public class ActiveDirectoryService
    {
        private readonly string _ldapServer;
        private readonly string _domain;

        public ActiveDirectoryService(string ldapServer, string domain)
        {
            _ldapServer = ldapServer;
            _domain = domain;
        }

        public bool ValidateUser(string username, string password)
        {
            try
            {
                using (var context = new PrincipalContext(System.DirectoryServices.AccountManagement.ContextType.Domain, _ldapServer, _domain))
                {
                    return context.ValidateCredentials(username, password);
                }
            }
            catch (Exception ex)
            {
                // Log exception (optional)
                //Console.WriteLine($"Error validating credentials: {ex.Message}");
                return false;
            }
        }
    }

    

