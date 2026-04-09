using DAL.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;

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

        public bool Create(Category category)
        {
            _db.Categories.Add(category);
            return _db.SaveChanges() > 0;
        }

        public bool Update(Category category)
        {
            var existing = Get(category.Id);
            if (existing == null) return false;
            _db.Entry(existing).CurrentValues.SetValues(category);
            return _db.SaveChanges() > 0;
        }

        public bool Delete(int id)
        {
            var existing = Get(id);
            if (existing == null) return false;
            _db.Categories.Remove(existing);
            return _db.SaveChanges() > 0;
        }
    }
}
