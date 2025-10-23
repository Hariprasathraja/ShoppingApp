using ShoppingDAL.EntityModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingDAL.Repository
{
    public interface IShoppingRepository
    {
        #region User
        public bool Register(User entUser);
        public User Login(string username, string password);
        public User GetUserById(string userId);
        public bool UpdateProfile(User entUser);
        public int ResetPassword(string userid, string oldPass, string newPass);
        #endregion

        #region Product
        public List<Product> SearchProducts(string searchTerm);
        public List<Product> GetProducts();
        public List<Product> GetProductByCategory(string category);
        public Product GetProductById(int id);
        public bool AddProduct(Product product);
        public bool RemoveProduct(int id);
        public bool UpdateProductDetails(Product entProd);
        public int GetAvailableUnits(int id);
        #endregion

        #region Category
        public List<Category> GetCategories();
        public Category GetCategoryById(int id);
        public bool AddCategory(Category category);
        public bool RemoveCategory(int id);
        public bool UpdateCategoryName(int id, string newName);
        #endregion
        #region Order
        public int PlaceOrder(Order order);
        public List<Order> GetOrders();
        #endregion
    }
}
