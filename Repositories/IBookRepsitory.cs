using SchoolLibraryAPI.Models;

namespace SchoolLibraryAPI.Repositories
{
    public interface IBookRepsitory
    {
        Task<IEnumerable<Books>> GetAll();
        Task<Books?> GetById(int id);
        Task<Books> Create(Books book);


    }
}
