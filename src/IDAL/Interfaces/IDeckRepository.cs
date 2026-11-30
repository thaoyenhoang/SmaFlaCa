using System;
using System.Collections.Generic;
using System.Text;
using SmaFlaCa_Domain.Models;

namespace SmaFlaCa_IDAL.Interfaces
{
    public interface IDeckRepository
    {
        List<Deck> GetAllDecks();
        bool CreateDeck(Deck deck);
        bool DeleteDeck(int deckId);
        bool UpdateDeck(Deck deck);
    }
}
