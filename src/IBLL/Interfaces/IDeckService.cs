using System;
using System.Collections.Generic;
using System.Text;
using SmaFlaCa_Domain.Models;

namespace SmaFlaCa_IBLL.Interfaces
{
    public interface IDeckService
    {
        List<Deck> GetAllDecks(int userId);
        void CreateDeck(Deck deck, int userID);
        void DeleteDeck(int deckId);
        void UpdateDeck(Deck deck);
        List<Deck> GetDecksSharedByOthers(int userId);
    }
}

