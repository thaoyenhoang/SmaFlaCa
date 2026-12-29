using Microsoft.AspNetCore.Identity;
using Moq;
using SmaFlaCa_BLL.Services;
using SmaFlaCa_Domain.Models;
using SmaFlaCa_IBLL.Interfaces;
using SmaFlaCa_IDAL.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace SmaFlaCa_Unit_Tests
{
    public class TestUserAuthenticationService
    {
            private readonly Mock<IUserAuthenticationRepository> userAuthenticationRepositoryMock;
            private readonly Mock<IPasswordHasher<User>> passwordHasherMock;
            private UserAuthenticationService userAuthenticationService;

            public TestUserAuthenticationService()
            {
                userAuthenticationRepositoryMock = new Mock<IUserAuthenticationRepository>();
                passwordHasherMock = new Mock<IPasswordHasher<User>>();
                userAuthenticationService = new UserAuthenticationService(userAuthenticationRepositoryMock.Object, passwordHasherMock.Object);
            }

            [Fact]
            public void GetUserByEmailOrUserName_UserProvidesUserName_ReturnsCorrectUser()
            {
                //Arrange
                var user = new User(1,"TestUser", "test@gmail.com", "passwordHash");
                userAuthenticationRepositoryMock.Setup(repo => repo.GetUserByEmailOrUserName("TestUser")).Returns(user);

                //Act
                var result = userAuthenticationService.GetUserByEmailOrUserName("TestUser");

                //Assert
                Assert.Same(user, result);
                userAuthenticationRepositoryMock.Verify(repo => repo.GetUserByEmailOrUserName("TestUser"), Times.Once);
            }
            [Fact]
            public void GetUserByEmailOrUserName_UserProvidesEmail_ReturnsCorrectUserCredentials()
            {
                //Arrange
                var user = new User(1, "TestUser", "test@gmail.com", "passwordHash");
                userAuthenticationRepositoryMock.Setup(repo => repo.GetUserByEmailOrUserName("test@gmail.com")).Returns(user);

                //Act
                var result = userAuthenticationService.GetUserByEmailOrUserName("test@gmail.com");

                //Assert
                Assert.Same(user, result);
                userAuthenticationRepositoryMock.Verify(repo => repo.GetUserByEmailOrUserName("test@gmail.com"), Times.Once);
            }
            [Fact]
            public void ValidateUserCredentials_WhenUserDoesNotExist_ReturnsNull()
            {
                //Arrange
                var user = new User(1, "TestUser", "test@gmail.com", "passwordHash");
                userAuthenticationRepositoryMock.Setup(repo => repo.GetUserByEmailOrUserName("unknown")).Returns((User?) null);

                //Act
                var result = userAuthenticationService.ValidateUserCredentials("unknown", "password");

                //Assert
                Assert.Null(result);
                userAuthenticationRepositoryMock.Verify(repo => repo.GetUserByEmailOrUserName("unknown"), Times.Once);
            }
            [Fact]
            public void ValidateUserCredentials_WhenPasswordIsWrong_ReturnsNull()
            {
                //Arrange
                var user = new User(1, "TestUser", "test@gmail.com", "passwordHash");
                userAuthenticationRepositoryMock.Setup(repo => repo.GetUserByEmailOrUserName("TestUser")).Returns(user);
                passwordHasherMock.Setup(hasher => hasher.VerifyHashedPassword(user, "passwordHash", "wrongPassword")).Returns(PasswordVerificationResult.Failed);

                //Act
                var result = userAuthenticationService.ValidateUserCredentials("TestUser", "wrongPassword");

                //Assert
                Assert.Null(result);
                userAuthenticationRepositoryMock.Verify(repo => repo.GetUserByEmailOrUserName("TestUser"), Times.Once);
                passwordHasherMock.Verify(hasher => hasher.VerifyHashedPassword(user, "passwordHash", "wrongPassword"), Times.Once);
            }
            [Fact]
            public void ValidateUserCredentials_WhenPasswordIsCorrect_ReturnsCorrectUser()
            {
                //Arrange
                var user = new User(1, "TestUser", "test@gmail.com", "passwordHash");
                userAuthenticationRepositoryMock.Setup(repo => repo.GetUserByEmailOrUserName("TestUser")).Returns(user);
                passwordHasherMock.Setup(hasher => hasher.VerifyHashedPassword(user, "passwordHash", "correctPassword")).Returns(PasswordVerificationResult.Success);

                //Act
                var result = userAuthenticationService.ValidateUserCredentials("TestUser", "correctPassword");

                //Assert
                Assert.Equal(user,result);
                userAuthenticationRepositoryMock.Verify(repo => repo.GetUserByEmailOrUserName("TestUser"), Times.Once);
                passwordHasherMock.Verify(hasher => hasher.VerifyHashedPassword(user, "passwordHash", "correctPassword"), Times.Once);
            }
            [Fact]
            public void CreateUser_ValidUser_CallsCreateUserOnRepository()
            {
                //Arrange
                var user = new User(1, "TestUser", "test@gmail.com", "passwordHash");
                userAuthenticationRepositoryMock.Setup(repo => repo.CreateUser(user));

                //Act
                userAuthenticationService.CreateUser(user);

                //Assert
                userAuthenticationRepositoryMock.Verify(repo => repo.CreateUser(user), Times.Once);
            }
            [Fact]
            public void IsUserEmailAlreadyExists_WhenUserEmailIsFound_ReturnsTrue()
            {
                //Arrange
                var user = new User(1, "TestUser", "test@gmail.com", "passwordHash");
                userAuthenticationRepositoryMock.Setup(repo => repo.GetUserByEmailOrUserName("test@gmail.com")).Returns(user);

                //Act
                var result = userAuthenticationService.IsUserEmailAlreadyExists("test@gmail.com");

                //Assert
                Assert.True(result);
                userAuthenticationRepositoryMock.Verify(repo => repo.GetUserByEmailOrUserName("test@gmail.com"), Times.Once);
            }
            [Fact]
            public void IsUserEmailAlreadyExists_WhenUserEmailIsNotFound_ReturnsFalse()
            {
                //Arrange
                var user = new User(1, "TestUser", "test@gmail.com", "passwordHash");
                userAuthenticationRepositoryMock.Setup(repo => repo.GetUserByEmailOrUserName("test@gmail.com")).Returns((User?)null);

                //Act
                var result = userAuthenticationService.IsUserEmailAlreadyExists("test@gmail.com");

                //Assert
                Assert.False(result);
                userAuthenticationRepositoryMock.Verify(repo => repo.GetUserByEmailOrUserName("test@gmail.com"), Times.Once);
            }
            [Fact]
            public void IsUserNameAlreadyExists_WhenUserNameIsFound_ReturnsTrue()
            {
                //Arrange
                var user = new User(1, "TestUser", "test@gmail.com", "passwordHash");
                userAuthenticationRepositoryMock.Setup(repo => repo.GetUserByEmailOrUserName("TestUser")).Returns(user);

                //Act
                var result = userAuthenticationService.IsUserEmailAlreadyExists("TestUser");

                //Assert
                Assert.True(result);
                userAuthenticationRepositoryMock.Verify(repo => repo.GetUserByEmailOrUserName("TestUser"), Times.Once);
                }
            [Fact]
            public void IsUserNamelAlreadyExists_WhenUserNameIsNotFound_ReturnsFalse()
            {
                //Arrange
                var user = new User(1, "TestUser", "test@gmail.com", "passwordHash");
                userAuthenticationRepositoryMock.Setup(repo => repo.GetUserByEmailOrUserName("unknown")).Returns((User?)null);

                //Act
                var result = userAuthenticationService.IsUserEmailAlreadyExists("unknown");

                //Assert
                Assert.False(result);
                userAuthenticationRepositoryMock.Verify(repo => repo.GetUserByEmailOrUserName("unknown"), Times.Once);
            }
    }
}

