using System;
using System.Collections.Generic;
using System.Text;
using Moq;
using SmaFlaCa_IBLL.Interfaces;
using SmaFlaCa_IDAL.Interfaces;
using SmaFlaCa_BLL.Services;
using SmaFlaCa_Domain.Models;
namespace SmaFlaCa_Unit_Tests
{
    public class TestLibraryService
    {
        private Mock<ILibraryRepository> libraryRepositoryMock;
        private LibraryService libraryService;
        public TestLibraryService()
        {
            libraryRepositoryMock = new Mock<ILibraryRepository>();
            libraryService = new LibraryService(libraryRepositoryMock.Object);
        }
        [Fact]
        public void GetAllDecksInLibrary_ReturnsAllDecksInLibrary()
        {
            //Arrange
            int authenticatedUserId = 1;
            List<Deck> mockDecks = new List<Deck>
            {
                new Deck(1, "Deck 1", "Description 1", "https://encrypted-tbn0.gstatic.com/images?q=tbn:ANd9GcRB1kSudjPbsOnCfNKM6CcaVBE_hOn6ApAqXJhCdjpIUA&s=10", 1),
                new Deck(2, "Deck 2", "Description 2", "https://encrypted-tbn0.gstatic.com/images?q=tbn:ANd9GcQW3hZoh8cZbdQLZ9Zuc5hyPuCLQLdqNBOoy8Htel7ctw&s=10", 1),
                new Deck(3, "Deck 3", "Description 3", "https://encrypted-tbn0.gstatic.com/images?q=tbn:ANd9GcQW3hZoh8cZbdQLZ9Zuc5hyPuCLQLdqNBOoy8Htel7ctw&s=10", 2)
            };
            libraryRepositoryMock.Setup(repo => repo.GetAllDecksInLibrary(authenticatedUserId)).Returns(mockDecks.Take(2).ToList());

            //Act
            var result = libraryService.GetAllDecksInLibrary(authenticatedUserId);

            //Assert
            Assert.Equal(mockDecks.Take(2).ToList(), result);
            libraryRepositoryMock.Verify(repo => repo.GetAllDecksInLibrary(authenticatedUserId), Times.Once);
        }
        [Fact]
        public void GetAllDecksInLibrary_ReturnsEmptyList_WhenNoDecksExist()
        {
            // Arrange
            int authenticatedUserId = 1;
            libraryRepositoryMock.Setup(repo => repo.GetAllDecksInLibrary(authenticatedUserId)).Returns(new List<Deck>());

            // Act
            var decks = libraryService.GetAllDecksInLibrary(authenticatedUserId);

            // Assert
            Assert.Empty(decks);
            libraryRepositoryMock.Verify(repo => repo.GetAllDecksInLibrary(authenticatedUserId), Times.Once);
        }

        [Fact]
        public void SaveLibraryRecord_ValidRecord_CallsSaveLibraryRecordOnRepository()
        {
            //Arrange
            Library mockLibraryRecord = new Library(1, 2, DateTime.Now);

            libraryRepositoryMock.Setup(repo => repo.SaveLibraryRecord(mockLibraryRecord));

            //Act
            libraryService.SaveLibraryRecord(mockLibraryRecord);

            //Assert
            libraryRepositoryMock.Verify(repo => repo.SaveLibraryRecord(mockLibraryRecord), Times.Once);
        }
    }
}

