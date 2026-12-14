using System;
using System.Collections.Generic;
using System.Text;
using SmaFlaCa_Domain.Models;
using Microsoft.Data.SqlClient;
using SmaFlaCa_IDAL.Interfaces;
namespace SmaFlaCa_DAL.Repositories
{
    public class FeedbackRepository : IFeedbackRepository
    {
        private string connectionString;
        public FeedbackRepository(string connectionString)
        {
            this.connectionString = connectionString;
        }
        public Feedback GetFeedbackByCardId(int cardID)
        {
            Feedback feedback = null;
            using (var connection = new SqlConnection(connectionString))
            {
                try
                {
                    connection.Open();
                    using (var command = new SqlCommand("SELECT * FROM Feedback WHERE CardID = @CardID", connection))
                    {
                        command.Parameters.AddWithValue("@CardID", cardID);
                        using (var reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                int feedbackId = reader.GetInt32(0);
                                string cardRating = reader.GetString(1);
                                int cardReviewId = reader.GetInt32(3);
                                feedback= new Feedback(feedbackId, cardRating, cardID, cardReviewId);
                            }
                        }
                    }
                }
                catch (Exception e)
                {
                    Console.WriteLine(e.Message);
                }
                return feedback;
            }
        }
        public void CreateFeedback(Feedback feedback, int cardReviewId)
        {
            using (var connection = new SqlConnection(connectionString))
            {
                try
                {
                    connection.Open();
                    using (var command = new SqlCommand("INSERT INTO Feedback (CardRating, CardID, ReviewID) VALUES (@CardRating, @CardID, @ReviewID)", connection))
                    {
                        command.Parameters.AddWithValue("@CardRating", feedback.cardRating);
                        command.Parameters.AddWithValue("@CardID", feedback.cardId);
                        command.Parameters.AddWithValue("@ReviewID", cardReviewId);
                        command.ExecuteNonQuery();
                    }
                }
                catch (Exception e)
                {
                    Console.WriteLine(e.Message);
                }
            }
        }
        public void UpdateFeedback(Feedback feedback, int cardReviewId)
        {
            using (var connection = new SqlConnection(connectionString))
            {
                try
                {
                    connection.Open();
                    using (var command = new SqlCommand("UPDATE Feedback SET CardRating = @CardRating, ReviewID = @ReviewID WHERE FeedbackID = @FeedbackID", connection))
                    {
                        command.Parameters.AddWithValue("@CardRating", feedback.cardRating);
                        command.Parameters.AddWithValue("@ReviewID", cardReviewId);
                        command.Parameters.AddWithValue("@FeedbackID", feedback.feedbackId);
                        command.ExecuteNonQuery();
                    }
                }
                catch (Exception e)
                {
                    Console.WriteLine(e.Message);
                }
            }
        }
        public Feedback GetFeedbackByReviewId(int reviewId)
        {
            Feedback feedback = null;
            using (var connection = new SqlConnection(connectionString))
            {
                try
                {
                    connection.Open();
                    using (var command = new SqlCommand("SELECT * FROM Feedback WHERE ReviewID = @ReviewID", connection))
                    {
                        command.Parameters.AddWithValue("@ReviewId", reviewId);
                        using (var reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                int feedbackId = reader.GetInt32(0);
                                string cardRating = reader.GetString(1);
                                int cardId = reader.GetInt32(2);
                                feedback = new Feedback(feedbackId, cardRating, cardId, reviewId);
                            }
                        }
                    }
                }
                catch (Exception e)
                {
                    Console.WriteLine(e.Message);
                }
                return feedback;
            }
        }
    }
}
