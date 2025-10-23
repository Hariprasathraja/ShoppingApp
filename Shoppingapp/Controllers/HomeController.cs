using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Shoppingapp.Models;
using ShoppingDAL.Repository;
using System.Diagnostics;

namespace Shoppingapp.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        private readonly IShoppingRepository _repo;
        public HomeController(IShoppingRepository repository)
        {
            _repo = repository;
        }

        public IActionResult Index()
        {
            if(HttpContext.Session.GetString("isLoggedIn")!=null && HttpContext.Session.GetString("IsLoggedIn") == "True")
            {
                if (HttpContext.Session.GetString("userRole") == "1")
                {
                    ViewData["Layout"] = "AdminLayout";
                }
                else
                {
                    ViewData["Layout"] = "UserLayout";
                }
            }
            else
            {
                ViewData["Layout"] = "HomeLayout";
            }
            return View();
        }

        public IActionResult ContactUs()
        {
            if (HttpContext.Session.GetString("isLoggedIn") != null && HttpContext.Session.GetString("IsLoggedIn") == "True")
            {
                if (HttpContext.Session.GetString("userRole") == "1")
                {
                    ViewData["Layout"] = "AdminLayout";
                }
                else
                {
                    ViewData["Layout"] = "UserLayout";
                }
            }
            else
            {
                ViewData["Layout"] = "HomeLayout";
            }
            return View();
        }

        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Login(IFormCollection form)
        {
            try
            {
                string uid = form["UserId"].ToString();
                string pass = form["Password"].ToString();
                _logger.LogInformation("uid: " + uid + " pass=" + pass);
                ShoppingDAL.EntityModel.User entUser = _repo.Login(uid, pass);
                _logger.LogInformation(entUser.Name + entUser.UserRole);
                if (entUser != null)
                {
                    HttpContext.Session.SetString("isLoggedIn","True");
                    HttpContext.Session.SetString("userName",entUser.Name);
                    HttpContext.Session.SetString("userRole",entUser.UserRoleId.ToString());
                    HttpContext.Session.SetString("userId",entUser.UserId);
                    return RedirectToAction("Index", "Product");
                }
            }catch (Exception e)
            {
                ViewBag.Error = "Login Failed. Please try again.";
            }
            return View();
        }

        [HttpGet]
        public IActionResult Logout()
        {
            HttpContext.Session.Remove("isLoggedIn");
            HttpContext.Session.Remove("userName");
            HttpContext.Session.Remove("userRole");
            HttpContext.Session.Remove("userId");
            //OrderController.Cart.Clear();
            return RedirectToAction("Login");
        }

        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }
        [HttpPost]
        public IActionResult Register(User mvcObj)
        {
            try
            {
                ShoppingDAL.EntityModel.User entObj = new ShoppingDAL.EntityModel.User();
                entObj.UserId = mvcObj.UserId;
                entObj.Email = mvcObj.Email;
                entObj.Name = mvcObj.Name;
                entObj.Password = mvcObj.Password;
                entObj.Address = mvcObj.Address;
                entObj.UserRoleId = 2;
                bool user = _repo.Register(entObj);
                if (user)
                {
                    TempData["Msg"] = "User registered successfully. Please login to proceed";
                    return RedirectToAction("Login");
                }
            }catch (Exception e)
            {
                ViewBag.Error = "Registration Failed";
            }
            return View();
        }

        [HttpGet]
        public IActionResult UpdateProfile()
        {
            try
            {
                User mvcObj = new User();
                if(HttpContext.Session.GetString("isLoggedIn")!=null && HttpContext.Session.GetString("isLoggedIn") == "True")
                {
                    var entUser = _repo.GetUserById(HttpContext.Session.GetString("userId"));
                    mvcObj.UserId = entUser.UserId;
                    mvcObj.Email = entUser.Email;
                    mvcObj.Name = entUser.Name;
                    mvcObj.Password = entUser.Password;
                    mvcObj.Address = entUser.Address;
                    return View(mvcObj);
                }
                else
                {
                    return RedirectToAction("Login", "Home");
                }
            }catch(Exception e)
            {
                return RedirectToAction("Error");
            }
        }

        [HttpPost]
        public IActionResult UpdateProfile(User mvcObj)
        {
            try
            {
                ShoppingDAL.EntityModel.User entObj = new ShoppingDAL.EntityModel.User();
                entObj.UserId = mvcObj.UserId;
                entObj.Email = mvcObj.Email;
                entObj.Name = mvcObj.Name;
                entObj.Address = mvcObj.Address;
                bool result = _repo.UpdateProfile(entObj);
                if (result)
                {
                    ViewBag["msg"] = "Profile Updated";
                }
            }catch (Exception e)
            {
                ViewBag["msg"] = "Update Failed";
            }
            return View();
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
