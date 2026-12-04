using Microsoft.Data.SqlClient;
using SmaFlaCa_Domain.DTOs;
using SmaFlaCa_Domain.Models;
using SmaFlaCa_IDAL.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace SmaFlaCa_DAL.Repositories
{
    public class AuthenticationRepository: IAuthenticationRepository
    {
        private string connectionString;
        public AuthenticationRepository(string connectionString)
        {
            this.connectionString = connectionString;
        }

        public bool ValidateUser(LoginRequest loginDetails)
        {
            using (var connection = new SqlConnection(connectionString))
            {
                try
                {
                    connection.Open();
                    using (var command = new SqlCommand("SELECT * FROM dbo.[User] WHERE Email = @Email AND UserPassword = @Password", connection))
                    {
                        command.Parameters.AddWithValue("@Email", loginDetails.email);
                        command.Parameters.AddWithValue("@Password", loginDetails.password);

                        using (var reader = command.ExecuteReader())
                        {
                            return reader.HasRows; // Return true if a matching user is found
                        }
                    }
                }
                catch (Exception e)
                {
                    throw new Exception("An error occurred while validating the user: " + e.Message);
                }
            }

        }
    }
}
