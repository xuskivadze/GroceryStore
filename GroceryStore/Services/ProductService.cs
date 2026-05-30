using AutoMapper;
using GroceryStore.Dto;
using GroceryStore.Entities;
using GroceryStore.Interfaces;

namespace GroceryStore.Services
{
    public class ProductService : IProductService
    {
        private readonly IUnitOfWork _uow;
        private readonly IMapper _mapper;

        public ProductService(IUnitOfWork uow, IMapper mapper)
        {
            _uow = uow;
            _mapper = mapper;
        }

        public async Task<List<ProductDto>> GetAllAsync()
        {
            var products = await _uow.Products.GetAllAsync();
            return _mapper.Map<List<ProductDto>>(products);
        }

        public async Task<ProductDto> GetByIdAsync(int id)
        {
            var product = await _uow.Products.GetByIdAsync(id)
                ?? throw new Exception("Product not found");

            return _mapper.Map<ProductDto>(product);
        }

        public async Task CreateAsync(CreateProductDto dto)
        {
            var product = _mapper.Map<Product>(dto);
            await _uow.Products.AddAsync(product);
            await _uow.SaveAsync();
        }

        public async Task UpdateAsync(int id, UpdateProductDto dto)
        {
            var product = await _uow.Products.GetByIdAsync(id)
                ?? throw new Exception("Product not found");

            _mapper.Map(dto, product);
            _uow.Products.Update(product);
            await _uow.SaveAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var product = await _uow.Products.GetByIdAsync(id)
                ?? throw new Exception("Product not found");

            _uow.Products.Delete(product);
            await _uow.SaveAsync();
        }


        public async Task<PagedResult<ProductDto>> GetPagedProductsAsync(int pageNumber, int pageSize)
        {
            if (pageNumber <= 0) pageNumber = 1;
            if (pageSize <= 0) pageSize = 10;

            var (items, totalCount) = await _uow.Products.GetPagedAsync(pageNumber, pageSize, p => p.Category, p => p.Brand);

            var dtos = _mapper.Map<List<ProductDto>>(items);

            return new PagedResult<ProductDto>(dtos, totalCount, pageNumber, pageSize);
        }
    }
}
