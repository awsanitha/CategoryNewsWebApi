using DAL.Models;
using Microsoft.EntityFrameworkCore;

namespace DAL.Repos
{
    public class CategoryRepo
    {
        private readonly CategoryDBContext _db;
        
        public CategoryRepo(CategoryDBContext db)
        {
            _db = db;
        }
        
        public List<Category> Get()
        {
            return _db.Categories.ToList();
        }
        
        public Category? Get(int id)
        {
            return _db.Categories.Find(id);
        }
        
        public bool Create(Category catago)
        {
            _db.Categories.Add(catago);
            return _db.SaveChanges() > 0;
        }

        public bool Update(Category catago)
        {
            var exempp = Get(catago.Id);
            if (exempp != null)
            {
                _db.Entry(exempp).CurrentValues.SetValues(catago);
                return _db.SaveChanges() > 0;
            }
            return false;
        }
        
        public bool Delete(int id)
        {
            var exemp = Get(id);
            if (exemp != null)
            {
                _db.Categories.Remove(exemp);
                return _db.SaveChanges() > 0;
            }
            return false;
        }
    }
}
