using System;
using System.Collections.Generic;
using System.Text;
using SmaFlaCa_Domain.Models;
using Microsoft.Data.SqlClient;
using SmaFlaCa_IDAL.Interfaces;

namespace SmaFlaCa_DAL.Repositories
{
    public class DeckRepository : IDeckRepository
    {
        private string connectionString;
        public DeckRepository(string connectionString)
        {
            this.connectionString = connectionString;
        }
        public List<Deck> GetAllDecks(int userId)
        {
            List<Deck> decks = new List<Deck>();
            using (var connection = new SqlConnection(connectionString))
            {
                try
                {
                    connection.Open();
                    using (var command = new SqlCommand("SELECT * FROM DECK WHERE UserID = @UserID", connection))
                    {
                        command.Parameters.AddWithValue("@UserID", userId);
                        using (var reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                int id = reader.GetInt32(0);
                                string title = reader.GetString(1);
                                int deckUserId = reader.GetInt32(4);
                                bool isShared = reader.GetBoolean(5);
                                if (reader.IsDBNull(2) && reader.IsDBNull(3))
                                {
                                    decks.Add(new Deck(id, title, deckUserId, isShared));
                                }
                                else if (reader.IsDBNull(2) && !reader.IsDBNull(3))
                                {
                                    string? imagePath = reader.GetString(3);
                                    var deckWithDefaultDescription = Deck.WithDefaultDescription(id, title, imagePath, deckUserId, isShared);
                                    decks.Add(deckWithDefaultDescription);
                                }
                                else if (reader.IsDBNull(3) && !reader.IsDBNull(2))
                                {
                                    string? description = reader.GetString(2);
      
                                    decks.Add(new Deck(id, title, description, deckUserId, isShared));
                                }
                                else
                                {
                                    string? description = reader.GetString(2);
                                    string? imagePath = reader.GetString(3);
                                    decks.Add(new Deck(id, title, description, imagePath, deckUserId, isShared));
                                }
                            }
                              
                            }
                        }
                    }
                catch (Exception e)
                {
                    Console.WriteLine(e.Message);
                }
                return decks;
            }
        }
        public int CreateDeck(Deck deck)
        {
            using (var connection = new SqlConnection(connectionString))
            {
                try
                {
                    connection.Open();
                    using (var command = new SqlCommand("INSERT INTO DECK (deckTitle, deckDescription, deckImagePath, userID, isShared ) OUTPUT INSERTED.DeckID VALUES (@deckTitle, @deckDescription, @deckImagePath, @userID, @isShared)", connection))
                    {
                        command.Parameters.AddWithValue("@deckTitle", deck.deckTitle);
                        command.Parameters.AddWithValue("@isShared", deck.isShared);
                        command.Parameters.AddWithValue("@userID", deck.deckUserId);
                        if (deck.deckDescription == null)
                        {
                            command.Parameters.AddWithValue("@deckDescription", DBNull.Value);
                        }
                        else
                        {
                            command.Parameters.AddWithValue("@deckDescription", deck.deckDescription);
                        }
                        if (deck.deckImagePath == null)
                        {
                            command.Parameters.AddWithValue("@deckImagePath", DBNull.Value);
                        }
                        else
                        {
                            command.Parameters.AddWithValue("@deckImagePath", deck.deckImagePath);
                        }
                        return (int)command.ExecuteScalar();
                    }
                }
                      
                catch (Exception e)
                {
                    throw new Exception("An error occurred while creating the deck.", e);
                }
            }
        }

        public int DeleteDeck(int deckId)
        {
            using (var connection = new SqlConnection(connectionString))
            {
                try
                {
                    connection.Open();
                    using (var command = new SqlCommand("DELETE FROM DECK WHERE deckId = @deckId", connection))
                    {
                        command.Parameters.AddWithValue("@deckId", deckId);
                        return command.ExecuteNonQuery();
                    } 
                }
                catch (Exception e)
                {
                    throw new Exception("An error occurred while deleting the deck.", e);
                }
            }
        }
        public int UpdateDeck(Deck deck)
        {
            using (var connection = new SqlConnection(connectionString))
            {
                try
                {
                    connection.Open();
                    using (var command = new SqlCommand("UPDATE DECK SET DeckTitle = @updatedDeckTitle, DeckDescription = @updatedDeckDescription, DeckImagePath = @updatedDeckImagePath, IsShared=@IsShared WHERE DeckId = @deckId", connection))
                    {
                        command.Parameters.AddWithValue("@deckId", deck.deckId);
                        command.Parameters.AddWithValue("@updatedDeckTitle", deck.deckTitle);
                        command.Parameters.AddWithValue("@IsShared", deck.isShared);
                        if (deck.deckDescription == null)
                        {
                            command.Parameters.AddWithValue("@updatedDeckDescription", DBNull.Value);
                        }
                        else
                        {
                            command.Parameters.AddWithValue("@updatedDeckDescription", deck.deckDescription);
                        }
                        if (deck.deckImagePath == null)
                        {
                            command.Parameters.AddWithValue("@updatedDeckImagePath", DBNull.Value);
                        }
                        else
                        {
                            command.Parameters.AddWithValue("@updatedDeckImagePath", deck.deckImagePath);
                        }
                        return command.ExecuteNonQuery();
                    }
                }
                catch (Exception e)
                {
                    throw new Exception("An error occurred while updating the deck.", e);
                }
            }
        }
        public List<Deck> GetDecksSharedByOthers(int userId)
        {
            List<Deck> decks = new List<Deck>();
            using (var connection = new SqlConnection(connectionString))
            {
                try
                {
                    connection.Open();
                    using (var command = new SqlCommand("SELECT * FROM DECK WHERE NOT UserID = @UserID AND IsShared = 1", connection))
                    {
                        command.Parameters.AddWithValue("@UserID", userId);
                        using (var reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                int id = reader.GetInt32(0);
                                string title = reader.GetString(1);
                                int deckUserId = reader.GetInt32(4);
                                bool isShared = reader.GetBoolean(5);
                                if (reader.IsDBNull(2) && reader.IsDBNull(3))
                                {
                                    decks.Add(new Deck(id, title,deckUserId,isShared));
                                }
                                else if (reader.IsDBNull(2) && !reader.IsDBNull(3))
                                {
                                    string? imagePath = reader.GetString(3);
                                    var deckWithDefaultDescription = Deck.WithDefaultDescription(id, title, imagePath, deckUserId,isShared);
                                    decks.Add(deckWithDefaultDescription);
                                }
                                else if (reader.IsDBNull(3) && !reader.IsDBNull(2))
                                {
                                    string? description = reader.GetString(2);

                                    decks.Add(new Deck(id, title, description, deckUserId, isShared));
                                }
                                else
                                {
                                    string? description = reader.GetString(2);
                                    string? imagePath = reader.GetString(3);
                                    decks.Add(new Deck(id, title, description, imagePath, deckUserId, isShared));
                                }
                            }

                        }
                    }
                }
                catch (Exception e)
                {
                    Console.WriteLine(e.Message);
                }
                return decks;
            }
        }
    }
}
    
