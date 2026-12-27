using SmaFlaCa_Domain.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace SmaFlaCa_IBLL.Interfaces
{
    public interface ILibraryService
    {
        List<Deck> GetAllDecksInLibrary(int userId);
        void SaveLibraryRecord(Library libraryRecord);
    }
}
