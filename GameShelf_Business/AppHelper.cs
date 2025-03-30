using BCrypt.Net;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GameShelf_Business
{
    public class AppHelper
    {
        public static string GetDBConnectionString()
        {
            //the string from the connection to the DB
            return "Server=(localdb)\\MSSQLLocalDB;Database=GameShelf;Trusted_Connection=True;";
        }

        public static string GeneratePasswordHash(string password)
        {
            //this method automatically creates a password hash for us
            //so we are not storing plain text passwords
            string passwordHash = BCrypt.Net.BCrypt.EnhancedHashPassword(password);
            return passwordHash;
        }

        public static bool VerifyPassword(string password, string correctHash)
        {
            //this method validates the password
            return BCrypt.Net.BCrypt.EnhancedVerify(password, correctHash);
            
        }
    }
}
