using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Mail;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace DemEx3
{
    internal class Program
    {
        static void Main(string[] args)
        {
        }
    }

    public class UserRegistration
    {
        public bool RegisterUser(string username, string password, string email)
        {
            if (string.IsNullOrWhiteSpace(username) || username.Length > 30)
                return false;

            if (string.IsNullOrWhiteSpace(password) ||
                password.Length < 8 ||
                !password.Any(char.IsLower) ||
                !password.Any(char.IsUpper) ||
                !password.Any(char.IsDigit) ||
                !password.Any(c => "!@#$%^&*()".Contains(c)))
                return false;

            if(string.IsNullOrWhiteSpace(email)) 
                return false;
            Regex regex = new Regex(@"^([\w\.\-]+)@([\w\-]+)((\.(\w){2,3})+)$");
            if (regex.Match(email).Success)
                return true;
            else
                return false;
        }
    }
}
