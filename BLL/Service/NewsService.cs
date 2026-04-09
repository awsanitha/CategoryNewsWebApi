using BLL.DTOs;
using DAL.Models;
using DAL.Repos;
using System.Collections.Generic;
using System.Linq;

namespace BLL.Service
{
    public class NewsService
    {
        private readonly NewsRepo _repo;

        public NewsService(NewsRepo repo)
        {
            _repo = repo;
        }

        public List<NewsDTOs> Get()
        {
            return Convert(_repo.Get());
        }

        public List<NewsDTOs> Get10()
        {
            var data = _repo.Get().Where(e => e.Id < 11).ToList();
            return Convert(data);
        }

        public NewsDTOs? Get(int id)
        {
            var item = _repo.Get(id);
            return item == null ? null : Convert(item);
        }

        public bool Create(NewsDTOs news)
        {
            return _repo.Create(Convert(news));
        }

        public bool Update(NewsDTOs news)
        {
            return _repo.Update(Convert(news));
        }

        public bool Delete(int id)
        {
            return _repo.Delete(id);
        }

        private static List<NewsDTOs> Convert(List<News> newsList)
        {
            var data = new List<NewsDTOs>();
            foreach (var n in newsList)
                data.Add(Convert(n));
            return data;
        }

        private static NewsDTOs Convert(News news)
        {
            return new NewsDTOs
            {
                Id = news.Id,
                Title = news.Title,
                Description = news.Description,
                CID = news.CID,
                Data = news.Data
            };
        }

        private static News Convert(NewsDTOs dto)
        {
            return new News
            {
                Id = dto.Id,
                Title = dto.Title,
                Description = dto.Description,
                CID = dto.CID,
                Data = dto.Data
            };
        }
    }
}
