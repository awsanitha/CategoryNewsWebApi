using DAL.Models;
using System.Collections.Generic;
using System.Linq;

namespace DAL.Repos
{
    public class NewsRepo
    {
        private readonly CategoryDBContext _db;

        public NewsRepo(CategoryDBContext db)
        {
            _db = db;
        }

        public List<News> Get()
        {
            return _db.News.ToList();
        }

        public News? Get(int id)
        {
            return _db.News.Find(id);
        }

        public bool Create(News news)
        {
            _db.News.Add(news);
            return _db.SaveChanges() > 0;
        }

        public bool Update(News news)
        {
            var existing = Get(news.Id);
            if (existing == null) return false;
            _db.Entry(existing).CurrentValues.SetValues(news);
            return _db.SaveChanges() > 0;
        }

        public bool Delete(int id)
        {
            var existing = Get(id);
            if (existing == null) return false;
            _db.News.Remove(existing);
            return _db.SaveChanges() > 0;
        }
    }
}
