using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Ticket_ManagementAPI.Dto;
using Ticket_ManagementAPI.IRepository;
using Ticket_ManagementAPI.Repository;

namespace Ticket_ManagementAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TicketController : ControllerBase
    {
        private readonly ITicket _ticketsRepository;

        public TicketController(ITicket ticketsRepository)
        {
            _ticketsRepository = ticketsRepository;
        }


        [HttpPost("RegisterTicket")]
        public async Task<IActionResult> RegisterTicket([FromBody] RegisterTicketDto registerTicketDto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var result = await _ticketsRepository.RegisterTicket(registerTicketDto);
            return Ok(result);
        }

   
        [HttpPut("UpdateTicket")]
        public async Task<IActionResult> UpdateTicket([FromBody] UpdateTicketDto updateTicketDto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var result = await _ticketsRepository.UpdateTicket(updateTicketDto);
            return Ok(result);
        }

      
        [HttpGet("GetAllTickets")]
        public async Task<IActionResult> GetAllTickets()
        {
            var result = await _ticketsRepository.GetAllTickets();
            return Ok(result);
        }


        [HttpGet("GetTicketsByStatusId")]
        public async Task<IActionResult> GetTicketsByStatusId(TicketsDto ticketsDto)
        {
            var result = await _ticketsRepository.GetTicketsByStatusId(ticketsDto.tic_StaId, ticketsDto.tic_ClientId);
            return Ok(result);

        }

        [HttpGet("GetTicketsByUniqueId")]
        public async Task<IActionResult> GetTicketsByUniqueId(TicketUniqueId ticketUniqueId)
        {
            var result = await _ticketsRepository.GetTicketsByUniqueId(ticketUniqueId.tic_UniqueNum, ticketUniqueId.tic_ClientId);
            return Ok(result);

        }



        [HttpGet("GetAllTicketStatusDD")]
        public async Task<IActionResult> GetAllTicketStatusDD()
        {
            var result = await _ticketsRepository.GetAllTicketStatusDD();
            return Ok(result);

        }



        [HttpGet("GetAllTicketsForClient")]
        public async Task<IActionResult> GetAllTicketsForClient(int tic_ClientId)
        {
            var result = await _ticketsRepository.GetAllTicketsForClient(tic_ClientId);
            return Ok(result);

        }


        


    }
}
