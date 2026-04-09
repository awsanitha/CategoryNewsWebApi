using BLL.DTOs;
using DAL.Models;
using DAL.Repos;
using System.Collections.Generic;
using System.Linq;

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
            return Convert(_repo.Get());
        }

        public List<CategoryDTOs> Get10()
        {
            var data = _repo.Get().Where(e => e.Id < 11).ToList();
            return Convert(data);
        }

        public CategoryDTOs? Get(int id)
        {
            var item = _repo.Get(id);
            return item == null ? null : Convert(item);
        }

        public bool Create(CategoryDTOs category)
        {
            return _repo.Create(Convert(category));
        }

        public bool Update(CategoryDTOs category)
        {
            return _repo.Update(Convert(category));
        }

        public bool Delete(int id)
        {
            return _repo.Delete(id);
        }

        private static List<CategoryDTOs> Convert(List<Category> categories)
        {
            var data = new List<CategoryDTOs>();
            foreach (var c in categories)
                data.Add(Convert(c));
            return data;
        }

        private static CategoryDTOs Convert(Category category)
        {
            return new CategoryDTOs { Id = category.Id, Name = category.Name };
        }

        private static Category Convert(CategoryDTOs dto)
        {
            return new Category { Id = dto.Id, Name = dto.Name };
        }
    }
}
