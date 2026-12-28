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
    public class TestDeckService
    {
        private Mock<IDeckRepository> deckRepositoryMock;
        private DeckService deckService;
        public TestDeckService()
        {
            deckRepositoryMock = new Mock<IDeckRepository>();
            deckService = new DeckService(deckRepositoryMock.Object);
        }
        
        [Fact]
        public void CreateDeck_ValidDeck_ReturnsIdOfCreatedDeck()
        {
            //Arrange
            Deck mockDeck = new Deck(17, "Starter", "A starter deck", "https://encrypted-tbn0.gstatic.com/images?q=tbn:ANd9GcQW3hZoh8cZbdQLZ9Zuc5hyPuCLQLdqNBOoy8Htel7ctw&s=10",1);

            deckRepositoryMock.Setup(repo => repo.CreateDeck(mockDeck)).Returns(mockDeck.deckId);

            //Act
            var deckId = deckService.CreateDeck(mockDeck);

            //Assert
            Assert.Equal(deckId, mockDeck.deckId);
            deckRepositoryMock.Verify(repo => repo.CreateDeck(mockDeck), Times.Once);
        }
        [Fact]
        public void DeleteDeck_ValidDeckId_CallsDeleteDeckOnRepository()
        {
            //Arrange
            const int deckId = 1;
            deckRepositoryMock.Setup(repo => repo.DeleteDeck(deckId));

            //Act
            deckService.DeleteDeck(deckId);
            //Assert
            deckRepositoryMock.Verify(repo => repo.DeleteDeck(deckId), Times.Once);
        }

        [Fact]
        public void UpdateDeck_ValidDeckIdAndUpdatedValues_CallsUpdateDeckOnRepository()
        {
            //Arrange
            Deck mockDeck = new Deck(1, "Original Deck Title", "Original Deck Description", "https://encrypted-tbn0.gstatic.com/images?q=tbn:ANd9GcSltdyesaETmIsYYdxPW3gcpIW0LCkUWaTdcCzKII5VMw&s=10",1);
            deckRepositoryMock.Setup(repo => repo.UpdateDeck(mockDeck));

            //Act
            deckService.UpdateDeck(mockDeck);

            //Assert
            deckRepositoryMock.Verify(repo => repo.UpdateDeck(mockDeck), Times.Once);
        }
    }
}
