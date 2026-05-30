using AutoMapper;
using GroceryStore.Dto;
using GroceryStore.Entities;
using GroceryStore.Interfaces;

namespace GroceryStore.Services
{
    public class BrandService : IBrandService
    {
        private readonly IUnitOfWork _uow;
        private readonly IMapper _mapper;

        public BrandService(IUnitOfWork uow, IMapper mapper)
        {
            _uow = uow;
            _mapper = mapper;
        }

        public async Task<List<BrandDto>> GetAllAsync()
            => _mapper.Map<List<BrandDto>>(await _uow.Brands.GetAllAsync());

        public async Task<BrandDto> GetByIdAsync(int id)
            => _mapper.Map<BrandDto>(
                await _uow.Brands.GetByIdAsync(id)
                ?? throw new Exception("Brand not found"));

        public async Task CreateAsync(CreateBrandDto dto)
        {
            await _uow.Brands.AddAsync(_mapper.Map<Brand>(dto));
            await _uow.SaveAsync();
        }

        public async Task UpdateAsync(int id, UpdateBrandDto dto)
        {
            var entity = await _uow.Brands.GetByIdAsync(id)
                ?? throw new Exception("Brand not found");

            _mapper.Map(dto, entity);
            _uow.Brands.Update(entity);
            await _uow.SaveAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var entity = await _uow.Brands.GetByIdAsync(id)
                ?? throw new Exception("Brand not found");

            _uow.Brands.Delete(entity);
            await _uow.SaveAsync();
        }
    }
}
