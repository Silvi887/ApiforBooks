using Microsoft.AspNetCore.Mvc;

namespace ApiforBooks.Controllers
{

    [ApiController]
    [Route("[controller]")]
    public class BookController : ControllerBase
    {

        [HttpGet]
        public IEnumerable<Book> GetBooks()
        {
            return new List<Book>
            {
                new Book { BookTitle = "Absalom", Description = "Lorem ipsum dolor sit amet...", Price = 15.31m, DateReleased = new DateTime(1988, 1, 20), AuthorNames = "NaydenIvanov", CategoryBook = "Science Fiction" },
                new Book { BookTitle = "After Many a Summer Dies the Swan", Description = "Lorem ipsum dolor sit amet...", Price = 5.26m, DateReleased = new DateTime(1993, 4, 13), AuthorNames = "NaydenIvanov", CategoryBook = "Science Fiction" },
                new Book { BookTitle = "Ah", Description = "Lorem ipsum dolor sit amet...", Price = 3.55m, DateReleased = new DateTime(1983, 7, 19), AuthorNames = "NaydenIvanov", CategoryBook = "Science Fiction" },
                new Book { BookTitle = "Wilderness!", Description = "Lorem ipsum dolor sit amet...", Price = 5.26m, DateReleased = new DateTime(1992, 11, 12), AuthorNames = "NaydenIvanov", CategoryBook = "Science Fiction" },
                new Book { BookTitle = "Alien Corn4 (play)", Description = "Lorem ipsum dolor sit amet...", Price = 3.55m, DateReleased = new DateTime(1993, 4, 13), AuthorNames = "NaydenIvanov", CategoryBook = "Science Fiction" },
                new Book { BookTitle = "The Alien Corn4 (short story)", Description = "Lorem ipsum dolor sit amet...", Price = 5.26m, DateReleased = new DateTime(1993, 4, 13), AuthorNames = "NaydenIvanov", CategoryBook = "Science Fiction" },
                new Book { BookTitle = "All Passion Spent", Description = "Lorem ipsum dolor sit amet...", Price = 3.55m, DateReleased = new DateTime(1993, 4, 13), AuthorNames = "NaydenIvanov", CategoryBook = "Science Fiction" },
                new Book { BookTitle = "All the King's Men", Description = "Lorem ipsum dolor sit amet...", Price = 3.55m, DateReleased = new DateTime(1993, 4, 13), AuthorNames = "NaydenIvanov", CategoryBook = "Science Fiction" },
                new Book { BookTitle = "Wide Sea", Description = "Lorem ipsum dolor sit amet...", Price = 24.89m, DateReleased = new DateTime(1993, 4, 13), AuthorNames = "DeyanTanov", CategoryBook = "Science Fiction" },
                new Book { BookTitle = "Alone on a Side", Description = "Lorem ipsum dolor sit amet...", Price = 24.89m, DateReleased = new DateTime(1993, 4, 13), AuthorNames = "DeyanTanov", CategoryBook = "Science Fiction" }
            };
        }
        //public IActionResult Index()
        //{
        //    return View();
        //}
    }
}
