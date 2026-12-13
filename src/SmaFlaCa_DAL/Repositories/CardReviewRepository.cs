using System;
using System.Collections.Generic;
using System.Text;
using SmaFlaCa_Domain.Models;
using Microsoft.Data.SqlClient;
using SmaFlaCa_IDAL.Interfaces;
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
    }
}
