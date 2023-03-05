using BookStore.Models;

namespace BookStore.Repository
{
    public class BookRepository
    {
        public List<BookModel> GetallBooks() 
        {
            return DataSource() ;
        }

        public BookModel GetBookbyid(int id)
        {
            return DataSource().Where(x=>x.Id==id).FirstOrDefault();
        }
          
        public List<BookModel> SearchBook(string title, string author)
        {
            return DataSource().Where(x=>x.title.Contains(title) && x.author.Contains(author)).ToList();
        }

        private List<BookModel> DataSource()
        {
            return new List<BookModel>()
            {
                new BookModel { Id = 1, title="Java", author="Dawood"},
                new BookModel { Id = 2, title = "ASP.Net", author = "Mansoor" },
                new BookModel { Id = 3, title = "Python", author = "Ashar" },
                new BookModel { Id = 4, title = "JavaScript", author = "Dhalha" },
            };
        }
    }
}
