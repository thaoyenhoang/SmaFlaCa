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
//    public class TestFeedbackService
//    {
//        private Mock<IFeedbackRepository> feedbackRepositoryMock;
//        private FeedbackService feedbackService;
//        public TestFeedbackService()
//        {
//            feedbackRepositoryMock = new Mock<IFeedbackRepository>();
//            feedbackService = new FeedbackService(feedbackRepositoryMock.Object);
//        }
//        [Fact]
//        public void GetFeedbackByCardId_ReturnsFeedback()
//        {
//            //Arrange
//            int cardId = 1;
//            List<Feedback> mockFeedback = new List<Feedback>
//            {
//                new Feedback(1, "Good",1, 2),
//                new Feedback(2, "Bad",2, 3),
//            };
//            feedbackRepositoryMock.Setup(repo => repo.GetFeedbackByCardId(cardId)).Returns(mockFeedback[0]);

//            //Act
//            var result = feedbackService.GetFeedbackByCardId(cardId);

//            //Assert
//            Assert.Equal(mockFeedback[0], result);
//            feedbackRepositoryMock.Verify(repo => repo.GetFeedbackByCardId(cardId), Times.Once);
//        }
//        [Fact]
//        public void CreateFeedback_ValidFeedbackAndFeedbackNotExistYet_CallsCreateFeedbackOnRepository()
//        {
//            //Arrange
//            int cardReviewId = 1;
//            Feedback mockFeedback = new Feedback(2, "Good", 1);

//            feedbackRepositoryMock.Setup(repo => repo.CreateFeedback(mockFeedback, cardReviewId));

//            //Act
//            feedbackService.CreateFeedback(mockFeedback, cardReviewId);

//            //Assert
//            feedbackRepositoryMock.Verify(repo => repo.CreateFeedback(mockFeedback, cardReviewId), Times.Once);
//        }

//        [Fact]
//        public void CreateFeedback_ValidFeedbackAndFeedbackAlreadyExists_CallsUpdateFeedbackOnRepository()
//        {
//            //Arrange
//            var existingFeedback = new Feedback (1, "Good");
//            var newFeedback = new Feedback(2, "Bad");
//            feedbackRepositoryMock.Setup(repo => repo.GetFeedbackByCardId(2)).Returns(existingFeedback);

//            //Act
//            feedbackService.CreateFeedback(newFeedback, 2);

//            //Assert
//            Assert.Equal(2, existingFeedback.feedbackId);
//            feedbackRepositoryMock.Verify(repo => repo.UpdateFeedback(mockFeedback, cardReviewId), Times.Once);
//        }
//    }
//}
