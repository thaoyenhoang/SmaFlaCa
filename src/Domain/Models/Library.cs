using System;
using System.Collections.Generic;
using System.Text;

namespace SmaFlaCa_Domain.Models
{
    public class Library
    {
        public int userId { get; set; }
        public int deckId { get; set; }
        public DateTime savedAt { get; set; }
        public Library() { }
        public Library(int userId, int deckId, DateTime savedAt)
        {
            this.userId = userId;
            this.deckId = deckId;
            this.savedAt = savedAt;
        }
    }
}
