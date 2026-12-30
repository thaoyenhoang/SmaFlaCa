using SmaFlaCa_Domain.Models;
using SmaFlaCa_IBLL.Interfaces;
using SmaFlaCa_IDAL.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace SmaFlaCa_BLL.Services
{
    public class LibraryService:ILibraryService
    {
        private ILibraryRepository libraryRepository;
        public LibraryService(ILibraryRepository libraryRepository)
        {
            this.libraryRepository = libraryRepository;
        }
        public List<Deck> GetAllDecksInLibrary(int userId)
        {
            return libraryRepository.GetAllDecksInLibrary(userId);
        }
        public int SaveLibraryRecord(Library libraryRecord)
        {
            return libraryRepository.SaveLibraryRecord(libraryRecord);
        }
    }
}
