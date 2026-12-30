using System;
using System.Collections.Generic;
using System.Text;
using SmaFlaCa_IBLL.Interfaces;
using SmaFlaCa_IDAL.Interfaces;
using SmaFlaCa_Domain.Models;

namespace SmaFlaCa_BLL.Services
{
    public class DeckService : IDeckService
    {
        private IDeckRepository deckRepository;
        public DeckService(IDeckRepository deckRepository)
        {
            this.deckRepository = deckRepository;
        }
        public int CreateDeck(Deck deck)
        {
            return deckRepository.CreateDeck(deck);
        }
        public int DeleteDeck(int deckId)
        {
            return deckRepository.DeleteDeck(deckId);
        }
        public int UpdateDeck(Deck deck)
        {
            return deckRepository.UpdateDeck(deck);
        }
        public List<Deck>GetDecksSharedByOthers(int userId)
        {
            return deckRepository.GetDecksSharedByOthers(userId);
        }
    }
}
