using AutoMapper;
using Microsoft.EntityFrameworkCore;
using MyVaccine.WebApi.Dtos.Vaccine;
using MyVaccine.WebApi.Models;
using MyVaccine.WebApi.Repositories.Contracts;
using MyVaccine.WebApi.Services.Contracts;

namespace MyVaccine.WebApi.Services.Implementations
{
    public class VaccineService : IVaccineService
    {
        private readonly IBaseRepository<Vaccine> _vaccineRepository;
        private readonly IBaseRepository<VaccineCategory> _categoryRepository;
        private readonly IMapper _mapper;

        public VaccineService(
            IBaseRepository<Vaccine> vaccineRepository,
            IBaseRepository<VaccineCategory> categoryRepository,
            IMapper mapper)
        {
            _vaccineRepository = vaccineRepository;
            _categoryRepository = categoryRepository;
            _mapper = mapper;
        }

        public async Task<IEnumerable<VaccineResponseDto>> GetAll()
        {
            var vaccines = await _vaccineRepository
                .GetAll()
                .Include(v => v.Categories)
                .AsNoTracking()
                .ToListAsync();

            return _mapper.Map<IEnumerable<VaccineResponseDto>>(vaccines);
        }

        public async Task<VaccineResponseDto> GetById(int id)
        {
            var vaccine = await _vaccineRepository
                .FindByAsNoTracking(v => v.VaccineId == id)
                .Include(v => v.Categories)
                .FirstOrDefaultAsync();

            if (vaccine == null) return null;

            return _mapper.Map<VaccineResponseDto>(vaccine);
        }

        public async Task<VaccineResponseDto> Add(VaccineRequestDto request)
        {
            var vaccine = new Vaccine
            {
                Name = request.Name,
                RequiresBooster = request.RequiresBooster,
                Categories = new List<VaccineCategory>()
            };

            if (request.CategoryIds != null && request.CategoryIds.Any())
            {
                var categories = await _categoryRepository
                    .FindBy(c => request.CategoryIds.Contains(c.VaccineCategoryId))
                    .ToListAsync();

                vaccine.Categories.AddRange(categories);
            }

            await _vaccineRepository.Add(vaccine);

            // Recargar para incluir las categorías
            var createdVaccine = await _vaccineRepository
                .FindBy(v => v.VaccineId == vaccine.VaccineId)
                .Include(v => v.Categories)
                .FirstOrDefaultAsync();

            return _mapper.Map<VaccineResponseDto>(createdVaccine);
        }

        public async Task<VaccineResponseDto> Update(VaccineRequestDto request, int id)
        {
            var vaccine = await _vaccineRepository
                .FindBy(v => v.VaccineId == id)
                .Include(v => v.Categories)
                .FirstOrDefaultAsync();

            if (vaccine == null) return null;

            vaccine.Name = request.Name;
            vaccine.RequiresBooster = request.RequiresBooster;

            if (request.CategoryIds != null)
            {
                var categories = await _categoryRepository
                    .FindBy(c => request.CategoryIds.Contains(c.VaccineCategoryId))
                    .ToListAsync();

                vaccine.Categories.Clear();
                vaccine.Categories.AddRange(categories);
            }

            await _vaccineRepository.Update(vaccine);

            return _mapper.Map<VaccineResponseDto>(vaccine);
        }

        public async Task<VaccineResponseDto> Delete(int id)
        {
            var vaccine = await _vaccineRepository
                .FindBy(v => v.VaccineId == id)
                .Include(v => v.Categories)
                .FirstOrDefaultAsync();

            if (vaccine == null) return null;

            await _vaccineRepository.Delete(vaccine);

            return _mapper.Map<VaccineResponseDto>(vaccine);
        }
    }
}