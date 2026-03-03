using BLL.DTOs;
using DAL.Models;
using DAL.Repos;

namespace BLL.Service
{
    public class CategoryService
    {
        private readonly CategoryRepo _repo;
        
        public CategoryService(CategoryRepo repo)
        {
            _repo = repo;
        }
        
        public List<CategoryDTOs> Get()
        {
            var data = _repo.Get();
            return Convert(data);
        }

        public List<CategoryDTOs> Get10()
        {
            var data = from e in _repo.Get()
                       where e.Id < 11
                       select e;
            return Convert(data.ToList());
        }
        
        public CategoryDTOs? Get(int id)
        {
            var category = _repo.Get(id);
            return category != null ? Convert(category) : null;
        }

        public bool Create(CategoryDTOs category)
        {
            var data = Convert(category);
            return _repo.Create(data);
        }
        
        public bool Update(CategoryDTOs category)
        {
            var data = Convert(category);
            return _repo.Update(data);
        }

        public bool Delete(int id)
        {
            return _repo.Delete(id);
        }

        static List<CategoryDTOs> Convert(List<Category> category)
        {
            var data = new List<CategoryDTOs>();
            foreach (Category categoryes in category)
            {
                data.Add(Convert(categoryes));
            }
            return data;
        }

        static CategoryDTOs Convert(Category category)
        {
            return new CategoryDTOs()
            {
                Id = category.Id,
                Name = category.Name
            };
        }
        
        private static Category Convert(CategoryDTOs category)
        {
            return new Category()
            {
                Id = category.Id,
                Name = category.Name
            };
        }
    }
}