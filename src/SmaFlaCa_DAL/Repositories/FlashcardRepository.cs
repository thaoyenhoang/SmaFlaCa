using System;
using System.Collections.Generic;
using System.Text;
using SmaFlaCa_Domain.Models;
using Microsoft.Data.SqlClient;
using System.Security.Cryptography.X509Certificates;
using SmaFlaCa_IDAL.Interfaces;

namespace SmaFlaCa_DAL.Repositories
{
    public class FlashcardRepository : IFlashcardRepository
    {
        private string connectionString;
        public FlashcardRepository(string connectionString)
        {
            this.connectionString = connectionString;
        }
        public List<Flashcard> GetAllFlashcardsInDeck(int deckID)
        {
            List<Flashcard> flashcards = new List<Flashcard>();
            using (var connection = new SqlConnection(connectionString))
            {
                try
                {
                    connection.Open();
                    using (var command = new SqlCommand("SELECT * FROM Flashcards WHERE DeckID = @DeckID", connection))
                    {
                        command.Parameters.AddWithValue("@DeckID", deckID);
                        using (var reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                int cardId = reader.GetInt32(0);
                                string question = reader.GetString(1);
                                string answer = reader.GetString(2);
                                int cardDeckId = reader.GetInt32(4);
                                if (reader.IsDBNull(3))
                                {
                                    flashcards.Add(new Flashcard(cardId, question, answer, cardDeckId));
                                }
                                else
                                {
                                    string? cardImagePath = reader.GetString(3);
                                    flashcards.Add(new Flashcard(cardId, question, answer, cardImagePath, cardDeckId));
                                }
                            }
                        }
                    }
                }
                catch (Exception e)
                {
                    Console.WriteLine(e.Message);
                }
                return flashcards;
            }
        }
        public int CreateFlashcard(Flashcard card)
        {
            using (var connection = new SqlConnection(connectionString))
            {
                try
                {
                    connection.Open();
                    using (var command = new SqlCommand("INSERT INTO Flashcards (Question, Answer, CardImagePath, DeckID) VALUES (@Question, @Answer, @CardImagePath, @DeckID)", connection))
                    {
                        command.Parameters.AddWithValue("@Question", card.question);
                        command.Parameters.AddWithValue("@Answer", card.answer);
                        if (card.cardImagePath == null)
                        {
                            command.Parameters.AddWithValue("@CardImagePath", DBNull.Value);
                        }
                        else
                        {
                            command.Parameters.AddWithValue("@CardImagePath", card.cardImagePath);
                        }
                        command.Parameters.AddWithValue("@DeckID", card.cardDeckId);
                        return command.ExecuteNonQuery();
                    }
                }
                catch (Exception e)
                {
                    throw new Exception("There was an error while creating the card", e);
                }
            }
        }
        public int DeleteFlashcard(int cardId)
        {
            using (var connection = new SqlConnection(connectionString))
            {
                try
                {
                    connection.Open();
                    using (var command = new SqlCommand("DELETE FROM Flashcards WHERE CardID = @CardID", connection))
                    {
                        command.Parameters.AddWithValue("@CardID", cardId);
                        return command.ExecuteNonQuery();
                    }
                }
                catch (Exception e)
                {
                    throw new Exception("There was an error while deleting the card", e);
                }
            }
        }
        public int UpdateFlashcard(Flashcard card)
        {
            using (var connection = new SqlConnection(connectionString))
            {
                try
                {
                    connection.Open();
                    using (var command = new SqlCommand("UPDATE Flashcards SET Question = @updatedCardQuestion, Answer = @updatedCardAnswer, CardImagePath = @updatedCardImagePath WHERE CardID = @originalCardId", connection))
                    {
                        command.Parameters.AddWithValue("@originalCardId", card.cardId);
                        command.Parameters.AddWithValue("@updatedCardQuestion", card.question);
                        command.Parameters.AddWithValue("@updatedCardAnswer", card.answer);
                        if (card.cardImagePath == null)
                        {
                            command.Parameters.AddWithValue("@updatedCardImagePath", DBNull.Value);
                        }
                        else
                        {
                            command.Parameters.AddWithValue("@updatedCardImagePath", card.cardImagePath);
                        }
                        return command.ExecuteNonQuery();
                    }
                }
                catch (Exception e)
                {
                    throw new Exception("There was an error while updating the card", e);
                }
            }
        }
        public Flashcard GetFlashcardById(int cardId)
        {
            Flashcard flashcard = null;
            using (var connection = new SqlConnection(connectionString))
            {
                try
                {
                    connection.Open();
                    using (var command = new SqlCommand("SELECT * FROM Flashcards WHERE CardID = @CardID", connection))
                    {
                        command.Parameters.AddWithValue("@CardID", cardId);
                        using (var reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                int cardDeckId = reader.GetInt32(4);
                                string question = reader.GetString(1);
                                string answer = reader.GetString(2);
                                if (reader.IsDBNull(3))
                                {
                                    flashcard = new Flashcard(cardId, question, answer, cardDeckId);
                                }
                                else
                                {
                                    string? cardImagePath = reader.GetString(3);
                                    flashcard = new Flashcard(cardId, question, answer, cardImagePath, cardDeckId);
                                }
                            }
                        }
                    }
                }
                catch (Exception e)
                {
                    Console.WriteLine(e.Message);
                }
                return flashcard;
            }
        }
    }
}
 
