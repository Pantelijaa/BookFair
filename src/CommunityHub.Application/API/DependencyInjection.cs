using Microsoft.Extensions.DependencyInjection;
using CommunityHub.Application.Core.UseCases;
using CommunityHub.Application.Infrastructure.Database.Repositories;
using CommunityHub.Application.Core.Domain.RepositoryInterfaces;
using CommunityHub.Application.Infrastructure.Database.UnitOfWork;
using CommunityHub.Application.API.Public;
using CommunityHub.Application.Core.Mappers;
using CommunityHub.Application.Core.Domain;


namespace CommunityHub.Application.API
{
    public static class DependencyInjection
    {
        public static IServiceCollection ConfigureApplicationModule(this IServiceCollection services)
        {
            services.AddAutoMapper(cfg => cfg.AddMaps(typeof(BuildingProfile).Assembly));
            services.AddScoped<IUnitOfWork, BaseUnitOfWork>();
            RegisterServices(services);
            RegisterRepositories(services);

            return services;
        }
        private static void RegisterMappers(IServiceCollection services)
        {
            services.AddAutoMapper(cfg =>
            {
                cfg.AddMaps(typeof(RegisterBuildingProfile).Assembly);
                cfg.AddMaps(typeof(DistrictAccessRequestProfile).Assembly);
                cfg.AddMaps(typeof(ForumProfile).Assembly);
                cfg.AddMaps(typeof(RegisterDistrictProfile).Assembly);
            });
        }
        private static void RegisterServices(IServiceCollection services)
        {
            services.AddTransient<IUserService, UserService>();
            services.AddTransient<IServiceService, ServiceService>();
            services.AddTransient<IForumService, ForumService>();
            services.AddTransient<IBuildingService, BuildingService>();
            services.AddTransient<IBuildingAccessRequestService, BuildingAccessRequestService>();
            services.AddTransient<IBuildingMembershipService, BuildingMembershipService>();
            services.AddTransient<ICountryService, CountryService>();
            services.AddTransient<INeighborhoodService, NeighborhoodService>();
            services.AddTransient<IDistrictService, DistrictService>();
            services.AddTransient<IDistrictMembershipService, DistrictMembershipService>();
            services.AddTransient<ICitizenService, CitizenService>();
            services.AddTransient<IDistrictAccessRequestService, DistrictAccessRequestService>();
        }

        private static void RegisterRepositories(IServiceCollection services)
        {
            services.AddTransient<IUserRepository, UserDbRepository>();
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
            services.AddTransient<IServiceRepository, ServiceDbRepository>();
            services.AddTransient<IPriceRepository, PriceDbRepository>();
            services.AddTransient<IServiceImageRepository, ServiceImageDbRepository>();
            services.AddTransient<IForumRepository, ForumDbRepository>();
            services.AddTransient<IForumCommentRepository, ForumCommentDbRepository>();
            services.AddTransient<ICommentReactionRepository, CommentReactionDbRepository>();
        }
    }
}
