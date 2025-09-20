using System;
namespace MetroTicketBookingProject.Model
{
    public class Ticket
    {
        public int? Id { get; set; }
        public string PassengerName { get; set; }
        public string From { get; set; }
        public string To { get; set; }
        public DateTime TravelDate { get; set; }
        public decimal Fare { get; set; }

        }
    }

