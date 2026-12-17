using System;
using System.Collections.Generic;
using System.Text;
using SmaFlaCa_Domain.DTOs;
using SmaFlaCa_Domain.Models;

namespace SmaFlaCa_IDAL.Interfaces
{
    public interface IUserAuthenticationRepository
    {
       User GetUserByEmailOrUserName(string identifier);
       void CreateUser(User user);
       User GetUserByUserId(int userId);
    }
}
