using LOS.Models;

namespace LOS.Interfaces
{
    public interface ICibilService
    {
        CibilReport? GetCibilByCustomerId(int customerId);

        bool GenerateCibilReport(int customerId, string officerName, out string message);
    }
}