using DAL.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;

namespace DAL.Repos
{
    public class NewsRepo
    {
        private readonly CategoryDBContext db;

        public NewsRepo(CategoryDBContext context)
        {
            db = context;
        }

        public List<News> Get()
        {
            return db.News.ToList();
        }

        public News Get(int id)
        {
            return db.News.Find(id);
        }

        public bool Create(News news)
        {
            db.News.Add(news);
            return db.SaveChanges() > 0;
        }

        public bool Update(News news)
        {
            var exempp = Get(news.Id);
            db.Entry(exempp).CurrentValues.SetValues(news);
            return db.SaveChanges() > 0;
        }

        public bool Delete(int id)
        {
            var exemp = Get(id);
            db.News.Remove(exemp);
            return db.SaveChanges() > 0;
        }
    }
}
