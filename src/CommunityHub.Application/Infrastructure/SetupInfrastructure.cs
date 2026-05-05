using Microsoft.Extensions.DependencyInjection;
using CommunityHub.Application.Core.Domain.RepositoryInterfaces;
using CommunityHub.Application.Infrastructure.Database.Repositories;
using CommunityHub.Application.Infrastructure.Database.UnitOfWork;

namespace CommunityHub.Application.Infrastructure
{
    public static class SetupInfrastructure
    {
        public static IServiceCollection ConfigureInfrastructure(this IServiceCollection services)
        {
            // Unit of Work
            services.AddTransient<IUnitOfWork, BaseUnitOfWork>();

            // Repositories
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

            return services;
        }
    }
}
