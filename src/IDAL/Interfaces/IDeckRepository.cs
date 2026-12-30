using System;
using System.Collections.Generic;
using System.Text;
using SmaFlaCa_Domain.Models;

namespace SmaFlaCa_IDAL.Interfaces
{
    public interface IDeckRepository
    {
        List<Deck> GetAllDecks(int userId);
        int CreateDeck(Deck deck);
        int DeleteDeck(int deckId);
        int UpdateDeck(Deck deck);
        List<Deck> GetDecksSharedByOthers(int userId);
    }
}
