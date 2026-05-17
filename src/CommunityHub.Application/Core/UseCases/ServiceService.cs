using AutoMapper;
using CommunityHub.Application.API.Dtos;
using CommunityHub.Application.API.Public;
using CommunityHub.Application.Core.Domain;
using CommunityHub.Application.Core.Domain.RepositoryInterfaces;
using CommunityHub.Application.Core.Attributes;

namespace CommunityHub.Application.Core.UseCases
{
    public class ServiceService : IServiceService
    {
        private readonly IServiceRepository _serviceRepository;
        private readonly IUserRepository _userRepository;
        private readonly ICityRepository _cityRepository;
        private readonly IPriceRepository _priceRepository;
        private readonly IMapper _mapper;

        public ServiceService(
            IServiceRepository serviceRepository,
            IUserRepository userRepository,
            ICityRepository cityRepository,
            IPriceRepository priceRepository,
            IMapper mapper)
        {
            _serviceRepository = serviceRepository;
            _userRepository = userRepository;
            _cityRepository = cityRepository;
            _priceRepository = priceRepository;
            _mapper = mapper;
        }

        [Transactional]
        public void Register(RegisterServiceDto dto, long serviceProviderId)
        {/*
            Service service = CreateService(dto, serviceProviderId);
            _serviceRepository.Insert(service, serviceProviderId);*/
        }
        public List<ServiceDto> GetServicesByCoordinatorId(long coordinatorId)
        {
            var services = _serviceRepository.GetServicesByCoordinatorId(coordinatorId);
            
            services.ForEach(s => s.UpdatePrices(_priceRepository.GetByServiceId(s.Id)));
            
            return _mapper.Map<List<ServiceDto>>(services);
        }
        public List<ServiceListItemDto> GetByProviderId(long serviceProviderId)
        {
            List<Service> services = _serviceRepository.GetByProviderId(serviceProviderId);
            return _mapper.Map<List<ServiceListItemDto>>(services);
        }
        /*
        private Service CreateService(RegisterServiceDto dto, long serviceProviderId)
        {
            ServiceProvider serviceProvider = GetServiceProvider(serviceProviderId);
            City city = _cityRepository.GetById(dto.CityId) ?? throw new InvalidOperationException("Grad nije pronađen.");
            PaymentType paymentType = ParsePaymentType(dto.PaymentType);
            List<Price> prices = _mapper.Map<List<Price>>(dto.Prices);
            List<ServiceImage> images = dto.ImagePaths.Select(path => new ServiceImage(path)).ToList();

            return new Service(serviceProvider, dto.Name.Trim(), dto.Description.Trim(), paymentType, city, prices, images);
        }
        */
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
