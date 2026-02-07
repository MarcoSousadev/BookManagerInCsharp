using BookManager.Model.enums;
using System.ComponentModel.DataAnnotations;

namespace BookManager.Model.RequestTypes
{
    public class BookRequestType
    {

        [StringLength(120, MinimumLength = 2)]
        public string Title { get; set; } = String.Empty;

        
        [StringLength(120, MinimumLength = 2)]
        public string Author { get; set; } = String.Empty;


        [Range(0.1, 300)]
        public decimal Price { get; set; }

        [Range(1, 10000)]
        public int Stock { get; set; }
        public Genre BookGenre { get; set; }

    }
}
