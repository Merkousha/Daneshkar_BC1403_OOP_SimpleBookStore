using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BookStore;
using static System.Reflection.Metadata.BlobBuilder;


namespace BookStore
{
    public class SearchBook
    {
        private List<Book> _books;

        // سازنده: لیست کتاب‌ها از بیرون داده می‌شود
        public SearchBook(List<Book> books)
        {
            _books = books;
        }

        // فقط وظیفه جستجو دارد
        public List<Book> Search(string keyword)
        {
            return _books
                .Where(b =>
                    b.Title.Contains(keyword, StringComparison.OrdinalIgnoreCase) ||
                    b.Author.Contains(keyword, StringComparison.OrdinalIgnoreCase) ||
                    b.Category.Title.Contains(keyword, StringComparison.OrdinalIgnoreCase))
                .ToList();
        }
    }

}