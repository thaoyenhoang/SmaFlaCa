using System;
using System.Collections.Generic;
using System.Text;
using SmaFlaCa_Domain.DTOs;

namespace SmaFlaCa_IBLL.Interfaces
{
    public interface IAuthenticationService
    {
        bool ValidateUser(LoginRequest loginDetails);

    }
}
