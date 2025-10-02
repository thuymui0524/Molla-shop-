using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Molla.Models;


namespace Molla.Areas.Admin.Controllers
{
    public class PriceController : BaseController
    {
        // GET: Admin/Price
        public ActionResult Index(Guid Id)
        {
            return View(Id);
        }
        public ActionResult Edit(Guid? Id, Guid productId)
        {
            Product_Price item = new Product_Price();
            item.ProductId = productId;
            if(Id != null)
            {
                item = db.Product_Price.Find(Id);
            }
            var colors = new SelectList(db.Colors.ToList(), "Id", "Name");
            ViewBag.Color = colors;
            var sizes = new SelectList(db.Sizes.Where(s=>s.ParentId.ToString() == "A7391498-AC25-45E6-80F6-90FC654C2DCC").ToList(), "Id", "Name");
            ViewBag.Size = sizes;
            return View(item);
        }
        public ActionResult getPrices(Guid productId)
        {
            var draw = Request.Form.GetValues("draw").FirstOrDefault();
            var start = Request.Form.GetValues("start").FirstOrDefault();
            var length = Request.Form.GetValues("length").FirstOrDefault();
            var searchValue = Request.Form.GetValues("search[value]").FirstOrDefault();
            int pageSize = length != null ? Convert.ToInt32(length) : 0;
            int skip = start != null ? Convert.ToInt32(start) : 0;
            int recordsTotal = 0;
            var items = db.Product_Price.Where(p => p.ProductId == productId).ToList().Select(p => new
            {
                p.Id,
                p.Picture,
                Color = db.Colors.Find(p.ColorId).Name,
                Size = db.Sizes.Find(p.SizeId).Name,
                p.Price,
                p.Amount
            });
            if (!string.IsNullOrEmpty(searchValue))
            {
                items = items.Where(n => n.Size.ToLower().Contains(searchValue.ToLower()) || n.Color.ToLower().Contains(searchValue.ToLower())).ToList();
            }
            recordsTotal = items.Count();
            items = items.OrderByDescending(n => n.Amount).Skip(skip).Take(pageSize).ToList();
            return Json(new { draw = draw, recordsFiltered = recordsTotal, recordsTotal = recordsTotal, data = items });
        }
        [HttpPost]
        public ActionResult Save(FormCollection form)
        {
            Guid Id = Guid.Parse(form["Id"]);
            Product_Price item;
            if(Id == Guid.Empty)
            {//add new
                item = new Product_Price();
                item.Id = Guid.NewGuid();
                db.Product_Price.Add(item);
            }
            else
            {
                item = db.Product_Price.Find(Id);
            }
            item.ProductId = Guid.Parse(form["ProductId"]);
            item.SizeId = Guid.Parse(form["SizeId"]);
            item.ColorId = Guid.Parse(form["ColorId"]);
            item.Price = decimal.Parse(form["Price"]);
            item.Amount = int.Parse(form["Amount"]);
            HttpPostedFileBase file = Request.Files[0];
            if(file != null && file.ContentLength > 0)
            {
                string path = Server.MapPath("/assets/images/products/" + file.FileName);
                file.SaveAs(path);
                item.Picture = file.FileName;
            }
            db.SaveChanges();
            return RedirectToAction("Index", "Price", new { Id = item.ProductId });
        }
    }
}