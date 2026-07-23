using DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace DAL.Repos
{
    public class NewsRepo
    {
        static CategoryDBContext db;
        static NewsRepo()
        {
            db = new CategoryDBContext();
        }

        public static List<News> Get()
        {
            return db.News.ToList();
        }

        public static News? Get(int id)
        {
            return db.News.Find(id);
        }

        public static bool Create(News news)
        {
            db.News.Add(news);
            return db.SaveChanges() > 0;
        }

        public static bool Update(News news)
        {
            var existing = Get(news.Id);
            if (existing == null) return false;
            db.Entry(existing).CurrentValues.SetValues(news);
            return db.SaveChanges() > 0;
        }

        public static bool Delete(int id)
        {
            var existing = Get(id);
            if (existing == null) return false;
            db.News.Remove(existing);
            return db.SaveChanges() > 0;
        }
    }
}
