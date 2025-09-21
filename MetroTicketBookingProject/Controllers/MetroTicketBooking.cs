using MetroTicketBookingProject.BusinessLogic;
using MetroTicketBookingProject.Model;
using Microsoft.AspNetCore.Mvc;

namespace MetroTicketBookingProject.Controllers
{
    public class MetroTicketBooking : ControllerBase
    {
        //  private readonly ITicketRepository _ticketRepository;
        private readonly TicketRepository _ticketRepository;
        public MetroTicketBooking()
        {
            // _ticketRepository = ticketRepository;
            string connectionString = @"Data Source=(localdb)//MSSQLLocalDB;Initial Catalog=MetroTicketBooking;Integrated Security=True;";
            _ticketRepository = new TicketRepository(connectionString);
        }
        [HttpPost("CreateTicket")]
        public IActionResult CreateTicket([FromBody] Ticket ticket)
        {

            if (ticket == null)
                return BadRequest("Ticket cannot be null");

            try
            {
                _ticketRepository.AddTicket(ticket);
                return Ok("Ticket created successfully");
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }
            
    }
}
