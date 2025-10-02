using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Molla.Models;

namespace Molla.Controllers
{
    public class ProductController : Controller
    {
        MollaEntities db = new MollaEntities();
        // GET: Product
        public ActionResult Index()
        {
            var items = db.Categories.Where(c => c.ParentId.ToString() == "00f2b379-83f3-4a1b-8f9e-e31ea0121e59").OrderBy(c=>c.Name).ToList();
            var categories = items.Select(i => new List<string>
            {
                i.Id.ToString(),
                i.Name,
                db.Product_Category.Where(p=>p.CategoryId == i.Id).Count().ToString()
            }).ToList();
            ViewBag.Categories = categories;
            var sizes = db.Sizes.Where(s=>s.ParentId.ToString() == "A7391498-AC25-45E6-80F6-90FC654C2DCC").OrderBy(s=>s.Name).ToList();
            ViewBag.Sizes = sizes;

            var colors = db.Colors.ToList();
            ViewBag.Colors = colors;

            var brands = db.Brands.ToList();
            ViewBag.Brands = brands;
            return View();
        }
        public ActionResult Details(Guid Id)
        {
            var product = db.Products.Find(Id);
            return View(product);
        }
        public   ActionResult getPrices(Guid productId, Guid colorId, Guid sizeId)
        {
            var item = db.Product_Price.Where(p => p.ProductId == productId && p.ColorId == colorId && p.SizeId == sizeId).FirstOrDefault();
            if (item == null)
                item = new Product_Price();
            return new JsonResult() { Data = item, JsonRequestBehavior = JsonRequestBehavior.AllowGet };
        }
        public ActionResult Products(List<Guid?> Categories, List<Guid?> Sizes, Guid? Color, List<Guid?> Brands, decimal PriceFrom =0, decimal PriceTo =0, string Orderby = "Date", int Page = 1)
        {
            int itemsPerPage = 6;
            var items = db.Products.ToList();
            if (Categories != null)
            {
                items = items.Where(p => db.Product_Category.Where(c => Categories.Contains(c.CategoryId)).Select(c => c.ProductId).Contains(p.Id)).ToList();
            }
            if (Sizes != null)
            {
                items = items.Where(p => db.Product_Price.Where(c => Sizes.Contains(c.SizeId)).Select(c => c.ProductId).Contains(p.Id)).ToList();
            }
            if(Color != null)
            {
                items = items.Where(p => db.Product_Price.Where(c => c.ColorId == Color).Select(c => c.ProductId).Contains(p.Id)).ToList();
            }
            if(Brands != null)
            {
                items = items.Where(p => Brands.Contains(p.BrandId)).ToList();
            }
            items = items.Where(p => db.Product_Price.Where(c => c.Price >= PriceFrom && c.Price <= PriceTo).Select(c => c.ProductId).Contains(p.Id)).ToList();
            switch (Orderby)
            {
                case "Date":
                    items = items.OrderByDescending(p => p.CreatedDate).ToList();
                    break;
                case "Rated":                    
                    var productVote = (from v in db.Product_Voting
                                       group v by new
                                       {
                                           v.ProductId
                                       } into g
                                       select new
                                       {
                                           g.Key,
                                           VoteAvg = g.Average(p => p.Star)
                                       }).ToList();

                    var data = (from a in productVote
                                join b in items on a.Key.ProductId equals b.Id
                                orderby a.VoteAvg descending
                                select b).ToList();

                    items.Clear();
                    items.AddRange(data);                   
                    break;
            }
            int totalItems = items.Count();
            items = items.Skip((Page - 1) * itemsPerPage).Take(itemsPerPage).ToList();
            Dictionary<string, object> myJson = new Dictionary<string, object>();
            var products = items.Select(i => new List<string>
            {
                i.Id.ToString(),
                i.Picture,
                string.Join(", ", db.Categories.Where(c=>db.Product_Category.Where(d=>d.ProductId==i.Id).Select(d=>d.CategoryId).Contains(c.Id)).Select(c=>c.Name).ToArray()),
                i.Name,
                i.Description,
                string.Join(", ", db.Product_Price.Where(p=>p.ProductId==i.Id).Select(p=>p.Picture).ToArray()),
                db.Product_Price.Where(p=>p.ProductId==i.Id).Min(p=>p.Price).ToString(),
                db.Product_Voting.Where(p=>p.ProductId==i.Id).Count().ToString(),
                db.Product_Voting.Where(p=>p.ProductId==i.Id).Average(p=>p.Star).ToString()
            });
            myJson.Add("Products", products);
            myJson.Add("TotalItems", totalItems);
            int totalPage = totalItems / itemsPerPage;
            if (totalPage * itemsPerPage < totalItems)
                totalPage++;
            myJson.Add("TotalPages", totalPage);
            return new JsonResult() { Data = myJson, JsonRequestBehavior = JsonRequestBehavior.AllowGet };
        }

        public ActionResult getCart()
        {
            List<myCart> myProducts = new List<myCart>();
            if(Session["Cart"] != null)
            {
                myProducts = (List<myCart>)Session["Cart"];
            }
            return new JsonResult() { Data = myProducts, JsonRequestBehavior = JsonRequestBehavior.AllowGet };
        }
        public ActionResult addCart(Guid productId, Guid colorId, Guid sizeId, int amount = 1)
        {
            List<myCart> myProducts = new List<myCart>();
            if (Session["Cart"] != null)
            {
                myProducts = (List<myCart>)Session["Cart"];
            }
            var product = db.Products.Find(productId);
            var product_price = db.Product_Price.Where(p => p.ProductId == productId && p.ColorId == colorId && p.SizeId == sizeId).FirstOrDefault();
            if (product_price != null)
            {
                myProducts.Add(new myCart()
                {
                    _product = product,
                    _product_price = product_price,
                    _amount = amount
                });
                Session["Cart"] = myProducts;
            }            
            return new JsonResult() { Data = "", JsonRequestBehavior = JsonRequestBehavior.AllowGet };
        }
    }
    public class myCart
    {
        public Product_Price _product_price { get; set; }
        public Product _product { get; set; }
        public int _amount { get; set; }
    }   
}