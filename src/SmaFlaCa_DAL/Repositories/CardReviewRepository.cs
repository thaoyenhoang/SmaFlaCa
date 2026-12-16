using System;
using System.Collections.Generic;
using System.Text;
using SmaFlaCa_Domain.Models;
using Microsoft.Data.SqlClient;
using SmaFlaCa_IDAL.Interfaces;
using System.Security.Cryptography.X509Certificates;
namespace SmaFlaCa_DAL.Repositories
{
    public class CardReviewRepository: ICardReviewRepository
    {
        private string connectionString;
        public CardReviewRepository(string connectionString)
        {
            this.connectionString = connectionString;
        }
        public int CreateCardReview(CardReview cardReview)
        {
            using (var connection = new SqlConnection(connectionString))
            {
                try
                {
                    connection.Open();
                    using (var command = new SqlCommand("INSERT INTO dbo.CardReview (CurrentReviewDate, UserID, DeckID) OUTPUT INSERTED.ReviewID VALUES (@CurrentReviewDate, @UserId, @DeckID);", connection))
                    {
                        command.Parameters.AddWithValue("@CurrentReviewDate", cardReview.currentReviewDate);
                        command.Parameters.AddWithValue("@UserId", cardReview.userId);
                        command.Parameters.AddWithValue("@DeckID", cardReview.deckId);
                        return (int)command.ExecuteScalar();
                    }
                }
                catch (Exception e)
                {
                    throw new Exception("An error occurred while creating the card review.", e);
                }
            }    
        }
        public CardReview GetCardReviewById(int reviewId)
        {
            CardReview? review = null;
            using (var connection = new SqlConnection(connectionString))
            {
                try
                {
                    connection.Open();
                    using (var command = new SqlCommand("SELECT * FROM CardReview WHERE ReviewID = @ReviewID", connection))
                    {
                        command.Parameters.AddWithValue("@ReviewID", reviewId);
                        using (var reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                DateTime currentReview = reader.GetDateTime(1);
                                DateOnly currentReviewDate = DateOnly.FromDateTime(currentReview);
                                int userId = reader.GetInt32(3);
                                int deckId = reader.GetInt32(4);
                                if (reader.IsDBNull(2))
                                {
                                    review = new CardReview(reviewId, currentReviewDate, userId, deckId);
                                }
                                else
                                {
                                    DateTime nextReview = reader.GetDateTime(2);
                                    DateOnly nextReviewDate = DateOnly.FromDateTime(nextReview);
                                    review = new CardReview(reviewId, currentReviewDate, nextReviewDate, userId, deckId);
                                }
                                
                            }
                        }
                        return review;
                    }
                }
                catch(Exception e)
                {
                    Console.WriteLine(e.Message);
                }
                return review;
             }
        }

        public void UpdateNextReviewDate(CardReview cardReview)
        {
            using (var connection = new SqlConnection(connectionString))
            {
                try
                {
                    connection.Open();
                    using (var command = new SqlCommand("UPDATE CardReview SET NextReviewDate = @nextReviewDate WHERE ReviewID = @reviewId", connection))
                    {
                        command.Parameters.AddWithValue("@nextReviewDate", cardReview.nextReviewDate);
                        command.Parameters.AddWithValue("reviewId", cardReview.reviewId);
                        command.ExecuteNonQuery();
                    }
                }
                catch (Exception e)
                {
                    Console.WriteLine(e.Message);
                }
            }
        }
    }
}

