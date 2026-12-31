using System;
using System.Collections.Generic;
using System.Text;

namespace SmaFlaCa_Domain.Models
{
    public class User
    {
        public int userId { get; set; }
        public string userName { get; set; }
        public string email { get; set; }
        public string passwordHash { get; set; }
        public User() { }
        public User(int userId, string userName, string email, string passwordHash)
        {
            this.userId = userId;
            this.userName = userName;
            this.email = email;
            this.passwordHash = passwordHash;
        }

        public User(string userName)
        {
            this.userName = userName;
        }
    }
}
