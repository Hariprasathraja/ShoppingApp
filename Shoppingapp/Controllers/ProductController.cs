using Microsoft.AspNetCore.Mvc;
using ShoppingDAL.EntityModel;
using ShoppingDAL.Repository;

namespace Shoppingapp.Controllers
{
    
    public class ProductController : Controller
    {
        IShoppingRepository repo;
        
        public ProductController(IShoppingRepository Repository)
        {
            repo=Repository;
        }
        public IActionResult Index()
        {
            ViewData["count"]=OrderController.Cart.Count();
            if(HttpContext.Session.GetString("isLoggedIn")!=null &&
                HttpContext.Session.GetString("isLoggedIn") == "True")
            {
                List<Models.Product> mvcList = new List<Models.Product>();
                try
                {
                    List<Product> entList = repo.GetProducts();
                    foreach (var ent in entList)
                    {
                        Models.Product mvcObj = new Models.Product();
                        mvcObj.ProductId = ent.ProductId;
                        mvcObj.ProductName = ent.ProductName;
                        mvcObj.ProductDescription = ent.ProductDescription;
                        mvcObj.UnitPrice = ent.UnitPrice;
                        mvcObj.UnitsAvailable = ent.QuantityAvailable;
                        mvcObj.category = new Models.Category
                        {
                            CategoryId = ent.Category.CategoryId,
                            CategoryName = ent.Category.CategoryName
                        };
                        mvcList.Add(mvcObj);
                    }
                }catch (Exception e)
                {
                    return RedirectToAction("Error");
                }
            }
            else
            {
                return RedirectToAction("Login", "Home");
            }
            return View();
        }

        [HttpGet]
        public IActionResult Create()
        {
            if(HttpContext.Session.GetString("isLoggedIn")!=null &&
                HttpContext.Session.GetString("isLoggedIn") == "True")
            {
                return View();
            }
            else
            {
                return RedirectToAction("Login", "Home");
            }
        }

        [HttpPost]
        public IActionResult Create(Models.Product mvcObj)
        {
            Product entObj=new Product();
            try
            {
                entObj.ProductName = mvcObj.ProductName;
                entObj.ProductDescription = mvcObj.ProductDescription;
                entObj.UnitPrice = mvcObj.UnitPrice;
                entObj.QuantityAvailable = mvcObj.UnitsAvailable;
                entObj.CategoryId = mvcObj.category.CategoryId;
                bool result = repo.AddProduct(entObj);

                if (result)
                {
                    ViewBag.error = null;
                    ViewBag.msg = "Product Id " + entObj.ProductId.ToString() + " added successfully";
                }
                else
                {
                    ViewBag.error = null;
                    ViewBag.msg = "Update failed. Please try again";
                }
            }catch (Exception e)
            {
                return RedirectToAction("Error");
            }
            return RedirectToAction("Index", "Product");
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            if(HttpContext.Session.GetString("isLoggedIn")!=null &&
                HttpContext.Session.GetString("isLoggedIn")=="True")
            {
                Models.Product mvcObj=new Models.Product();
                try
                {
                    Product entObj = repo.GetProductById(id);

                    mvcObj.ProductId = entObj.ProductId;
                    mvcObj.ProductName = entObj.ProductName;
                    mvcObj.ProductDescription = entObj.ProductDescription;
                    mvcObj.UnitPrice = entObj.UnitPrice;
                    mvcObj.UnitsAvailable = entObj.QuantityAvailable;
                    mvcObj.category = new Models.Category
                    {
                        CategoryId = entObj.Category.CategoryId,
                        CategoryName = entObj.Category.CategoryName
                    };
                }catch (Exception e)
                {
                    return RedirectToAction("Error");
                }
                return View(mvcObj);
            }
            else
            {
                return RedirectToAction("Login", "Home");
            }
        }

        [HttpPost]
        public IActionResult Edit(Models.Product mvcObj)
        {
            Product entObj=new Product();
            try
            {
                entObj.ProductId = mvcObj.ProductId;
                entObj.ProductName = mvcObj.ProductName;
                entObj.ProductDescription = mvcObj.ProductDescription;
                entObj.UnitPrice = mvcObj.UnitPrice;
                entObj.QuantityAvailable = mvcObj.UnitsAvailable;
                bool result = repo.UpdateProductDetails(entObj);

                if (result)
                {
                    ViewBag.error = null;
                    ViewBag.msg = "Product details updated successfully";
                }
                else
                {
                    ViewBag.error = null;
                    ViewBag.msg = "Update failed. Please try again";
                }
            }catch (Exception e)
            {
                return RedirectToAction("Error");
            }
            return RedirectToAction("Index", "Product");
        }

        [HttpGet]
        public IActionResult Remove(int id)
        {
            Models.Product mvcObj= new Models.Product();
            try
            {
                bool result = repo.RemoveProduct(id);
                if (result)
                {
                    ViewBag.msg = "Product removed";
                }
                else
                {
                    ViewBag.error = "Delete operation failed. please try again";
                }
            }catch(Exception e)
            {
                return RedirectToAction("Error");
            }
            return RedirectToAction("Index");
        }
    
        [HttpPost]
        public IActionResult Index(string searchTerm)
        {
            List<Models.Product> mvcList=new List<Models.Product>();
            try
            {
                List<Product> entList = repo.SearchProducts(searchTerm);
                foreach (Product entObj in entList)
                {
                    Models.Product mvcObj=new Models.Product();
                    mvcObj.ProductId = entObj.ProductId;
                    mvcObj.ProductName = entObj.ProductName;
                    mvcObj.ProductDescription = entObj.ProductDescription;
                    mvcObj.UnitPrice = entObj.UnitPrice;
                    mvcObj.UnitsAvailable = entObj.QuantityAvailable;
                    mvcObj.category = new Models.Category
                    {
                        CategoryId = entObj.Category.CategoryId,
                        CategoryName = entObj.Category.CategoryName
                    };
                    mvcList.Add(mvcObj);
                }
            }catch (Exception e)
            {
                return RedirectToAction("Error");
            }
            ViewBag.role = HttpContext.Session.GetString("userRole");
            return View(mvcList);
        }
    }
}
