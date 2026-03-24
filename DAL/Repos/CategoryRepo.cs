using DAL.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;

namespace DAL.Repos
{
    public class CategoryRepo
    {
        private readonly CategoryDBContext db;

        public CategoryRepo(CategoryDBContext context)
        {
            db = context;
        }

        public List<Category> Get()
        {
            return db.Categories.ToList();
        }

        public Category Get(int id)
        {
            return db.Categories.Find(id);
        }

        public bool Create(Category catago)
        {
            db.Categories.Add(catago);
            return db.SaveChanges() > 0;
        }

        public bool Update(Category catago)
        {
            var exempp = Get(catago.Id);
            db.Entry(exempp).CurrentValues.SetValues(catago);
            return db.SaveChanges() > 0;
        }

        public bool Delete(int id)
        {
            var exemp = Get(id);
            db.Categories.Remove(exemp);
            return db.SaveChanges() > 0;
        }
    }
}
