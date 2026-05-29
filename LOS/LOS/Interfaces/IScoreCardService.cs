using LOS.Models;

namespace LOS.Interfaces
{
    public interface IScoreCardService
    {
        ScoreCard? GetScoreCardByCustomerId(int customerId);

        bool GenerateScoreCard(int customerId, string officerName, out string message);
    }
}