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
            return this.flashcardRepository.GetAllFlashcardsInDeck(deckID);
        }
        public void CreateFlashcard(Flashcard card)
        {
            flashcardRepository.CreateFlashcard(card);
        }
        public void DeleteFlashcard(int cardId)
        {
            flashcardRepository.DeleteFlashcard(cardId);
        }
        public void UpdateFlashcard(Flashcard card)
        {
            flashcardRepository.UpdateFlashcard(card);
        }
        public Flashcard GetFlashcardById(int cardId)
        {
            return flashcardRepository.GetFlashcardById(cardId);
        }
    }
}
