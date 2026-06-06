namespace CommunityHub.Application.Core.Domain.RepositoryInterfaces
{
    public interface IServiceAppointmentRepository
    {
        long Insert(ServiceAppointment appointment);
        List<ServiceAppointment> GetAllForCoordinator(long coordinatorId);
        List<ServiceAppointment> GetByProviderAndDate(long providerId, DateOnly date);
        List<ServiceAppointment> GetByProviderId(long providerId);
        ServiceAppointment? GetById(long id);
    }
}
