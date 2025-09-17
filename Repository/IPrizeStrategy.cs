using LotteryGame.Models;

namespace LotteryGame.Repository
{
	internal interface IPrizeStrategy
	{
		List<PrizeTier> GetPrizeTiers();
	}
}
