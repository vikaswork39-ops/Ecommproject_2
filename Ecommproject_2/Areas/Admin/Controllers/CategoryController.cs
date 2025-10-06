using Ecommproject_2.DataAccess.Repository.IRepository;
using Ecommproject_2.Models;
using Microsoft.AspNetCore.Mvc;

namespace Ecommproject_2.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class CategoryController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;
        public CategoryController(IUnitOfWork unitOfWork)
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
            var categorylist = _unitOfWork.category.GetAll();
            return Json(new { data = categorylist });
        }
        #endregion
        public IActionResult Upsert(int? id)
        {
            Category category = new Category();
            if (id == null) return View(category);//create
            //edit
            category = _unitOfWork.category.Get(id.GetValueOrDefault());
            if (category == null) return NotFound();
            return View(category);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Upsert(Category category)
        {
            if (category == null) return NotFound();
            if (!ModelState.IsValid) return View(category);
            if (category.Id == 0)
                _unitOfWork.category.Add(category);
            else
                _unitOfWork.category.Update(category);
            _unitOfWork.Save();
            return RedirectToAction(nameof(Index));


        }
    }
}
