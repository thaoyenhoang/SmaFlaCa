using SmaFlaCa_Domain.DTOs;
using SmaFlaCa_Domain.Models;
using SmaFlaCa_IBLL.Interfaces;
using SmaFlaCa_IDAL.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity;
using System.Security.Cryptography.X509Certificates;


namespace SmaFlaCa_BLL.Services
{
    public class UserAuthenticationService : IUserAuthenticationService
    {
        private readonly IUserAuthenticationRepository? authenticationRepository;
        private readonly IPasswordHasher<User>? passwordHasher;

        public UserAuthenticationService(IUserAuthenticationRepository authenticationRepository, IPasswordHasher<User> passwordHasher)
        {
            this.authenticationRepository = authenticationRepository;
            this.passwordHasher = passwordHasher;
        }
        public User GetUserByEmailOrUserName(string identifier)
        {
            return authenticationRepository.GetUserByEmailOrUserName(identifier);
        }
    
        public User ValidateUserCredentials(string identifier, string password)
        {   
            User? user = authenticationRepository.GetUserByEmailOrUserName(identifier);
            if (user == null)
            {
                return null;
            }

            PasswordVerificationResult result = passwordHasher.VerifyHashedPassword(user, user.passwordHash, password);
            return result == PasswordVerificationResult.Failed ? null : user;
        }
        public void CreateUser(User user)
        {
            authenticationRepository.CreateUser(user);
        }
        public bool IsUserEmailAlreadyExists(string email)
        {
            User? user = authenticationRepository.GetUserByEmailOrUserName(email);
            return user != null;
        }
        public bool IsUserNameAlreadyExists(string userName)
        {
            User? user = authenticationRepository.GetUserByEmailOrUserName(userName);
            return user != null;
        }
        public User GetUserByUserId(int userId)
        {
            return authenticationRepository.GetUserByUserId(userId);
        }
    }
}
