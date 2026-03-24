using BLL.DTOs;
using DAL.Models;
using DAL.Repos;
using System.Collections.Generic;
using System.Linq;

namespace BLL.Service
{
    public class NewsService
    {
        private readonly NewsRepo repo;

        public NewsService(NewsRepo newsRepo)
        {
            repo = newsRepo;
        }

        public List<NewsDTOs> Get()
        {
            var data = repo.Get();
            return Convert(data);
        }

        public List<NewsDTOs> Get10()
        {
            var data = from e in repo.Get()
                       where e.Id < 11
                       select e;
            return Convert(data.ToList());
        }

        public NewsDTOs Get(int id)
        {
            return Convert(repo.Get(id));
        }

        public bool Create(NewsDTOs news)
        {
            var data = Convert(news);
            return repo.Create(data);
        }

        public bool Update(NewsDTOs news)
        {
            var data = Convert(news);
            return repo.Update(data);
        }

        public bool Delete(int id)
        {
            return repo.Delete(id);
        }

        static List<NewsDTOs> Convert(List<News> news)
        {
            var data = new List<NewsDTOs>();
            foreach (News news1 in news)
            {
                data.Add(Convert(news1));
            }
            return data;
        }

        static NewsDTOs Convert(News news)
        {
            return new NewsDTOs()
            {
                Id = news.Id,
                Title = news.Title,
                Description = news.Description,
                CID = news.CID,
                Data = news.Data
            };
        }

        private static News Convert(NewsDTOs news)
        {
            return new News()
            {
                Id = news.Id,
                Title = news.Title,
                Description = news.Description,
                CID = news.CID,
                Data = news.Data
            };
        }
    }
}

