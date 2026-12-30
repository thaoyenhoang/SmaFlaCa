using System;
using System.Collections.Generic;
using System.Dynamic;
using System.Text;
using SmaFlaCa_Domain.Models;
using Microsoft.Data.SqlClient;
using SmaFlaCa_IDAL.Interfaces;
namespace SmaFlaCa_DAL.Repositories
{
    public class LibraryRepository:ILibraryRepository
    {
        private string connectionString;
        public LibraryRepository(string connectionString)
        {
            this.connectionString = connectionString;
        }
        public List<Deck> GetAllDecksInLibrary(int userId)
        {
            List<Deck> decks = new List<Deck>();
            using(var connection = new SqlConnection(connectionString))
            {
                try
                {
                    connection.Open();
                    using (var command = new SqlCommand("SELECT DECK.DeckID,DECK.DeckTitle,DECK.DeckDescription,DECK.DeckImagePath,DECK.UserID, DECK.IsShared FROM Library INNER JOIN DECK ON Library.DeckID = DECK.DeckID WHERE Library.UserID = @UserID;", connection))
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

        public int SaveLibraryRecord(Library libraryRecord)
        {
            using(var connection = new SqlConnection(connectionString))
            {
                try
                {
                    connection.Open();
                    using (var command = new SqlCommand("INSERT INTO Library (UserID, DeckID, SavedAt) VALUES (@UserID, @DeckID, @SavedAt)", connection))
                    {
                        command.Parameters.AddWithValue("@UserID", libraryRecord.userId);
                        command.Parameters.AddWithValue("@DeckID", libraryRecord.deckId);
                        command.Parameters.AddWithValue("@SavedAt", libraryRecord.savedAt);
                        return command.ExecuteNonQuery();
                    }
                }
                catch (Exception e)
                {
                    throw new Exception("There was an error while saving the deck to library", e);
                }
            }
        }
                
    }
}
        
    
