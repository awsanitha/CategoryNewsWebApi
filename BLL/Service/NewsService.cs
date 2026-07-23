using BLL.DTOs;
using DAL.Models;
using DAL.Repos;
using System.Collections.Generic;
using System.Linq;

namespace BLL.Service
{
    public class NewsService
    {
        public static List<NewsDTOs> Get()
        {
            var data = NewsRepo.Get();
            return Convert(data);
        }

        public static List<NewsDTOs> Get10()
        {
            var data = from e in NewsRepo.Get()
                       where e.Id < 11
                       select e;
            return Convert(data.ToList());
        }

        public static NewsDTOs? Get(int id)
        {
            var news = NewsRepo.Get(id);
            return news == null ? null : Convert(news);
        }

        public static bool Create(NewsDTOs news)
        {
            var data = ConvertToEntity(news);
            return NewsRepo.Create(data);
        }

        public static bool Update(NewsDTOs news)
        {
            var data = ConvertToEntity(news);
            return NewsRepo.Update(data);
        }

        public static bool Delete(int id)
        {
            return NewsRepo.Delete(id);
        }

        private static List<NewsDTOs> Convert(List<News> news)
        {
            var data = new List<NewsDTOs>();
            foreach (News news1 in news)
            {
                data.Add(Convert(news1));
            }
            return data;
        }

        private static NewsDTOs Convert(News news)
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

        private static News ConvertToEntity(NewsDTOs news)
        {
            return new News()
            {
                Id = news.Id,
                Title = news.Title ?? string.Empty,
                Description = news.Description ?? string.Empty,
                CID = news.CID,
                Data = news.Data
            };
        }
    }
}
