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
//            List<Feedback> mockFeedback = new List<Feedback>
//            {
//                new Feedback(1, "Good",1),
//                new Feedback(2, "Bad",2),
//            };
//            feedbackRepositoryMock.Setup(repo => repo.GetFeedbackByCardId(1)).Returns(mockFeedback[0]);

//            //Act
//            var result = feedbackService.GetFeedbackByCardId(1);

//            //Assert
//            Assert.Equal(mockFeedback[0], result);
//            feedbackRepositoryMock.Verify(repo => repo.GetFeedbackByCardId(1), Times.Once);
//        }
//        [Fact]
//        public void CreateFeedback_ValidFeedback_CallsCreateFeedbackOnRepository()
//        {
//            //Arrange
//            Feedback mockFeedback = new Feedback(1, "Good",1);

//            feedbackRepositoryMock.Setup(repo => repo.CreateFeedback(mockFeedback));

//            //Act
//            feedbackService.CreateFeedback(mockFeedback );

//            //Assert
//            feedbackRepositoryMock.Verify(repo => repo.CreateFeedback(mockFeedback), Times.Once);
//        }
 
//       [Fact]
//        public void UpdateFeedback_ValidFeedbackIdAndUpdatedValues_CallsUpdateFeedbackOnRepository()
//        {
//            //Arrange
//            Feedback mockFeedback = new Feedback(1, "Bad",2);
//            feedbackRepositoryMock.Setup(repo => repo.UpdateFeedback(mockFeedback));

//            //Act
//            feedbackService.UpdateFeedback(mockFeedback);

//            //Assert
//            feedbackRepositoryMock.Verify(repo => repo.UpdateFeedback(mockFeedback), Times.Once);
//        }
//    }
//}
