using Group4API.Models;
using Group4MVC.Services;
using Microsoft.AspNetCore.Mvc;
// made by Johny
namespace Group4MVC.Controllers
{
    public class PaymentController : Controller
    {
        private readonly IApiService _apiService;

        public PaymentController(IApiService apiService)
        {
            _apiService = apiService;
        }

        public async Task<IActionResult> Index()
        {
            var payments = await _apiService.GetAllPaymentsAsync();
            return View(payments);
        }

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            return View();
        }

        [HttpGet]
        public async Task<IActionResult> Update(int id)
        {
            var payment = await _apiService.GetPaymentByIdAsync(id);
            return View(payment);
        }

        [HttpPost]
        public async Task<IActionResult> Create(Payment payment)
        {
            await _apiService.CreatePaymentAsync(payment);
            return RedirectToAction("Index");
        }

        [HttpPost]
        public async Task<IActionResult> Update(Payment payment)
        {
            await _apiService.UpdatePaymentAsync(payment);
            return RedirectToAction("Index");
        }

        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            await _apiService.DeletePaymentByIdAsync(id);
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Details(int id)
        {
            var payment = await _apiService.GetPaymentByIdAsync(id);
            return View(payment);
        }
    }
}
