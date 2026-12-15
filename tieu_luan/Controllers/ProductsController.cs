using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using tieu_luan.Models;

namespace tieu_luan.Controllers
{
    public class ProductsController : Controller
    {
        private Entities5 db = new Entities5();

        // 1. Màn hình danh sách sản phẩm
        public ActionResult Index()
        {
            if (Session["UserId"] == null) return RedirectToAction("Login", "Account");

            var products = db.Products.ToList();
            return View(products);
        }

        // 2. Màn hình chi tiết sản phẩm
        public ActionResult Details(int id)
        {
            if (Session["UserId"] == null) return RedirectToAction("Login", "Account");

            var product = db.Products.FirstOrDefault(p => p.ProductId == id);
            if (product == null) return HttpNotFound();

            return View(product);
        }
    }
}