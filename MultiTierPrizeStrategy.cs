using LotteryGame.Models;
using LotteryGame.Repository;

namespace LotteryGame
{
	internal class MultiTierPrizeStrategy : IPrizeStrategy
	{
		public List<PrizeTier> GetPrizeTiers() => new()
		{
			new PrizeTier("Grand Prize", 1.0 / 0, 0.5),
			new PrizeTier("Second Tier", 0.10, 0.3), 
			new PrizeTier("Third Tier", 0.20, 0.1),
		};
	}
}
