using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Shoppingapp.Models;
using ShoppingDAL.Repository;

namespace Shoppingapp.Controllers
{
    [Authorize]
    public class CategoryController : Controller
    {
        IShoppingRepository repo;
        public CategoryController(IShoppingRepository repository)
        {
            repo = repository;
        }

        [HttpGet]
        public IActionResult Index()
        {
            List<Models.Category> mvcList=new List<Models.Category>();
            try
            {
                if(HttpContext.Session.GetString("isLoggedIn")!=null &&
                    HttpContext.Session.GetString("isLoggedIn")=="True" &&
                    HttpContext.Session.GetString("userRole") == "1")
                {
                    List<ShoppingDAL.EntityModel.Category> entList = repo.GetCategories();

                    foreach(ShoppingDAL.EntityModel.Category ent in entList)
                    {
                        Category mvcObj=new Category();
                        mvcObj.CategoryId = ent.CategoryId;
                        mvcObj.CategoryName = ent.CategoryName;
                        mvcList.Add(mvcObj);
                    }
                }
                else
                {
                    return RedirectToAction("Login", "Home");
                }
            }catch(Exception e)
            {
                return RedirectToAction("Error");
            } 
            return View(mvcList);
        }

        public ActionResult Create(IFormCollection form)
        {
            Category entObj=new Category();
            try
            {
                var dalCategory = new ShoppingDAL.EntityModel.Category
                {
                    CategoryName = form["newCategory"]
                };
                bool result = repo.AddCategory(dalCategory);
                if (result)
                {
                    ViewBag.error = null;
                    ViewBag.msg = "Category ID " + dalCategory.CategoryId.ToString() + " added successfully";
                }
                else
                {
                    ViewBag.msg = null;
                    ViewBag.error = "Error! Please try again";
                }
            }catch (Exception e)
            {
                return RedirectToAction("Error");
            }
            return RedirectToAction("Index", "Category");
        }

        [HttpPost]
        public ActionResult Edit(Category category)
        {
            try
            {
                repo.UpdateCategoryName(category.CategoryId, category.CategoryName);
            }catch (Exception e)
            {
                ViewBag.error = "Something went wrong! Please try again";
            }
            return RedirectToAction("Index", "Category");
        }
        public ActionResult Delete(int id)
        {
            try
            {
                if (repo.RemoveCategory(id))
                {
                    ViewBag.msg = "Category removed";
                }
            }catch (Exception e)
            {
                ViewBag.error = "Something went wrong! Please try again";
            }
            return RedirectToAction("Index", "Category");
        }
    }
}
