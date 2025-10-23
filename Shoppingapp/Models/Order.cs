namespace Shoppingapp.Models
{
    public class Order
    {
        public int OrderId {  get; set; }
        public DateTime OrderedDate {  get; set; }
        public User user {  get; set; }
        public List<OrderItem> Items { get; set; }
        public float OrderCost {  get; set; }
    }
    public class OrderItem
    {
        public int Id { get; set; }
        public Order order { get; set; }
        public Product product { get; set; }
        public int Quantity {  get; set; }
    }
}
