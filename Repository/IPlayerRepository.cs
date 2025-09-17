using LotteryGame.Models;

namespace LotteryGame.Repository
{
	internal interface IPlayerRepository
	{
		List<Player> GetAllPlayers();
		void AddPlayer(Player player);
	}
}
