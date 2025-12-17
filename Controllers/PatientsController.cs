using MicrocareMVC.Data;
using MicrocareMVC.Models;
using MicrocareMVC.Models.Patients;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace MicrocareMVC.Controllers
{
    public class PatientsController : Controller
    {
        private readonly MvcDbContext dbContext;

        public PatientsController(MvcDbContext dbContext)
        {
            this.dbContext = dbContext;
        }
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var pts = await dbContext.Patients.ToListAsync();
            return View(pts);
        }

        [HttpGet]
        public IActionResult Add()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Add(Addpatient addpatientview)
        {
            var patient = new Patient()
            {
                Id = addpatientview.Id,
                Payer = addpatientview.Payer,
                IdentifierType = addpatientview.IdentifierType,
                DocumentId = addpatientview.DocumentId,
                PatientName = addpatientview.PatientName,
                Gender = addpatientview.Gender,
                PolicyHolderName = addpatientview.PolicyHolderName,
                PolicyNo = addpatientview.PolicyNo,
                MaritalStatus = addpatientview.MaritalStatus,
                BirthDate = addpatientview.BirthDate,
                Occupation = addpatientview.Occupation,
                ClassName = addpatientview.ClassName,
                MobileNo = addpatientview.MobileNo,
                Deductibles = addpatientview.Deductibles,
                Status = addpatientview.Status,
                NewBorn = addpatientview.NewBorn,
                Referral = addpatientview.Referral,
                IsTransfer = addpatientview.IsTransfer,
                Date = addpatientview.Date


            };
            await dbContext.Patients.AddAsync(patient);
            await dbContext.SaveChangesAsync();
            return RedirectToAction("Index");
        }
        [HttpGet]
        //public async Task<IActionResult> View(int id)
        //{
        //   var patient =  dbContext.Patients.FirstOrDefaultAsync(x => x.Id == id);
        //    return View();


        //}
        [HttpGet]
        public async Task<IActionResult> View(int id)
        {
            var patient = await dbContext.Patients.FirstOrDefaultAsync(x => x.Id == id);

            if (patient != null)
            {

                var model = new Patient
                {
                    Id = patient.Id,
                    Payer = patient.Payer,
                    IdentifierType = patient.IdentifierType,
                    DocumentId = patient.DocumentId,
                    PatientName = patient.PatientName,
                    Gender = patient.Gender,
                    PolicyHolderName = patient.PolicyHolderName,
                    PolicyNo = patient.PolicyNo,
                    MaritalStatus = patient.MaritalStatus,
                    BirthDate = patient.BirthDate,
                    Occupation = patient.Occupation,
                    ClassName = patient.ClassName,
                    MobileNo = patient.MobileNo,
                    Deductibles = patient.Deductibles,
                    Status = patient.Status,
                    NewBorn = patient.NewBorn,
                    Referral = patient.Referral,
                    IsTransfer = patient.IsTransfer,
                    Date = patient.Date
                };

                return View(model);
            }
            return RedirectToAction("Index");

        }
    }
}
