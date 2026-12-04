using System;
using System.Collections.Generic;
using System.Text;
using SmaFlaCa_Domain.DTOs;
using SmaFlaCa_IBLL.Interfaces;
using SmaFlaCa_IDAL.Interfaces;

namespace SmaFlaCa_BLL.Services
{
    public class AuthenticationService : IAuthenticationService
    {
        private IAuthenticationRepository authenticationRepository;
        public AuthenticationService(IAuthenticationRepository authenticationRepository)
        {
            this.authenticationRepository = authenticationRepository;
        }
        public bool ValidateUser(LoginRequest loginDetails)
        {
            return authenticationRepository.ValidateUser(loginDetails);
        }
    }
}
