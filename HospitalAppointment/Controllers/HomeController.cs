using HospitalAppointment.DataAccess;
using HospitalAppointment.Models;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace HospitalAppointment.Controllers
{
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _context;

        public HomeController()
        {
            _context = new ApplicationDbContext();
        }

        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Doctors(string DoctorName, int page = 1)
        {
            var doctors = _context.Doctors.AsQueryable();
            if (DoctorName!=null)
            {
                doctors = doctors.Where(d => d.Name.Contains(DoctorName));
                ViewBag.DoctorName = DoctorName;
            }
            var Totalpages = (int)Math.Ceiling(doctors.Count() / 4.0);
            doctors = doctors.Skip((page - 1) * 4).Take(4);
            ViewBag.TotalPages = Totalpages;
            ViewBag.CurrentPage = page;
            return View(doctors.AsEnumerable());
        }

        public IActionResult Appoint()
        {
            var appoints =_context.Appointments.AsQueryable();
            return View(appoints.AsEnumerable());
        }

        public IActionResult Appointments()
        {
            var appoints = _context.Appointments.Include(a => a.Doctors).AsQueryable();
            return View(appoints.AsEnumerable());
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(Appointment appointment)
        {
          
            _context.Appointments.Add(appointment);
            _context.SaveChanges();
            return RedirectToAction(nameof(Appointments));
        }



        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
