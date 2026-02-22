using DAL.Models;
using Microsoft.EntityFrameworkCore;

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
            var exempp = Get(news.Id);
            if (exempp != null)
            {
                _db.Entry(exempp).CurrentValues.SetValues(news);
                return _db.SaveChanges() > 0;
            }
            return false;
        }
        
        public bool Delete(int id)
        {
            var exemp = Get(id);
            if (exemp != null)
            {
                _db.News.Remove(exemp);
                return _db.SaveChanges() > 0;
            }
            return false;
        }
    }
}
