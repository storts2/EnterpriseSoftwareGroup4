using Group4API.Models;
using Group4API.Repositories;
using Microsoft.AspNetCore.Mvc;
// made by johny
namespace Group4API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PaymentController : ControllerBase
    {
        private readonly IPaymentRepository _paymentRepository;
        
        public PaymentController(IPaymentRepository paymentRepository)
        {
            _paymentRepository = paymentRepository;
        }

        [HttpGet]
        public ActionResult<IEnumerable<Payment>> GetPayments()
        {
            var payments = _paymentRepository.GetAllPayments();
            return Ok(payments);
        }

        [HttpGet("{id:int}")]
        public ActionResult<Payment> GetPaymentById(int id)
        {
            var payment = _paymentRepository.GetPaymentById(id);
            if (payment == null)
            {
                return NotFound();
            }
            return Ok(payment);
        }

        [HttpPost]
        public ActionResult<Payment> AddPayment(Payment payment)
        {
            var addedPayment = _paymentRepository.AddPayment(payment);
            return CreatedAtAction(nameof(GetPaymentById), new { id = addedPayment.PaymentID }, addedPayment);
        }

        [HttpPut("{id:int}")]
        public ActionResult<Payment> UpdatePayment(int id, Payment payment)
        {
            if (id != payment.PaymentID)
            {
                return NotFound();
            }
            _paymentRepository.UpdatePayment(payment);
            return Ok(payment);
        }

        [HttpDelete("{id:int}")]
        public ActionResult DeletePayment(int id)
        {
            var payment = _paymentRepository.GetPaymentById(id);
            if (payment == null)
            {
                return NotFound();
            }
            _paymentRepository.DeletePaymentById(id);
            return NoContent();
        }
    }
}
