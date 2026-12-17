using Microsoft.Data.SqlClient;
using SmaFlaCa_Domain.DTOs;
using SmaFlaCa_Domain.Models;
using SmaFlaCa_IDAL.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace SmaFlaCa_DAL.Repositories
{
    public class UserAuthenticationRepository: IUserAuthenticationRepository
    {
        private string connectionString;
        public UserAuthenticationRepository(string connectionString)
        {
            this.connectionString = connectionString;
        }
        public User GetUserByEmailOrUserName(string identifier)
        {
            using (var connection = new SqlConnection(connectionString))
            {
                try
                {
                    connection.Open();
                    using (var command = new SqlCommand("SELECT TOP (1) UserId, UserName, Email, PasswordHash FROM dbo.[User] WHERE Email = @Identifier OR UserName = @Identifier;", connection))
                    {
                        command.Parameters.AddWithValue("@Identifier", identifier);
                        using (var reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                return new User
                                {
                                    userId = reader.GetInt32(0),
                                    userName = reader.GetString(1),
                                    email = reader.GetString(2),
                                    passwordHash = reader.GetString(3)
                                };
                            }
                        }
                        return null;

                    }
                }
                catch (Exception e)
                {
                    throw new Exception("An error occurred while retrieving the user.", e);
                }
            }
        }
               
        public void CreateUser(User user)
        {
            using (var connection = new SqlConnection(connectionString))
            {
                try
                {
                    connection.Open();
                    using (var command = new SqlCommand("INSERT INTO dbo.[User] (UserName, Email, PasswordHasH) VALUES (@UserName, @Email, @PasswordHash);", connection))
                    {
                        command.Parameters.AddWithValue("@UserName", user.userName);
                        command.Parameters.AddWithValue("@Email", user.email);
                        command.Parameters.AddWithValue("@PasswordHash", user.passwordHash);
                        command.ExecuteNonQuery();
                    }
                }
                catch (Exception e)
                {
                    throw new Exception("An error occurred while creating the user.", e);
                }
            }
        }

        public User GetUserByUserId(int userId)
        {
            using (var connection = new SqlConnection(connectionString))
            {
                try
                {
                    connection.Open();
                    using (var command = new SqlCommand("SELECT TOP (1) UserId, UserName, Email, PasswordHash FROM dbo.[User] WHERE UserID = @UserID;", connection))
                    {
                        command.Parameters.AddWithValue("@UserID", userId);
                        using (var reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                return new User
                                {
                                    userId = reader.GetInt32(0),
                                    userName = reader.GetString(1),
                                    email = reader.GetString(2),
                                    passwordHash = reader.GetString(3)
                                };
                            }
                        }
                        return null;

                    }
                }
                catch (Exception e)
                {
                    throw new Exception("An error occurred while retrieving the user.", e);
                }
            }
        }
    }
}


