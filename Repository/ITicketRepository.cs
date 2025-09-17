using LotteryGame.Models;

namespace LotteryGame.Repository
{
	internal interface ITicketRepository
	{
		List<Ticket> GetAllTickets();
		void AddTicket(Ticket ticket);
	}
}
