using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RecurmentPageWebAPI.Models;
using RecurmentPageWebAPI.DTOs;
using System.Linq;
using System.Threading.Tasks;

namespace RecurmentPageWebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ClientController : ControllerBase
    {
        private readonly AppDbContext _context;

        public ClientController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet("{nationalId}")]
        public async Task<ActionResult<ClientDto>> GetClientData(string nationalId)
        {
            var client = await _context.Clients
                .Where(c => c.NationalId == nationalId)
                .Select(c => new ClientDto
                {
                    ClientId = c.ClientId,
                    FullName = c.FullName,
                    NationalId = c.NationalId,
                    PhoneNumber = c.PhoneNumber,
                    Contracts = c.Contracts.Select(k => new ContractDto
                    {
                        ContractId = k.ContractId,
                        ContractDate = k.ContractDate,
                        RequestStatus = k.RequestStatus,
                        TotalAmount = k.TotalAmount,
                        PaidAmount = k.PaidAmount,
                        Worker = new WorkerDto
                        {
                            WorkerId = k.Worker.WorkerId,
                            FullName = k.Worker.FullName,
                            PassportNumber = k.Worker.PassportNumber,
                            JobTitle = k.Worker.Job.Title,
                            Nationality = k.Worker.Nationality.Name
                        },
                        Arrivals = k.Arrivals.Select(a => new ArrivalDto
                        {
                            ArrivalId = a.ArrivalId,
                            ArrivalDay = a.ArrivalDay,
                            ArrivalTime = a.ArrivalTime,
                            ArrivalStatus = a.ArrivalStatus
                        }).ToList()
                    }).ToList()
                })
                .SingleOrDefaultAsync();

            if (client == null) return NotFound();

            return client;
        }
    }
}
