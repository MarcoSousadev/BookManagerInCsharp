using BookManager.Model.enums;
using System.ComponentModel.DataAnnotations;

namespace BookManager.Model.ResponsesType
{
    public class BookResponseType
    {
        public string Id { get; set; } = String.Empty;

        public string Title { get; set; } = String.Empty;

        public string Author { get; set; } = String.Empty;


        public decimal Price { get; set; }

        public int Stock { get; set; }
        public Genre BookGenre { get; set; }

    }
}
