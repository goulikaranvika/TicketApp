using Microsoft.AspNetCore.Mvc;
using TicketsAPI.Models;

namespace TicketsAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TicketsController : ControllerBase
    {
        [HttpGet]
        public ActionResult<IEnumerable<Ticket>> GetTickets()
        {
            var tickets = new List<Ticket>
            {
                new Ticket
                {
                    Id = 1,
                    ShortDescription = "Login issue",
                    Description = "User unable to login with valid credentials",
                    CreatedDate = new DateTime(2025, 6, 1),
                    Severity = "High",
                    TargetDate = new DateTime(2025, 6, 5),
                    Status = "Open"
                },
                new Ticket
                {
                    Id = 2,
                    ShortDescription = "Page not loading",
                    Description = "Dashboard page is very slow to load",
                    CreatedDate = new DateTime(2025, 6, 2),
                    Severity = "Medium",
                    TargetDate = new DateTime(2025, 6, 10),
                    Status = "In Progress"
                },
                new Ticket
                {
                    Id = 3,
                    ShortDescription = "Typo in UI",
                    Description = "Spelling mistake in settings page",
                    CreatedDate = new DateTime(2025, 6, 3),
                    Severity = "Low",
                    TargetDate = new DateTime(2025, 6, 20),
                    Status = "Closed"
                }
            };

            return Ok(tickets);
        }
    }
}
