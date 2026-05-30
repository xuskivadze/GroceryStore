using AutoMapper;
using GroceryStore.Dto;
using GroceryStore.Entities;
using GroceryStore.Interfaces;

namespace GroceryStore.Services
{
    public class CategoryService : ICategoryService
    {
        private readonly IUnitOfWork _uow;
        private readonly IMapper _mapper;

        public CategoryService(IUnitOfWork uow, IMapper mapper)
        {
            _uow = uow;
            _mapper = mapper;
        }

        public async Task<List<CategoryDto>> GetAllAsync()
            => _mapper.Map<List<CategoryDto>>(await _uow.Categories.GetAllAsync());

        public async Task<CategoryDto> GetByIdAsync(int id)
            => _mapper.Map<CategoryDto>(
                await _uow.Categories.GetByIdAsync(id)
                ?? throw new Exception("Category not found"));

        public async Task CreateAsync(CreateCategoryDto dto)
        {
            await _uow.Categories.AddAsync(_mapper.Map<Category>(dto));
            await _uow.SaveAsync();
        }

        public async Task UpdateAsync(int id, UpdateCategoryDto dto)
        {
            var entity = await _uow.Categories.GetByIdAsync(id)
                ?? throw new Exception("Category not found");

            _mapper.Map(dto, entity);
            _uow.Categories.Update(entity);
            await _uow.SaveAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var entity = await _uow.Categories.GetByIdAsync(id)
                ?? throw new Exception("Category not found");

            _uow.Categories.Delete(entity);
            await _uow.SaveAsync();
        }
    }
}
