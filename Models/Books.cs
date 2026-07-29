namespace SchoolLibraryAPI.Models;


public class Books
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Author { get; set; } = string.Empty;
    public string Genre { get; set; } = string.Empty;
    public int Year { get; set; }
    public bool IsAvailable { get; set; }
}

class sdfsd
{
    Books b = new Books() { Id = 3, Author = "sdfsd"};
}