using LotteryGame.Models;

namespace LotteryGame.Repository
{
	internal class TicketRepository : ITicketRepository
	{
		private readonly List<Ticket> tickets = new();

		public List<Ticket> GetAllTickets() => tickets;
		public void AddTicket(Ticket ticket) => tickets.Add(ticket);
	}
}
