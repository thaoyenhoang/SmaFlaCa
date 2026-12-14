using System;
using System.Collections.Generic;
using System.Text;
using SmaFlaCa_Domain.Models;

namespace SmaFlaCa_IDAL.Interfaces
{
    public interface IFlashcardRepository
    {
        List<Flashcard> GetAllFlashcardsInDeck(int deckID);
        void CreateFlashcard(Flashcard card);
        void DeleteFlashcard(int cardId);
        void UpdateFlashcard(Flashcard card);
        Flashcard GetFlashcardById(int cardId);
    }
}
