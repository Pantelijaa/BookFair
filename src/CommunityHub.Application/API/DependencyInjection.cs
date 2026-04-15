using Microsoft.Extensions.DependencyInjection;
using CommunityHub.Application.Core.UseCases;
using CommunityHub.Application.Infrastructure.Database.Repositories;
using CommunityHub.Application.Core.Domain.RepositoryInterfaces;
using CommunityHub.Application.Infrastructure.Database.UnitOfWork;
using CommunityHub.Application.API.Public;
using CommunityHub.Application.Core.Mappers;


namespace CommunityHub.Application.API
{
    public static class DependencyInjection
    {
        public static IServiceCollection ConfigureApplicationModule(this IServiceCollection services)
        {
            services.AddAutoMapper(cfg => cfg.AddMaps(typeof(RegisterBuildingProfile).Assembly));
            services.AddAutoMapper(cfg => cfg.AddMaps(typeof(RegisterDistrictProfile).Assembly));
            services.AddAutoMapper(cfg => cfg.AddMaps(typeof(CitizenProfile).Assembly));
            services.AddAutoMapper(cfg => cfg.AddMaps(typeof(DistrictAccessRequestProfile).Assembly));
            services.AddAutoMapper(cfg => cfg.AddMaps(typeof(ServiceProfile).Assembly));
            services.AddAutoMapper(cfg => cfg.AddMaps(typeof(ForumProfile).Assembly));
            services.AddAutoMapper(cfg => cfg.AddMaps(typeof(DistrictMembershipProfile).Assembly));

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

            services.AddScoped<IUnitOfWork, BaseUnitOfWork>();
           

            return services;
        }
    }
}
