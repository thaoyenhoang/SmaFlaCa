using System;
using System.Collections.Generic;
using System.Text;
using SmaFlaCa_Domain.Models;

namespace SmaFlaCa_IDAL.Interfaces
{
    public interface IFlashcardRepository
    {
        List<Flashcard> GetAllFlashcardsInDeck(int deckID);
        int CreateFlashcard(Flashcard card);
        int DeleteFlashcard(int cardId);
        int UpdateFlashcard(Flashcard card);
        Flashcard GetFlashcardById(int cardId);
    }
}
