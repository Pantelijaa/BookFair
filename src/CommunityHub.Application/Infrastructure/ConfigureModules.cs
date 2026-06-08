using CommunityHub.Application.API.Public;
using CommunityHub.Application.Core.Domain.RepositoryInterfaces;
using CommunityHub.Application.Core.Mappers;
using CommunityHub.Application.Core.UseCases;
using CommunityHub.Application.Infrastructure.Database.Repositories;
using CommunityHub.Application.Infrastructure.Interceptor;
using CommunityHub.Application.Infrastructure.Session;
using Microsoft.Extensions.DependencyInjection;
using Castle.DynamicProxy;

namespace CommunityHub.Application.Infrastructure
{
    public static class ConfigureModules
    {
        public static IServiceCollection ConfigureInfrastructure(this IServiceCollection services)
        {
            // DbSession
            services.AddScoped<IDbSession, PostgresSession>();

            // Repositories
            services.AddTransient<IUserRepository, UserDbRepository>();
            services.AddTransient<IBuildingManagerRepository, BuildingManagerDbRepository>();
            services.AddTransient<IAddressRepository, AddressDbRepository>();
            services.AddTransient<IFloorRepository, FloorDbRepository>();
            services.AddTransient<IApartmentRepository, ApartmentDbRepository>();
            services.AddTransient<IBuildingImageRepository, BuildingImageDbRepository>();
            services.AddTransient<INeighborhoodRepository, NeighborhoodDbRepository>();
            services.AddTransient<IBuildingRepository, BuildingDbRepository>();
            services.AddTransient<ICountryRepository, CountryDbRepository>();
            services.AddTransient<ICityRepository, CityDbRepository>();
            services.AddTransient<IBuildingAccessRequestRepository, BuildingAccessRequestDbRepository>();
            services.AddTransient<IBuildingMembershipRepository, BuildingMembershipDbRepository>();
            services.AddTransient<IDistrictRepository, DistrictDbRepository>();
            services.AddTransient<IDistrictImageRepository, DistrictImageDbRepository>();
            services.AddTransient<IStreetRepository, StreetDbRepository>();
            services.AddTransient<ICitizenRepository, CitizenDbRepository>();
            services.AddTransient<IDistrictAccessRequestRepository, DistrictAccessRequestDbRepository>();
            services.AddTransient<IDistrictMembershipRepository, DistrictMembershipDbRepository>();
            services.AddTransient<IDistrictStatisticsRepository, DistrictStatisticsDbRepository>();
            services.AddTransient<IServiceRepository, ServiceDbRepository>();
            services.AddTransient<IPriceRepository, PriceDbRepository>();
            services.AddTransient<IServiceImageRepository, ServiceImageDbRepository>();
            services.AddTransient<IForumRepository, ForumDbRepository>();
            services.AddTransient<IForumCommentRepository, ForumCommentDbRepository>();
            services.AddTransient<ICommentReactionRepository, CommentReactionDbRepository>();
            services.AddTransient<ISharedRoomRepository, SharedRoomDbRepository>();
            services.AddTransient<IAdvertisementRepository, AdvertisementDbRepository>();
            services.AddTransient<ITimeSlotRepository, TimeSlotDbRepository>();
            services.AddTransient<ISharedRoomBookingRequestRepository, SharedRoomBookingRequestDbRepository>();
            services.AddTransient<ISharedRoomBookingRepository, SharedRoomBookingDbRepository>();
            services.AddTransient<IEventRepository, EventDbRepository>();
            services.AddTransient<IEventApplicationRepository, EventApplicationDbRepository>();
            services.AddTransient<IEventItemRepository, EventItemDbRepository>();
            services.AddTransient<ITrustRecordRepository, TrustRecordDbRepository>();
            services.AddTransient<IDistrictMeetingRepository, DistrictMeetingDbRepository>();
            services.AddTransient<IDistrictMeetingVoteRepository, DistrictMeetingVoteDbRepository>();
            services.AddTransient<IMeetingVotingResultRepository, MeetingVotingResultDbRepository>();
            services.AddTransient<IServiceAppointmentRepository, ServiceAppointmentDbRepository>();
            services.AddTransient<IProblemRepository, ProblemDbRepository>();
            services.AddTransient<ICityObjectRepository, CityObjectDbRepository>();
            services.AddTransient<ICityObjectVoteRepository, CityObjectVoteDbRepository>();
            services.AddTransient<ICityObjectReservationRepository, CityObjectReservationDbRepository>();
            services.AddTransient<ICoordinatorReviewRepository, CoordinatorReviewDbRepository>();
            services.AddTransient<IDonationRepository, DonationDbRepository>();
            services.AddTransient<IDistrictExpenseRepository, DistrictExpenseDbRepository>();
            services.AddTransient<IBudgetCategoryRepository, BudgetCategoryDbRepository>();
            services.AddTransient<IAssemblyRepository, AssemblyDbRepository>();
            services.AddTransient<IAdvertisementNotificationRepository, AdvertisementNotificationDbRepository>();
            services.AddTransient<IAssemblyRepository, AssemblyDbRepository>();
            services.AddTransient<IServicerReviewRepository, ServicerReviewDbRepository>();

            return services;
        }

        public static IServiceCollection ConfigureCore(this IServiceCollection services)
        {
            // AutoMapper
            services.AddAutoMapper(cfg => cfg.AddMaps(typeof(BuildingProfile).Assembly));
            services.AddAutoMapper(cfg => cfg.AddMaps(typeof(AdvertisementProfile).Assembly));

            // Interceptors
            services.AddSingleton<ProxyGenerator>();
            services.AddTransient<TransactionInterceptor>();

            // Services
            services.AddProxiedTransient<IUserService, UserService>();
            services.AddProxiedTransient<IServiceService, ServiceService>();
            services.AddProxiedTransient<IForumService, ForumService>();
            services.AddProxiedTransient<IBuildingService, BuildingService>();
            services.AddProxiedTransient<IBuildingAccessRequestService, BuildingAccessRequestService>();
            services.AddProxiedTransient<IBuildingMembershipService, BuildingMembershipService>();
            services.AddProxiedTransient<ICountryService, CountryService>();
            services.AddProxiedTransient<INeighborhoodService, NeighborhoodService>();
            services.AddProxiedTransient<IDistrictService, DistrictService>();
            services.AddProxiedTransient<IDistrictMembershipService, DistrictMembershipService>();
            services.AddProxiedTransient<ICitizenService, CitizenService>();
            services.AddProxiedTransient<IDistrictAccessRequestService, DistrictAccessRequestService>();
            services.AddProxiedTransient<IDistrictStatisticsService, DistrictStatisticsService>();
            services.AddProxiedTransient<ISharedRoomService, SharedRoomService>();
            services.AddProxiedTransient<IEventService, EventService>();
            services.AddProxiedTransient<ITrustRecordService, TrustRecordService>();
            services.AddProxiedTransient<IDistrictMeetingService, DistrictMeetingService>();
            services.AddProxiedTransient<IVotingService, VotingService>();
            services.AddProxiedTransient<IAdvertisementService, AdvertisementService>();
            services.AddProxiedTransient<IAdvertisementStatisticsService, AdvertisementStatisticsService>();
            services.AddProxiedTransient<ISharedRoomBookingRequestService, SharedRoomBookingRequestService>();
            services.AddProxiedTransient<IServiceAppointmentService, ServiceAppointmentService>();
            services.AddProxiedTransient<IProblemService, ProblemService>();
            services.AddProxiedTransient<ICityObjectService, CityObjectService>();
            services.AddProxiedTransient<ICityObjectReservationService, CityObjectReservationService>();
            services.AddProxiedTransient<ICoordinatorReviewService, CoordinatorReviewService>();
            services.AddProxiedTransient<IDonationService, DonationService>();
            services.AddProxiedTransient<IBudgetCategoryService, BudgetCategoryService>();
            services.AddProxiedTransient<IAssemblyService, AssemblyService>();

            services.AddProxiedTransient<IAdvertisementNotificationService, AdvertisementNotificationService>();
            services.AddProxiedTransient<IAssemblyService, AssemblyService>();
            services.AddProxiedTransient<IServiceReviewService, ServiceReviewService>();

            return services;
        }
    }
}