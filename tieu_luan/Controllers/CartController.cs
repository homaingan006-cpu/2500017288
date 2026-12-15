using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using tieu_luan.Models;

namespace tieu_luan.Controllers
{
    public class CartController : Controller
    {
            private Entities5 db = new Entities5();

            // Lấy giỏ hàng từ Session
            private List<CartItem> GetCart()
            {
                var cart = Session["Cart"] as List<CartItem>;
                if (cart == null)
                {
                    cart = new List<CartItem>();
                    Session["Cart"] = cart;
                }
                return cart;
            }

            // Màn hình giỏ hàng
            public ActionResult Index()
            {
                if (Session["UserId"] == null) return RedirectToAction("Login", "Account");

                var cart = GetCart();
                ViewBag.TotalAmount = cart.Sum(item => item.SubTotal);
                return View(cart);
            }

            // Thêm sản phẩm vào giỏ hàng
            public ActionResult AddToCart(int id)
            {
                if (Session["UserId"] == null) return RedirectToAction("Login", "Account");

                var product = db.Products.FirstOrDefault(p => p.ProductId == id);
                if (product != null)
                {
                    var cart = GetCart();
                    var existingItem = cart.FirstOrDefault(c => c.ProductId == id);
                    if (existingItem != null)
                    {
                        existingItem.Quantity++;
                    }
                    else
                    {
                        cart.Add(new CartItem
                        {
                            ProductId = product.ProductId,
                            ProductName = product.ProductName,
                            Price = product.Price,
                            Quantity = 1
                        });
                    }
                }
                return RedirectToAction("Index", "Products");
            }

            // Gỡ bỏ từng sản phẩm ra khỏi giỏ hàng
            public ActionResult RemoveFromCart(int id)
            {
                var cart = GetCart();
                var item = cart.FirstOrDefault(c => c.ProductId == id);
                if (item != null)
                {
                    if (item.Quantity > 1)
                    {
                        item.Quantity--;
                    }
                    else
                    {
                        cart.Remove(item);
                    }
                }
                return RedirectToAction("Index");
            }
            // Nút Thanh toán -> Lưu vào DB và chuyển sang Màn hình Hóa đơn
            [HttpPost]
            public ActionResult Checkout()
            {
                if (Session["UserId"] == null) return RedirectToAction("Login", "Account");

                var cart = GetCart();
                if (!cart.Any()) return RedirectToAction("Index");

                // 1. Tạo hóa đơn (Orders)
                var order = new Order
                {
                    UserId = (int)Session["UserId"],
                    OrderDate = DateTime.Now,
                    TotalAmount = cart.Sum(c => c.SubTotal)
                };
                db.Orders.Add(order);
                db.SaveChanges();

                // 2. Lưu chi tiết từng sản phẩm vào OrderDetails
                foreach (var item in cart)
                {
                    var detail = new OrderDetail
                    {
                        OrderId = order.OrderId,
                        ProductId = item.ProductId,
                        Quantity = item.Quantity,
                        UnitPrice = item.Price
                    };
                    db.OrderDetails.Add(detail);
                }
                db.SaveChanges();

                // 3. Xóa giỏ hàng sau khi thanh toán
                Session["Cart"] = null;

                return RedirectToAction("Invoice", new { orderId = order.OrderId });
            }

            // Màn hình Hóa đơn (sau khi thanh toán)
            public ActionResult Invoice(int? orderId)
            {
                if (Session["UserId"] == null) return RedirectToAction("Login", "Account");

                int currentUserId = (int)Session["UserId"];
                Order order;

                if (orderId.HasValue)
                {
                    order = db.Orders.FirstOrDefault(o => o.OrderId == orderId.Value);
                }
                else
                {
                    // Nếu truy cập trực tiếp /Cart/Invoice không có orderId -> Lấy hóa đơn mới nhất của tài khoản đang đăng nhập
                    order = db.Orders
                              .Where(o => o.UserId == currentUserId)
                              .OrderByDescending(o => o.OrderDate)
                              .FirstOrDefault();
                }

                // Nếu tài khoản chưa từng thanh toán hóa đơn nào thì quay về trang sản phẩm
                if (order == null) return RedirectToAction("Index", "Products");

                return View(order);
            }
        }
}