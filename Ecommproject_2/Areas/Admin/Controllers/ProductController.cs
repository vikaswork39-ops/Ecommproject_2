using Ecommproject_2.DataAccess.Repository;
using Ecommproject_2.DataAccess.Repository.IRepository;
using Ecommproject_2.Models;
using Ecommproject_2.Models.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Ecommproject_2.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class ProductController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IWebHostEnvironment _webHostEnvironment;
        public ProductController(IUnitOfWork unitOfWork, IWebHostEnvironment webHostEnvironment)
        {
            _unitOfWork = unitOfWork;
            _webHostEnvironment = webHostEnvironment;
        }
        public IActionResult Index()
        {
            return View();
        }
        #region APIs
        [HttpGet]
        public IActionResult GetAll()
        {
            return Json(new { data = _unitOfWork.Product.GetAll() });
        }
        #endregion
        public IActionResult Upsert(int? id)
        {
            ProductVM productVM = new ProductVM()
            {
                Product=new Product(),
                CategoryList = _unitOfWork.category.GetAll().Select(cl => new SelectListItem()
                {
                    Text = cl.Name,
                    Value = cl.Id.ToString()
                }),
                CoverTypeList=_unitOfWork.coverType.GetAll().Select(ct=>new SelectListItem()
                {
                    Text = ct.Name,
                    Value=ct.Id.ToString()
                })
            };
            
            if(id==null)return View(productVM);//create
            productVM.Product=_unitOfWork.Product.Get(id.GetValueOrDefault());
            if(productVM.Product==null)return NotFound();
            return View(productVM);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Upsert(ProductVM productVM)
        {
            if (!ModelState.IsValid)
            {
                var webhostroot=_webHostEnvironment.WebRootPath;
                var files=HttpContext.Request.Form.Files;
                if (files.Count() > 0)
                {
                    var filename=Guid.NewGuid().ToString();
                    var extension = Path.GetExtension(files[0].FileName);
                    var uploads=Path.Combine(webhostroot,"Images\\Products");
                    if (productVM.Product.id != 0)
                    {
                        var imagesexists = _unitOfWork.Product.Get(productVM.Product.id).imageurl;
                        productVM.Product.imageurl = imagesexists;
                    }
                    if (productVM.Product.imageurl != null)
                    {
                        var imagePath=Path.Combine(webhostroot,productVM.Product.imageurl.Trim('\\'));
                        if (System.IO.File.Exists(imagePath))
                        {
                            System.IO.File.Delete(imagePath);
                        }
                    }
                    using (var filestream=new FileStream(Path.Combine(uploads,filename+extension),FileMode.Create))
                    {
                        files[0].CopyTo(filestream);
                    }
                    productVM.Product.imageurl="\\Images\\Products\\"+filename+extension;
                }
                else
                {
                    if (productVM.Product.id != 0)
                    {
                        var imagesexsist = _unitOfWork.Product.Get(productVM.Product.id).imageurl;
                        productVM.Product.imageurl=imagesexsist;
                    }
                }
                if (productVM.Product.id==0)
                    _unitOfWork.Product.Add(productVM.Product);
                else
                    _unitOfWork.Product.Update(productVM.Product);
                _unitOfWork.Save();
                return RedirectToAction(nameof(Index));
               
            }
            else
            {
                productVM =new ProductVM()
                {
                    Product = new Product(),
                    CategoryList = _unitOfWork.category.GetAll().Select(cl => new SelectListItem()
                    {
                        Text = cl.Name,
                        Value = cl.Id.ToString()
                    }),
                    CoverTypeList = _unitOfWork.coverType.GetAll().Select(cl => new SelectListItem()
                    {
                        Text = cl.Name,
                        Value = cl.Id.ToString()
                    })
                };
                if (productVM.Product.id != 0)
                {
                    productVM.Product =_unitOfWork.Product.Get(productVM.Product.id);
                }
                return View(productVM);
            }
        }
    }
}
