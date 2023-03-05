using BookStore.Models;
using BookStore.Repository;
using Microsoft.AspNetCore.Mvc;

namespace BookStore.Controllers
{
    public class BookController : Controller
    {
        private readonly BookRepository _bookRepository = null;
        

        public BookController() 
        {
            _bookRepository =new BookRepository();
                }
        public List<BookModel> GetAllBooks()
        {
            return _bookRepository.GetallBooks();
        }

        public BookModel GetBook(int id) 
        {
            return _bookRepository.GetBookbyid(id);
        }

        public List<BookModel> SearchBook(string Name, string author)
        {
                return _bookRepository.SearchBook(Name, author);
        }
    }
}
