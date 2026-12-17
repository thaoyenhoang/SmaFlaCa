using System;
using System.Collections.Generic;
using System.Text;
using SmaFlaCa_Domain.DTOs;
using SmaFlaCa_Domain.Models;

namespace SmaFlaCa_IBLL.Interfaces
{
    public interface IUserAuthenticationService
    {
        User GetUserByEmailOrUserName(string identifier);
        User ValidateUserCredentials(string identifier, string password);
        void CreateUser(User user);
        bool IsUserEmailAlreadyExists(string email);
        bool IsUserNameAlreadyExists(string userName);
        User GetUserByUserId(int userId);


    }
}
