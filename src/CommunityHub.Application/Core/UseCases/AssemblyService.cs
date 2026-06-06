using AutoMapper;
using CommunityHub.Application.API.Dtos;
using CommunityHub.Application.API.Public;
using CommunityHub.Application.Core.Attributes;
using CommunityHub.Application.Core.Domain;
using CommunityHub.Application.Core.Domain.RepositoryInterfaces;

namespace CommunityHub.Application.Core.UseCases
{
    public class AssemblyService : IAssemblyService
    {
        private readonly IAssemblyRepository _assemblyRepository;
        private readonly IApartmentRepository _apartmentRepository;
        private readonly IBuildingManagerRepository _buildingManagerRepository;
        private readonly IMapper _mapper;

        public AssemblyService(
            IAssemblyRepository assemblyRepository,
            IApartmentRepository apartmentRepository,
            IBuildingManagerRepository buildingManagerRepository,
            IMapper mapper)
        {
            _assemblyRepository = assemblyRepository;
            _apartmentRepository = apartmentRepository;
            _buildingManagerRepository = buildingManagerRepository;
            _mapper = mapper;
        }

        public List<AssemblyDto> GetAssembliesForManager(long managerId)
        {
            List<Assembly> assemblies = _assemblyRepository.GetAllByManagerId(managerId);
            List<AssemblyDto> assemblyDtos = _mapper.Map<List<AssemblyDto>>(assemblies);
            return assemblyDtos;
        }

        [Transactional]
        public long Schedule(ScheduleAssemblyDto scheduleAssemblyDto)
        {
            BuildingManager manager = _buildingManagerRepository.GetById(scheduleAssemblyDto.ManagerId)
                ?? throw new InvalidOperationException("Manager sa datim ID-em ne postoji.");

            if (manager.HasConflictingAssembly(scheduleAssemblyDto.ScheduledTime))
            {
                throw new InvalidOperationException("Nije moguće zakazati skupštinu: već postoji zakazana ili potvrđena skupština u isto vreme.");
            }

            Assembly assembly = _mapper.Map<Assembly>(scheduleAssemblyDto);
            assembly = _assemblyRepository.Insert(assembly);

            List<Apartment> apartments = _apartmentRepository.GetAllByBuildingId(scheduleAssemblyDto.BuildingId);
            List<ApartmentAssemblyResponse> apartmentAssemblyResponses = InitializeAllApartmentAssemblyResponse(apartments, assembly.Id);
            UpdateApartmentAssemblyResponses(assembly, apartmentAssemblyResponses);
            _assemblyRepository.Update(assembly);

            return assembly.Id;
        }

        private void UpdateApartmentAssemblyResponses(Assembly assembly, List<ApartmentAssemblyResponse> apartmentAssemblyResponses)
        {
            foreach (ApartmentAssemblyResponse apartmentAssemblyResponse in apartmentAssemblyResponses)
            {
                assembly.AddApartmentResponse(apartmentAssemblyResponse);
            }
        }

        private List<ApartmentAssemblyResponse> InitializeAllApartmentAssemblyResponse(List<Apartment> apartments, long assemblyId)
        {
            List<ApartmentAssemblyResponse> apartmentAssemblyResponses = new List<ApartmentAssemblyResponse>();
            foreach (Apartment apartment in apartments)
            {
                ApartmentAssemblyResponse apartmentAssemblyResponse = new ApartmentAssemblyResponse
                (
                    hasAccepted: false,
                    assemblyId: assemblyId,
                    apartment: apartment
                );
                apartmentAssemblyResponses.Add(apartmentAssemblyResponse);
            }
            return apartmentAssemblyResponses;
        }
    }
}
