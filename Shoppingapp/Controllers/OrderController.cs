using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Shoppingapp.Models;
using ShoppingDAL;
using ShoppingDAL.Repository;

namespace Shoppingapp.Controllers
{
    public class OrderController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly IShoppingRepository _repo;

        public OrderController(ILogger<HomeController> logger, IShoppingRepository repository)
        {
            _logger = logger;
            _repo = repository;
        }
        public static List<Models.OrderItem> Cart = new List<Models.OrderItem>();
        static double OrderTotal;
        public IActionResult AddToCart(int id)
        {
            _logger.LogInformation("Inside AddToCart in OrderController");
            _logger.LogInformation("Cart Count="+ Cart.Count.ToString()+ "Id=" +id);
            if(Cart.Count != 0 )
            {
                bool flag = false;
                foreach(Models.OrderItem item in Cart)
                {
                    if(item.product.ProductId==id)
                    {
                        if (_repo.GetAvailableUnits(id) > 0)
                        {
                            item.Quantity++;
                            OrderTotal = OrderTotal + item.product.UnitPrice;
                            flag = true;
                            break;
                        }
                    }
                }
                if (!flag)
                {
                    Models.OrderItem newItem=new Models.OrderItem();
                    var entProduct=_repo.GetProductById(id);
                    newItem.product = new Models.Product
                    {
                        category = new Models.Category { CategoryId = entProduct.CategoryId },
                        ProductDescription =entProduct.ProductDescription,
                        ProductId=entProduct.ProductId,
                        ProductName=entProduct.ProductName,
                        UnitPrice=entProduct.UnitPrice,
                        UnitsAvailable=entProduct.UnitsAvailable
                    };
                    if (newItem.product.UnitsAvailable > 0)
                    {
                        newItem.Quantity = 1;
                        OrderTotal=OrderTotal + newItem.product.UnitPrice;
                        Cart.Add(newItem);
                    }
                }
            }
            else
            {
                Models.OrderItem newItem=new OrderItem();
                var entProduct = _repo.GetProductById(id);
                newItem.product = new Models.Product
                {
                    category = new Models.Category { CategoryId = entProduct.CategoryId },
                    ProductDescription = entProduct.ProductDescription,
                    ProductId = entProduct.ProductId,
                    ProductName = entProduct.ProductName,
                    UnitPrice = entProduct.UnitPrice,
                    UnitsAvailable = entProduct.QuantityAvailable
                };
                if (newItem.product.UnitsAvailable > 0)
                {
                    newItem.Quantity = 1;
                    OrderTotal = OrderTotal + newItem.product.UnitPrice;
                    Cart.Add(newItem);
                }
            }
            ViewData["count"] = Cart.Count();
            _logger.LogInformation("ViewData[\"count\"]" + ViewData["count"]);
            return RedirectToAction("Index","Product");
        }

        public IActionResult RemoveCart(int id)
        {
            _logger.LogInformation("Inside RemoveCart in OrderController");
            _logger.LogInformation("Cart.Count=" + Cart.Count.ToString() + "Id=" + id);

            if (Cart != null)
            {
                foreach(Models.OrderItem item in Cart)
                {
                    if(item.product.ProductId == id)
                    {
                        Cart.Remove(item);
                        break;
                    }
                }
            }
            else
            {
                ViewBag.error = "Cart is Empty";
            }
            ViewData["count"]=Cart.Count();
            _logger.LogInformation("ViewData[\"count\"]=" + ViewData["count"]);
            return RedirectToAction("Index", "Product");
        }

        [HttpGet]
        public IActionResult OrderSummary()
        {
            _logger.LogInformation("Inside OrderSummary in OrderController");
            ViewData["count"] = Cart.Count();
            TempData["orderTotal"] = OrderTotal;
            _logger.LogInformation("Cart.Count()=" + Cart.Count() + "OrderTotal=" + OrderTotal);

            return View(Cart);
        }

        [HttpPost]
        public IActionResult PlaceOrder()
        {
            _logger.LogInformation("Inside PlaceOrder in OrderController");
            ShoppingDAL.EntityModel.Order entOrder = new ShoppingDAL.EntityModel.Order();
            entOrder.Items = new List<ShoppingDAL.EntityModel.OrderItem>();

            foreach (var mvcItem in Cart)
            {
                var entItem = new ShoppingDAL.EntityModel.OrderItem
                {
                    ProductId = mvcItem.product.ProductId,
                    Quantity = mvcItem.Quantity
                };
                entOrder.Items.Add(entItem);
            }
            entOrder.OrderCost = (float)Cart.Sum(item => item.product.UnitPrice * item.Quantity);
            entOrder.OrderedDate=DateTime.Now;
            entOrder.UserId = HttpContext.Session.GetString("userId");
            int orderId = _repo.PlaceOrder(entOrder);
            if (orderId != 0)
            {
                Cart.Clear();
                ViewData["orderId"] = orderId;
            }
            ViewData["count"]=Cart.Count();
            return View();
        }

        [HttpGet]
        public IActionResult Index()
        {
            _logger.LogInformation("Inside Index action in OrderController");

            if(HttpContext.Session.GetString("isLoggedIn")!=null &&
                HttpContext.Session.GetString("isLoggedIn")=="True" &&
                HttpContext.Session.GetString("userRole") == "1")
            {
                List<Models.Order> mvcList = new List<Models.Order>();
                try
                {
                    List<ShoppingDAL.EntityModel.Order> entList = _repo.GetOrders();
                    foreach(ShoppingDAL.EntityModel.Order entObj in entList)
                    {
                        Models.Order mvcObj= new Models.Order();
                        mvcObj.OrderCost = (float)entObj.OrderCost;
                        mvcObj.OrderedDate=entObj.OrderedDate;
                        mvcObj.OrderId = entObj.OrderId;
                        mvcObj.user=new Models.User { Name=entObj.User.Name ,Address=entObj.User.Address};
                        mvcList.Add(mvcObj);
                    }
                    ViewBag.role = HttpContext.Session.GetString("userRole");
                    return View(mvcList);
                }
                catch (Exception e)
                {
                    return RedirectToAction("Error");
                }
            }
            else
            {
                return RedirectToAction("Login", "Home");
            }
        }
    }
}
