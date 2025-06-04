using ExpenseTrackerAPI.DTO;
using ExpenseTrackerAPI.IRepositories;
using ExpenseTrackerAPI.IServices;
using ExpenseTrackerAPI.Models;

namespace ExpenseTrackerAPI.Services
{
    public class CategoryServices : ICategoryServices
    {
        private readonly ICategoryRepository _categoryRepository;
        private readonly IUserRepository _userRepository;
        public CategoryServices(ICategoryRepository categoryRepository, IUserRepository userRepository)
        {
            _categoryRepository = categoryRepository;
            _userRepository = userRepository;
        }

        public IEnumerable<CategoryDTO> GetAll()
        {
            var categories = _categoryRepository.GetAll();
            return categories.Select(category => new CategoryDTO
            {
                Id = category.Id,
                Name = category.Name,
                Color = category.Color,
                Created = category.Created,
                Updated = category.Updated,
            });
        }

        public CategoryDTO GetById(Guid id)
        {
            var category = _categoryRepository.GetById(id);

            if (category == null) throw new Exception("Not Found");

            return new CategoryDTO
            {
                Id = category.Id,
                Name = category.Name,
                Color = category.Color,
                Created = category.Created,
                Updated = category.Updated,
            };
        }

        public CategoryDTO Create(CategoryCreateDTO categoryDTO)
        {
            var user = _userRepository.GetById(categoryDTO.UserId);

            if (user == null) throw new ArgumentException($"User with ID '{categoryDTO.UserId}' not found.");

            Category category = new Category
            {
                Name = categoryDTO.Name,
                Color = categoryDTO.Color,
                User = user,
            };

            var isSuccess = _categoryRepository.Create(category);
            if(!isSuccess) throw new Exception("Failed to created category.");

            var createdCategory = _categoryRepository.GetById(category.Id);
            if (createdCategory == null) throw new Exception("Created category is not found.");

            return new CategoryDTO
            {
                Id = createdCategory.Id,
                Name = createdCategory.Name,
                Color = createdCategory.Color,
                Created = createdCategory.Created,
                Updated= createdCategory.Updated,
            };
        }

        public CategoryDTO Update(CategoryUpdateDTO categoryDTO)
        {
            var category = _categoryRepository.GetById((Guid)categoryDTO.Id!);

            if (category == null) throw new Exception("Category not found.");

            if(!string.IsNullOrEmpty(categoryDTO.Name)) category.Name = categoryDTO.Name;
            if(!string.IsNullOrEmpty(categoryDTO.Color)) category.Color = categoryDTO.Color;

            category.Updated = DateTime.Now;

            var isSuccess = _categoryRepository.Update(category);
            if (!isSuccess) throw new Exception("Failed to update category.");

            var updatedCategory = _categoryRepository.GetById(category.Id);
            if (updatedCategory == null) throw new Exception("Updated category is not found.");

            return new CategoryDTO
            {
                Id = updatedCategory.Id,
                Name = updatedCategory.Name,
                Color = updatedCategory.Color,
                Created = updatedCategory.Created,
                Updated = updatedCategory.Updated,
            };
            
        }

        public void Delete(Guid id)
        {
            var category = _categoryRepository.GetById(id);

            if (category == null) throw new Exception("Category not found.");

            _categoryRepository.Delete(category);
        }

        public IEnumerable<CategoryDTO> GetPaginated(int currentPage, int itemsPerPage)
        {
            var categories = _categoryRepository.GetPaginated(currentPage, itemsPerPage);

            return categories.Select(category => new CategoryDTO
            {
               Id =  category.Id,
               Name = category.Name,
               Color = category.Color,
               Created = category.Created,
               Updated = category.Updated,
            });
        }

        public int GetTotalPages(int itemsPerPage)
        {
            return _categoryRepository.GetTotalPages(itemsPerPage);
        }

    }
}
