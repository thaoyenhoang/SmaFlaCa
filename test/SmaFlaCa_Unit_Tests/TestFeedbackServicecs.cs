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
    public class TestFeedbackService
    {
        private Mock<IFeedbackRepository> feedbackRepositoryMock;
        private FeedbackService feedbackService;
        public TestFeedbackService()
        {
            feedbackRepositoryMock = new Mock<IFeedbackRepository>();
            feedbackService = new FeedbackService(feedbackRepositoryMock.Object);
        }
        [Fact]
        public void GetFeedbackByCardId_ReturnsFeedback()
        {
            //Arrange
            int cardId = 1;
            List<Feedback> mockFeedback = new List<Feedback>
            {
                new Feedback(1, "Good",1, 2),
                new Feedback(2, "Bad",2, 3),
            };
            feedbackRepositoryMock.Setup(repo => repo.GetFeedbackByCardId(cardId)).Returns(mockFeedback[0]);

            //Act
            var result = feedbackService.GetFeedbackByCardId(cardId);

            //Assert
            Assert.Equal(mockFeedback[0], result);
            feedbackRepositoryMock.Verify(repo => repo.GetFeedbackByCardId(cardId), Times.Once);
        }
        [Fact]
        public void GetFeedbackByCardId_FeedbackIsNotFound_ReturnsNull()
        {
            //Arrange
            int cardId = 7;
            List<Feedback> mockFeedback = new List<Feedback>
            {
                new Feedback(1, "Good",1, 2),
                new Feedback(2, "Bad",2, 3),
            };
            feedbackRepositoryMock.Setup(repo => repo.GetFeedbackByCardId(cardId)).Returns((Feedback?) null);

            //Act
            var result = feedbackService.GetFeedbackByCardId(cardId);

            //Assert
            Assert.Null(result);
            feedbackRepositoryMock.Verify(repo => repo.GetFeedbackByCardId(cardId), Times.Once);
        }
        [Fact]
        public void CreateFeedback_ValidFeedbackAndFeedbackNotExistYet_CallsCreateFeedbackOnRepository()
        {
            //Arrange
            Feedback noExistingFeedback = null;
            Feedback mockFeedback = new Feedback(2, "Bad", 2, 0);
            feedbackRepositoryMock.Setup(repo => repo.GetFeedbackByCardId(mockFeedback.cardId)).Returns(noExistingFeedback);

            //Act
            feedbackService.CreateFeedback(mockFeedback, 17);

            //Assert
            feedbackRepositoryMock.Verify(repo => repo.CreateFeedback(mockFeedback, 17), Times.Once);
        }

        [Fact]
        public void CreateFeedback_ValidFeedbackAndFeedbackAlreadyExists_SetsNewFeedbackIdToExistingId()
        {
            //Arrange
            var existingFeedback = new Feedback(1, "Good",2, 0);
            var newFeedback = new Feedback(2, "Bad", 2, 0);
            feedbackRepositoryMock.Setup(repo => repo.GetFeedbackByCardId(newFeedback.cardId)).Returns(existingFeedback);

            //Act
            feedbackService.CreateFeedback(newFeedback, 17);

            //Assert
            Assert.Equal(existingFeedback.feedbackId, newFeedback.feedbackId);
            feedbackRepositoryMock.Verify(repo => repo.UpdateFeedback(newFeedback, 17), Times.Once);
        }
    }
}
