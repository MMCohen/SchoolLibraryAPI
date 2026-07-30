using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using SchoolLibraryAPI.Models;
using SchoolLibraryAPI.Repositories;

namespace SchoolLibraryAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class BooksController : ControllerBase
{
    private IBookRepsitory _BookRepository;

    public BooksController(IBookRepsitory bookRepsitory)
    {
        _BookRepository = bookRepsitory;
    }


    [HttpGet]
    public async Task<ActionResult<IEnumerable<Books>>> GetAll()
    {
        var books = await _BookRepository.GetAll();
        return Ok(books);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<Books>> GetById(int id)
    {
        var book = await _BookRepository.GetById(id);

        if (book == null)
        {
            return NotFound();
        }
        return Ok(book);
    }

    [HttpPost]
    public async Task<ActionResult<Books>> Create(Books book)
    {
        var newBook = await _BookRepository.Create(book);

        return newBook;
    }



}
