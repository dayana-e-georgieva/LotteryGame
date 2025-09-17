using LotteryGame;
using LotteryGame.Repository;
using LotteryGame.Service;
using Microsoft.Extensions.DependencyInjection;

var serviceProvider = new ServiceCollection()
	.AddSingleton<IPlayerRepository, PlayerRepository>()
	.AddSingleton<ITicketRepository, TicketRepository>()
	.AddSingleton<IPrizeStrategy, MultiTierPrizeStrategy>()
	.AddSingleton<ILotteryService, LotteryService>()
	.BuildServiceProvider();

try
{
	var lotteryService = serviceProvider.GetRequiredService<ILotteryService>();
	lotteryService.RunLotteryGame();
}
catch (Exception ex)
{
	Console.WriteLine($"Error starting lottery: {ex.Message}");
}