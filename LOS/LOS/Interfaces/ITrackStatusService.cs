using LOS.ViewModels;

namespace LOS.Interfaces
{
    public interface ITrackStatusService
    {
        List<TrackStatusViewModel> GetCustomerTrackStatus(int customerId);
    }
}