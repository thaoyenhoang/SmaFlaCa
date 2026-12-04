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
        public string password { get; set; }

        public User (int userId, string userName, string email, string password)
        {
            this.userId = userId;
            this.userName = userName;
            this.email = email;
            this.password = password;
        }
    }
}
