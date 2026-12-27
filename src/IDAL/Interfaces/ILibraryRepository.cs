using SmaFlaCa_Domain.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace SmaFlaCa_IDAL.Interfaces
{
    public interface ILibraryRepository
    {
        List<Deck> GetAllDecksInLibrary(int userId);
        void SaveLibraryRecord(Library libraryRecord);
    }
}
