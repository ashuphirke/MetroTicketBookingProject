using MetroTicketBookingProject.Model;
using Microsoft.Data.SqlClient;
using System;
namespace MetroTicketBookingProject.BusinessLogic
{
    public class TicketRepository
    {
        private readonly string _connectionString;// =
           // "Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=MetroTicketBooking;Integrated Security=True;";
        public TicketRepository(string connectionString)
        {
            _connectionString = connectionString ?? throw new ArgumentNullException(nameof(connectionString));
        }

        //public TicketRepository(IConfiguration configuration)
        //{
        //    var config = new ConfigurationBuilder()
        //  .SetBasePath(Directory.GetCurrentDirectory())
        //  .AddJsonFile("appsettings.json")
        //  .Build();

        //    _connectionString = config.GetConnectionString("DefaultConnection");
        //    //_connectionString = configuration.GetConnectionString("DefaultConnection")
        //    //                   ?? throw new Exception("Connection string is NULL! Check appsettings.json");
        //}
        //public void AddTicket(Ticket ticket) 
        //{ 
        //    using (SqlConnection conn = new SqlConnection(_connectionString))
        //    {
        //        string query = "INSERT INTO Tickets(passengerName,[From],[To],TravelDate,Fare)" + "values (@PassengerName, @From, @To, @TravelDate, @Fare)";
        //        SqlCommand cmd = new SqlCommand (query, conn);
        //        cmd.Parameters.AddWithValue("@PassengerName", ticket.PassengerName);
        //        cmd.Parameters.AddWithValue("@From", ticket.From);
        //        cmd.Parameters.AddWithValue("@To", ticket.To);
        //        cmd.Parameters.AddWithValue("@TravelDate", ticket.TravelDate);
        //        cmd.Parameters.AddWithValue("@Fare", ticket.Fare);

        //        conn.Open ();
        //        cmd.ExecuteNonQuery ();
        //    }
        //}



        public void AddTicket(Ticket ticket)
        {
            if (ticket == null)
                throw new ArgumentNullException(nameof(ticket));

            if (string.IsNullOrEmpty(_connectionString))
                throw new InvalidOperationException("Connection string is null or empty!");

            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                string query = @"INSERT INTO Tickets (PassengerName, FromStation, ToStation, TravelDate, Fare) VALUES (@PassengerName, @FromStation, @ToStation, @TravelDate, @Fare)";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    // Add parameters safely
                    cmd.Parameters.AddWithValue("@PassengerName", ticket.PassengerName ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@FromStation", ticket.From ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@ToStation", ticket.To ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@TravelDate", ticket.TravelDate);
                    cmd.Parameters.AddWithValue("@Fare", ticket.Fare);

                    conn.Open();
                    cmd.ExecuteNonQuery();
                }
                    
                
            }
        }
    }
}

