using System;
using System.Collections.Generic;
using System.Text;
using SmaFlaCa_Domain.Models;

namespace SmaFlaCa_IBLL.Interfaces
{
    public interface IDeckService
    {
        List<Deck> GetAllDecks();
        bool CreateDeck(Deck deck);
        bool DeleteDeck(int deckId);
        bool UpdateDeck(Deck deck);
    }
}
