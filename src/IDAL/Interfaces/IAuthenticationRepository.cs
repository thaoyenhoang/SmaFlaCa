using System;
using System.Collections.Generic;
using System.Text;
using SmaFlaCa_Domain.DTOs;

namespace SmaFlaCa_IDAL.Interfaces
{
    public interface IAuthenticationRepository
    {
        bool ValidateUser(LoginRequest loginDetails);
    }
}
