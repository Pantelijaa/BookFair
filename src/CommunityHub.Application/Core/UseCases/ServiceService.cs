using AutoMapper;
using CommunityHub.Application.API.Dtos;
using CommunityHub.Application.API.Public;
using CommunityHub.Application.Core.Domain;
using CommunityHub.Application.Core.Domain.RepositoryInterfaces;
using CommunityHub.Application.Infrastructure.Database.UnitOfWork;

namespace CommunityHub.Application.Core.UseCases
{
    public class ServiceService : IServiceService
    {
        private readonly IUnitOfWork _uow;
        private readonly IServiceRepository _serviceRepository;
        private readonly IUserRepository _userRepository;
        private readonly ICityRepository _cityRepository;
        private readonly IMapper _mapper;

        public ServiceService(
            IUnitOfWork uow,
            IServiceRepository serviceRepository,
            IUserRepository userRepository,
            ICityRepository cityRepository,
            IMapper mapper)
        {
            _uow = uow;
            _serviceRepository = serviceRepository;
            _userRepository = userRepository;
            _cityRepository = cityRepository;
            _mapper = mapper;
        }

        public void Register(RegisterServiceDto dto, long serviceProviderId)
        {
            _uow.BeginTransaction();
            try
            {
                Service service = CreateService(dto, serviceProviderId);
                _serviceRepository.Insert(service, serviceProviderId);
                _uow.Commit();
            }
            catch
            {
                _uow.Rollback();
                throw;
            }
        }

        public List<ServiceListItemDto> GetByProviderId(long serviceProviderId)
        {
            List<Service> services = _serviceRepository.GetByProviderId(serviceProviderId);
            return _mapper.Map<List<ServiceListItemDto>>(services);
        }

        private Service CreateService(RegisterServiceDto dto, long serviceProviderId)
        {
            ServiceProvider serviceProvider = GetServiceProvider(serviceProviderId);
            City city = _cityRepository.GetById(dto.CityId) ?? throw new InvalidOperationException("Grad nije pronađen.");
            PaymentType paymentType = ParsePaymentType(dto.PaymentType);
            List<Price> prices = _mapper.Map<List<Price>>(dto.Prices);
            List<ServiceImage> images = dto.ImagePaths.Select(path => new ServiceImage(path)).ToList();

            return new Service(serviceProvider, dto.Name.Trim(), dto.Description.Trim(), paymentType, city, prices, images);
        }

        private ServiceProvider GetServiceProvider(long serviceProviderId)
        {
            User user = _userRepository.GetById(serviceProviderId) ?? throw new InvalidOperationException("Serviser nije pronađen.");
            if (user.Role != Role.Servicer)
            {
                throw new InvalidOperationException("Prijavljeni korisnik nije serviser.");
            }

            return new ServiceProvider(user.Id, user.Username, user.Password, user.Name, user.Surname, user.BirthDay);
        }

        private PaymentType ParsePaymentType(string paymentType)
        {
            return paymentType switch
            {
                nameof(PaymentType.PerHour) => PaymentType.PerHour,
                nameof(PaymentType.PerService) => PaymentType.PerService,
                _ => throw new InvalidOperationException("Tip naplaćivanja nije ispravan.")
            };
        }
    }
}
