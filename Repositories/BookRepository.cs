using SchoolLibraryAPI.Models;

namespace SchoolLibraryAPI.Repositories;

public class BookRepository : IBookRepsitory
{
    int _nextId = 11;

    List<Books> _BookRepository = new List<Books>
    {
         new Books { Id = 1, Title = "Harry Potter and the Sorcerer's Stone", Author = "J.K. Rowling", Genre = "Fiction", Year = 1997, IsAvailable = true },
         new Books {Id = 2, Title = "The Hobbit", Author = "J.R.R. Tolkien", Genre = "Fiction", Year = 1937, IsAvailable = false },
         new Books {Id = 3, Title = "A Brief History of Time", Author = "Stephen Hawking", Genre = "Science", Year = 1988, IsAvailable = true },
         new Books {Id = 4, Title = "Sapiens", Author = "Yuval Noah Harari", Genre = "NonFiction", Year = 2011, IsAvailable = true },
         new Books {Id = 5, Title = "1984", Author = "George Orwell", Genre = "Fiction", Year = 1949, IsAvailable = false },
         new Books {Id = 6, Title = "The Selfish Gene", Author = "Richard Dawkins", Genre = "Science", Year = 1976, IsAvailable = true },
         new Books {Id = 7, Title = "Educated", Author = "Tara Westover", Genre = "NonFiction", Year = 2018, IsAvailable = true },
         new Books {Id = 8, Title = "The Great Gatsby", Author = "F. Scott Fitzgerald", Genre = "Fiction", Year = 1925, IsAvailable = true },
         new Books {Id = 9, Title = "Cosmos", Author = "Carl Sagan", Genre = "Science", Year = 1980, IsAvailable = false },
         new Books {Id = 10, Title = "Thinking, Fast and Slow", Author = "Daniel Kahneman", Genre = "NonFiction", Year = 2011, IsAvailable = true }

    };

    public async Task<IEnumerable<Books>> GetAll()
    {
        await Task.Delay(10);
        return _BookRepository;
    }

    public async Task<Books?> GetById(int id)
    {
        await Task.Delay(10);
        var book = _BookRepository.FirstOrDefault(b => b.Id == id);

        if (book == null)
        {
            return null;
        }

        return book;
    }

    public async Task<Books> Create(Books book)
    {
        await Task.Delay(10);
        book.Id = _nextId++;
        _BookRepository.Add(book);

        return book;
    }



}
