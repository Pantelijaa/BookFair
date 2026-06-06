using AutoMapper;
using CommunityHub.Application.API.Dtos;
using CommunityHub.Application.API.Public;
using CommunityHub.Application.Core.Domain;
using CommunityHub.Application.Core.Domain.RepositoryInterfaces;

namespace CommunityHub.Application.Core.UseCases
{
    public class AssemblyService : IAssemblyService
    {
        private readonly IAssemblyRepository _assemblyRepository;
        private readonly IApartmentRepository _apartmentRepository;
        private readonly IMapper _mapper;

        public AssemblyService(IAssemblyRepository assemblyRepository, IApartmentRepository apartmentRepository, IMapper mapper)
        {
            _assemblyRepository = assemblyRepository;
            _apartmentRepository = apartmentRepository;
            _mapper = mapper;
        }

        public long Schedule(ScheduleAssemblyDto scheduleAssemblyDto)
        {
            Assembly assembly = _mapper.Map<Assembly>(scheduleAssemblyDto);
            long assemblyId = _assemblyRepository.Insert(assembly);

            List<Apartment> floors = _apartmentRepository.GetAllByBuildingId(scheduleAssemblyDto.BuildingId);
            List<ApartmentAssemblyResponse> apartmentAssemblyResponses = InitializeAllApartmentAssemblyResponse(floors, assemblyId);
            UpdateApartmentAssemblyResponses(assembly, apartmentAssemblyResponses);
            _assemblyRepository.Update(assembly);

            return assemblyId;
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
