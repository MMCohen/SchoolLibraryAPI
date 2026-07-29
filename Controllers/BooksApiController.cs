using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using SchoolLibraryAPI.Models;
using SchoolLibraryAPI.Repositories;

namespace SchoolLibraryAPI.Controllers;

[ApiController]
[Route("[controller]")]
public class BooksApiController : ControllerBase
{
    private IBookRepsitory _BookRepository;

    public BooksApiController(IBookRepsitory bookRepsitory)
    {
        _BookRepository = bookRepsitory;
    }


    [HttpGet]
    public ActionResult<IEnumerable<Books>> GetAll()
    {
        var books = _BookRepository.GetAll();
        return Ok(books);
    }
}
