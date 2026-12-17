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
        public List<Deck> GetAllDecks(int userId)
        {
            return deckRepository.GetAllDecks(userId);
        }
        public void CreateDeck(Deck deck, int userID)
        {
            deckRepository.CreateDeck(deck, userID);
        }
        public void DeleteDeck(int deckId)
        {
            deckRepository.DeleteDeck(deckId);
        }
        public void UpdateDeck(Deck deck)
        {
            deckRepository.UpdateDeck(deck);
        }
        public List<Deck>GetDecksSharedByOthers(int userId)
        {
            return deckRepository.GetDecksSharedByOthers(userId);
        }
    }
}
