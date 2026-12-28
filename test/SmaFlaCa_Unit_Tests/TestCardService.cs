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
    public class TestCardService
    {
        private Mock<IFlashcardRepository> flashcardRepositoryMock;
        private FlashcardService flashcardService;
        public TestCardService()
        {
            flashcardRepositoryMock = new Mock<IFlashcardRepository>();
            flashcardService = new FlashcardService(flashcardRepositoryMock.Object);
        }
        [Fact]
        public void GetAllFlashcardsInDeck_ReturnsAllFlashcardsInDeck()
        {
            //Arrange
            int deckId = 1;
            List<Flashcard> mockFlashcards = new List<Flashcard>
            {
                new Flashcard(1, "Question 1", "Answer 1", "https://encrypted-tbn0.gstatic.com/images?q=tbn:ANd9GcRB1kSudjPbsOnCfNKM6CcaVBE_hOn6ApAqXJhCdjpIUA&s=10",1),
                new Flashcard(2, "Question 2", "Answer 2", "https://encrypted-tbn0.gstatic.com/images?q=tbn:ANd9GcQW3hZoh8cZbdQLZ9Zuc5hyPuCLQLdqNBOoy8Htel7ctw&s=10",1),
            };
            flashcardRepositoryMock.Setup(repo => repo.GetAllFlashcardsInDeck(deckId)).Returns(mockFlashcards);

            //Act
            var result = flashcardService.GetAllFlashcardsInDeck(deckId);

            //Assert
            Assert.Equal(mockFlashcards, result);
            flashcardRepositoryMock.Verify(repo => repo.GetAllFlashcardsInDeck(deckId), Times.Once);
        }
        [Fact]
        public void GetAllFlashcardsInDeck_ReturnsEmptyList_WhenNoFlashcardsExist()
        {
            // Arrange
            int deckId = 1;
            flashcardRepositoryMock.Setup(repo => repo.GetAllFlashcardsInDeck(deckId)).Returns(new List<Flashcard>());

            // Act
            var result = flashcardService.GetAllFlashcardsInDeck(deckId);

            // Assert
            Assert.Empty(result);
            flashcardRepositoryMock.Verify(repo => repo.GetAllFlashcardsInDeck(deckId), Times.Once);
        }
        [Fact]
        public void CreateFlashcard_ValidFlashcard_CallsCreateFlashcardOnRepository()
        {
            //Arrange
            Flashcard mockFlashcard = new Flashcard(0, "Starter Card", "A starter flashcard", "https://encrypted-tbn0.gstatic.com/images?q=tbn:ANd9GcQW3hZoh8cZbdQLZ9Zuc5hyPuCLQLdqNBOoy8Htel7ctw&s=10", 1);

            flashcardRepositoryMock.Setup(repo => repo.CreateFlashcard(mockFlashcard));

            //Act
            flashcardService.CreateFlashcard(mockFlashcard);

            //Assert
            flashcardRepositoryMock.Verify(repo => repo.CreateFlashcard(mockFlashcard), Times.Once);
        }
        [Fact]
        public void DeleteFlashcard_ValidFlashcardId_CallsDeleteFlashcardOnRepository()
        {
            //Arrange
            const int flashcardId = 1;
            flashcardRepositoryMock.Setup(repo => repo.DeleteFlashcard(flashcardId));

            //Act
            flashcardService.DeleteFlashcard(flashcardId);
            //Assert
            flashcardRepositoryMock.Verify(repo => repo.DeleteFlashcard(flashcardId), Times.Once);
        }

        [Fact]
        public void UpdateFlashcard_ValidFlashcardIdAndUpdatedValues_CallsUpdateFlashcardOnRepository()
        {
            //Arrange
            Flashcard mockFlashcard = new Flashcard(1, "Updated Card Title", "Updated Card Description", "https://encrypted-tbn0.gstatic.com/images?q=tbn:ANd9GcSltdyesaETmIsYYdxPW3gcpIW0LCkUWaTdcCzKII5VMw&s=10",2);
            flashcardRepositoryMock.Setup(repo => repo.UpdateFlashcard(mockFlashcard));

            //Act
            flashcardService.UpdateFlashcard(mockFlashcard);

            //Assert
            flashcardRepositoryMock.Verify(repo => repo.UpdateFlashcard(mockFlashcard), Times.Once);
        }
    }
}
