using System;
using MetroTicketBookingProject.Model;

namespace MetroTicketBookingProject.BusinessLogic
{
    public interface ITicketRepository
    {
        //List<Ticket> GetTickets();
        //Ticket GetTicketById(int Id);
        void AddTicket(Ticket ticket);
        //void UpdateTicket(Ticket ticket);
        //void DeleteTicket(Ticket ticket);

    }
}
