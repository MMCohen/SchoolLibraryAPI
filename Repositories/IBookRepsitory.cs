using SchoolLibraryAPI.Models;

namespace SchoolLibraryAPI.Repositories
{
    public interface IBookRepsitory
    {
        IEnumerable<Books> GetAll();
    }
}
