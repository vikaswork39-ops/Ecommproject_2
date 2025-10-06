using Ecommproject_2.DataAccess.Repository;
using Ecommproject_2.DataAccess.Repository.IRepository;
using Ecommproject_2.Models;
using Microsoft.AspNetCore.Mvc;

namespace Ecommproject_2.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class CoverTypeController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;
        public CoverTypeController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }
        public IActionResult Index()
        {
            return View();
        }
        #region APIs
        [HttpGet]
        public IActionResult GetAll()
        {
             return Json(new { data =_unitOfWork.coverType.GetAll() });
  
        }
        #endregion
        public IActionResult Upsert(int? Id)
        {
            CoverType coverType=new CoverType();
            if(Id==null)return View(coverType);//create
            coverType=_unitOfWork.coverType.Get(Id.GetValueOrDefault());
            return View(coverType);
        }
        [HttpPost]
        public IActionResult Upsert(CoverType coverType)
        {
            if(coverType==null)return NotFound();
            if(!ModelState.IsValid)return View(coverType);
            if(coverType.Id==0)
                _unitOfWork.coverType.Add(coverType);
            else
                _unitOfWork.coverType.Update(coverType);
            _unitOfWork.Save();
            return RedirectToAction(nameof(Index));

        }
    }
}
