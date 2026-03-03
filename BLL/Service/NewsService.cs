using BLL.DTOs;
using DAL.Models;
using DAL.Repos;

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
            var data = _repo.Get();
            return Convert(data);
        }

        public List<NewsDTOs> Get10()
        {
            var data = from e in _repo.Get()
                       where e.Id < 11
                       select e;
            return Convert(data.ToList());
        }
        
        public NewsDTOs? Get(int id)
        {
            var news = _repo.Get(id);
            return news != null ? Convert(news) : null;
        }

        public bool Create(NewsDTOs news)
        {
            var data = ConvertToEntity(news);
            return _repo.Create(data);
        }

        public bool Update(NewsDTOs news)
        {
            var data = ConvertToEntity(news);
            return _repo.Update(data);
        }

        public bool Delete(int id)
        {
            return _repo.Delete(id);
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
                Data = news.Data,
                Category = news.Category
            };
        }
        
        private static News ConvertToEntity(NewsDTOs news)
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

