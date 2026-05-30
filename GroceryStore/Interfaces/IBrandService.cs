using GroceryStore.Dto;

namespace GroceryStore.Interfaces
{
    public interface IBrandService
    {
        Task<List<BrandDto>> GetAllAsync();
        Task<BrandDto> GetByIdAsync(int id);
        Task CreateAsync(CreateBrandDto dto);
        Task UpdateAsync(int id, UpdateBrandDto dto);
        Task DeleteAsync(int id);
    }
}
