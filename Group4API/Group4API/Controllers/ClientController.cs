using Group4API.Models;
using Group4API.Repositories;
using Microsoft.AspNetCore.Mvc;
// made by johny
namespace Group4API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ClientController : ControllerBase
    {
        private readonly IClientRepository _clientRepository;

        public ClientController(IClientRepository clientRepository)
        {
            _clientRepository = clientRepository;
        }

        [HttpGet]
        public ActionResult<IEnumerable<Client>> GetClients()
        {
            var clients = _clientRepository.GetAllClients();
            return Ok(clients);
        }

        [HttpGet("{id:int}")]
        public ActionResult<Client> GetClientById(int id)
        {
            var client = _clientRepository.GetClientById(id);
            if (client == null)
            {
                return NotFound();
            }
            return Ok(client);
        }

        [HttpPost]
        public ActionResult<Client> AddClient(Client client)
        {
            var addedClient = _clientRepository.AddClient(client);
            return CreatedAtAction(nameof(GetClientById), new { id = addedClient.ClientId }, addedClient);
        }

        [HttpPut("{id:int}")]
        public ActionResult<Client> UpdateClient(int id, Client client)
        {
            if (id != client.ClientId)
            {
                return NotFound();
            }
            _clientRepository.UpdateClient(client);
            return Ok(client);
        }

        [HttpDelete("{id:int}")]
        public ActionResult DeleteClient(int id)
        {
            var client = _clientRepository.GetClientById(id);
            if (client == null)
            {
                return NotFound();
            }
            _clientRepository.DeleteClientById(id);
            return NoContent();
        }
    }
}
