using ApiProject.Models;
using ApiProject.Repository;
namespace ApiProject.UnitWork
{
    public class UnitOfWork
    {
        ITI_newContext _context;
        public GenericRepository<Course> _courseRepository;
        public GenericRepository<Student> _studentRepository;
        public UnitOfWork(ITI_newContext context)
        {
            _context = context;
            _courseRepository = new GenericRepository<Course>(_context);
            _studentRepository = new GenericRepository<Student>(_context);
        }
        public void Save()
        {
            _context.SaveChanges();
        }   
    }
}
