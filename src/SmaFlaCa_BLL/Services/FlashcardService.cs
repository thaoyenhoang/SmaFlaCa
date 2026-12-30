using SmaFlaCa_Domain.Models;
using SmaFlaCa_IBLL.Interfaces;
using SmaFlaCa_IDAL.Interfaces;
using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;

namespace SmaFlaCa_BLL.Services
{
    public class FlashcardService : IFlashcardService
    {
        private IFlashcardRepository flashcardRepository;
        public FlashcardService(IFlashcardRepository flashcardRepository)
        {
            this.flashcardRepository = flashcardRepository;
        }
        public List<Flashcard> GetAllFlashcardsInDeck(int deckID)
        {
            return flashcardRepository.GetAllFlashcardsInDeck(deckID);
        }
        public int CreateFlashcard(Flashcard card)
        {
            return flashcardRepository.CreateFlashcard(card);
        }
        public int DeleteFlashcard(int cardId)
        {
            return flashcardRepository.DeleteFlashcard(cardId);
        }
        public int UpdateFlashcard(Flashcard card)
        {
            return flashcardRepository.UpdateFlashcard(card);
        }
        public Flashcard GetFlashcardById(int cardId)
        {
            return flashcardRepository.GetFlashcardById(cardId);
        }
    }
}
