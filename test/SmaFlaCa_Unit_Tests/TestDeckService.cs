//using System;
//using System.Collections.Generic;
//using System.Text;
//using Moq;
//using SmaFlaCa_IBLL.Interfaces;
//using SmaFlaCa_IDAL.Interfaces;
//using SmaFlaCa_BLL.Services;
//using SmaFlaCa_Domain.Models;

//namespace SmaFlaCa_Unit_Tests
//{
//    public class TestDeckService
//    {
//        private Mock<IDeckRepository> deckRepositoryMock;
//        private DeckService deckService;
//        public TestDeckService()
//        {
//            deckRepositoryMock = new Mock<IDeckRepository>();
//            deckService = new DeckService(deckRepositoryMock.Object);
//        }
//        [Fact]
//        public void GetAllDecksInLibrary_ReturnsAllDecksInLibrary()
//        {
//            //Arrange
//            int authenticatedUserId = 1;
//            List<Library> mockLibrarySaves = new List<Library>
//            {
//                new Library(1, 1),
//                new Library (1, 2),
//                new Library (2,1)
//            };
//            List<Deck> mockDecks = new List<Deck>
//            {
//                new Deck(1, "Deck 1", "Description 1", "https://encrypted-tbn0.gstatic.com/images?q=tbn:ANd9GcRB1kSudjPbsOnCfNKM6CcaVBE_hOn6ApAqXJhCdjpIUA&s=10", 1),
//                new Deck(2, "Deck 2", "Description 2", "https://encrypted-tbn0.gstatic.com/images?q=tbn:ANd9GcQW3hZoh8cZbdQLZ9Zuc5hyPuCLQLdqNBOoy8Htel7ctw&s=10", 1),
//                new Deck(2, "Deck 3", "Description 3", "https://encrypted-tbn0.gstatic.com/images?q=tbn:ANd9GcQW3hZoh8cZbdQLZ9Zuc5hyPuCLQLdqNBOoy8Htel7ctw&s=10", 2)
//            };
//            deckRepositoryMock.Setup(repo => repo.GetAllDecks(authenticatedUserId)).Returns(mockDecks.Take(2).ToList());

//            //Act
//            var result = deckService.GetAllDecks(authenticatedUserId);

//            //Assert
//            Assert.Equal(mockDecks, result);
//            deckRepositoryMock.Verify(repo => repo.GetAllDecks(authenticatedUserId), Times.Once);
//        }
//        //[Fact]
//        //public void CreateDeck_ValidDeck_CallsCreateDeckOnRepository()
//        //{
//        //    //Arrange
//        //    Deck mockDeck = new Deck(0, "Starter", "A starter deck", "https://encrypted-tbn0.gstatic.com/images?q=tbn:ANd9GcQW3hZoh8cZbdQLZ9Zuc5hyPuCLQLdqNBOoy8Htel7ctw&s=10");

//        //    deckRepositoryMock.Setup(repo => repo.CreateDeck(mockDeck));

//        //    //Act
//        //    deckService.CreateDeck(mockDeck);

//        //    //Assert
//        //    deckRepositoryMock.Verify(repo => repo.CreateDeck(mockDeck), Times.Once);
//        //}
//        //[Fact]
//        //public void DeleteDeck_ValidDeckId_CallsDeleteDeckOnRepository()
//        //{
//        //    //Arrange
//        //    const int deckId = 1;
//        //    deckRepositoryMock.Setup(repo => repo.DeleteDeck(deckId));

//        //    //Act
//        //    deckService.DeleteDeck(deckId);
//        //    //Assert
//        //    deckRepositoryMock.Verify(repo => repo.DeleteDeck(deckId), Times.Once);
//        //}

//        //[Fact]
//        //public void UpdateDeck_ValidDeckIdAndUpdatedValues_CallsUpdateDeckOnRepository()
//        //{
//        //    //Arrange
//        //    Deck mockDeck = new Deck(1, "Original Deck Title", "Original Deck Description", "https://encrypted-tbn0.gstatic.com/images?q=tbn:ANd9GcSltdyesaETmIsYYdxPW3gcpIW0LCkUWaTdcCzKII5VMw&s=10");
//        //    deckRepositoryMock.Setup(repo => repo.UpdateDeck(mockDeck));

//        //    //Act
//        //    deckService.UpdateDeck(mockDeck);

//        //    //Assert
//        //    deckRepositoryMock.Verify(repo => repo.UpdateDeck(mockDeck), Times.Once);
//        //}
//    }
//}
