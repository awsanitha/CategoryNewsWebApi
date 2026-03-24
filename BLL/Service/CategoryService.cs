using BLL.DTOs;
using DAL.Models;
using DAL.Repos;
using System.Collections.Generic;
using System.Linq;

namespace BLL.Service
{
    public class CategoryService
    {
        private readonly CategoryRepo repo;

        public CategoryService(CategoryRepo categoryRepo)
        {
            repo = categoryRepo;
        }

        public List<CategoryDTOs> Get()
        {
            var data = repo.Get();
            return Convert(data);
        }

        public List<CategoryDTOs> Get10()
        {
            var data = from e in repo.Get()
                       where e.Id < 11
                       select e;
            return Convert(data.ToList());
        }

        public CategoryDTOs Get(int id)
        {
            return Convert(repo.Get(id));
        }

        public bool Create(CategoryDTOs category)
        {
            var data = Convert(category);
            return repo.Create(data);
        }

        public bool Update(CategoryDTOs category)
        {
            var data = Convert(category);
            return repo.Update(data);
        }

        public bool Delete(int id)
        {
            return repo.Delete(id);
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