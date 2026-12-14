using System;
using System.Collections.Generic;
using System.Text;
using SmaFlaCa_Domain.Models;

namespace SmaFlaCa_IBLL.Interfaces
{
    public interface IFlashcardService
    {
        List<Flashcard> GetAllFlashcardsInDeck(int deckID);
        void CreateFlashcard(Flashcard card);

        void DeleteFlashcard(int cardId);
        Flashcard GetFlashcardById(int cardId);
        void UpdateFlashcard(Flashcard card);
    }
}
