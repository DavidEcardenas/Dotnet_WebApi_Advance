using AutoMapper;
using Microsoft.EntityFrameworkCore;
using MyVaccine.WebApi.Dtos.FamilyGroup;
using MyVaccine.WebApi.Models;
using MyVaccine.WebApi.Repositories.Contracts;
using MyVaccine.WebApi.Services.Contracts;

namespace MyVaccine.WebApi.Services.Implementations
{
    public class FamilyGroupService : IFamilyGroupService
    {
        private readonly IBaseRepository<FamilyGroup> _familyGroupRepository;
        private readonly IBaseRepository<User> _userRepository;
        private readonly IMapper _mapper;

        public FamilyGroupService(
            IBaseRepository<FamilyGroup> familyGroupRepository,
            IBaseRepository<User> userRepository,
            IMapper mapper)
        {
            _familyGroupRepository = familyGroupRepository;
            _userRepository = userRepository;
            _mapper = mapper;
        }

        public async Task<IEnumerable<FamilyGroupResponseDto>> GetAll()
        {
            var familyGroups = await _familyGroupRepository
                .GetAll()
                .Include(fg => fg.Users)
                .AsNoTracking()
                .ToListAsync();

            return _mapper.Map<IEnumerable<FamilyGroupResponseDto>>(familyGroups);
        }

        public async Task<FamilyGroupResponseDto> GetById(int id)
        {
            var familyGroup = await _familyGroupRepository
                .FindByAsNoTracking(fg => fg.FamilyGroupId == id)
                .Include(fg => fg.Users)
                .FirstOrDefaultAsync();

            if (familyGroup == null) return null;

            return _mapper.Map<FamilyGroupResponseDto>(familyGroup);
        }

        public async Task<FamilyGroupResponseDto> Add(FamilyGroupRequestDto request)
        {
            var familyGroup = _mapper.Map<FamilyGroup>(request);
            familyGroup.Users = new List<User>();

            if (request.UserIds != null && request.UserIds.Any())
            {
                var users = await _userRepository
                    .FindBy(u => request.UserIds.Contains(u.UserId))
                    .ToListAsync();

                familyGroup.Users.AddRange(users);
            }

            await _familyGroupRepository.Add(familyGroup);

            // Recargar con los usuarios incluidos
            var createdGroup = await _familyGroupRepository
                .FindBy(fg => fg.FamilyGroupId == familyGroup.FamilyGroupId)
                .Include(fg => fg.Users)
                .FirstOrDefaultAsync();

            return _mapper.Map<FamilyGroupResponseDto>(createdGroup);
        }

        public async Task<FamilyGroupResponseDto> Update(FamilyGroupRequestDto request, int id)
        {
            var familyGroup = await _familyGroupRepository
                .FindBy(fg => fg.FamilyGroupId == id)
                .Include(fg => fg.Users)
                .FirstOrDefaultAsync();

            if (familyGroup == null) return null;

            // Actualizar propiedades básicas
            familyGroup.Name = request.Name;

            // Actualizar usuarios
            if (request.UserIds != null)
            {
                var users = await _userRepository
                    .FindBy(u => request.UserIds.Contains(u.UserId))
                    .ToListAsync();

                familyGroup.Users.Clear();
                familyGroup.Users.AddRange(users);
            }

            await _familyGroupRepository.Update(familyGroup);

            return _mapper.Map<FamilyGroupResponseDto>(familyGroup);
        }

        public async Task<FamilyGroupResponseDto> Delete(int id)
        {
            var familyGroup = await _familyGroupRepository
                .FindBy(fg => fg.FamilyGroupId == id)
                .Include(fg => fg.Users)
                .FirstOrDefaultAsync();

            if (familyGroup == null) return null;

            await _familyGroupRepository.Delete(familyGroup);

            return _mapper.Map<FamilyGroupResponseDto>(familyGroup);
        }
    }
}