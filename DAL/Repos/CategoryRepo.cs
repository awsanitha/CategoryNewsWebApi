using DAL.Models;
using System.Collections.Generic;
using System.Linq;

namespace DAL.Repos
{
    public class CategoryRepo
    {
        static CategoryDBContext db;
        static CategoryRepo()
        {
            db = new CategoryDBContext();
        }

        public static List<Category> Get()
        {
            return db.Categories.ToList();
        }

        public static Category? Get(int id)
        {
            return db.Categories.Find(id);
        }

        public static bool Create(Category category)
        {
            db.Categories.Add(category);
            return db.SaveChanges() > 0;
        }

        public static bool Update(Category category)
        {
            var existing = Get(category.Id);
            if (existing == null) return false;
            db.Entry(existing).CurrentValues.SetValues(category);
            return db.SaveChanges() > 0;
        }

        public static bool Delete(int id)
        {
            var existing = Get(id);
            if (existing == null) return false;
            db.Categories.Remove(existing);
            return db.SaveChanges() > 0;
        }
    }
}
