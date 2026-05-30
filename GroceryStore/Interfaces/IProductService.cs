using GroceryStore.Dto;

namespace GroceryStore.Interfaces
{
    public interface IProductService
    {
        Task<List<ProductDto>> GetAllAsync();
        Task<ProductDto> GetByIdAsync(int id);
        Task CreateAsync(CreateProductDto dto);
        Task UpdateAsync(int id, UpdateProductDto dto);
        Task DeleteAsync(int id);

        Task<PagedResult<ProductDto>> GetPagedProductsAsync(int pageNumber, int pageSize);
    }

}
