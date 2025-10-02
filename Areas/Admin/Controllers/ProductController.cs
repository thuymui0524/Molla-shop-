using Molla.Models;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Molla.Areas.Admin.Controllers
{
    public class ProductController : BaseController
    {
        // GET: Admin/Product
        [HasCredential(RoleCode = "view-product-list")]
        public ActionResult Index()
        {
            var Categories = db.Categories.Where(c=>c.ParentId.ToString()== "00F2B379-83F3-4A1B-8F9E-E31EA0121E59").ToList();
            ViewBag.Categories = Categories;            
            return View();
        }
        public ActionResult getCategoriesChecked(Guid productId)
        {
            var items = db.Product_Category.Where(p => p.ProductId == productId).Select(p => p.CategoryId).ToList();
            return new JsonResult() { Data = items, JsonRequestBehavior = JsonRequestBehavior.AllowGet };
        }
        public ActionResult saveCategory(Guid productId, Guid categoryId)
        {
            var item = db.Product_Category.Where(p => p.ProductId == productId && p.CategoryId == categoryId).FirstOrDefault();
            
            if(item == null)
            { //Nhan vao nut check (truoc do chua check)
                item = new Product_Category();
                item.Id = Guid.NewGuid();
                item.ProductId = productId;
                item.CategoryId = categoryId;
                db.Product_Category.Add(item);
            }
            else
            {
                db.Product_Category.Remove(item);
            }
            db.SaveChanges();
            return new JsonResult() { Data = "", JsonRequestBehavior = JsonRequestBehavior.AllowGet };
        }
        public ActionResult getProducts()
        {
            var draw = Request.Form.GetValues("draw").FirstOrDefault();
            var start = Request.Form.GetValues("start").FirstOrDefault();
            var length = Request.Form.GetValues("length").FirstOrDefault();
            var searchValue = Request.Form.GetValues("search[value]").FirstOrDefault();
            int pageSize = length != null ? Convert.ToInt32(length) : 0;
            int skip = start != null ? Convert.ToInt32(start) : 0;
            int recordsTotal = 0;
            var items = db.Products.ToList().Select(n => new
            {
                n.Id,
                n.Name,
                Picture = n.Picture.Split(',')[0],
                BrandName = db.Brands.Find(n.BrandId).Name,
                n.CreatedDate,
                MemberName = db.Members.Find(n.CreatedBy).Name
            });
            if (!string.IsNullOrEmpty(searchValue))
            {
                items = items.Where(n => n.Name.ToLower().Contains(searchValue.ToLower())).ToList();
            }
            recordsTotal = items.Count();
            items = items.OrderByDescending(n => n.CreatedDate).Skip(skip).Take(pageSize).ToList();
            return Json(new { draw = draw, recordsFiltered = recordsTotal, recordsTotal = recordsTotal, data = items });
        }
        [HasCredential(RoleCode = "add-edit-product")]
        public ActionResult Edit(Guid? Id)
        {
            Product item = new Product();
            if (Id != null)
            {
                item = db.Products.Find(Id);
            }
            var brands = new SelectList(db.Brands.ToList(), "Id", "Name");
            ViewBag.Brands = brands;
            return View(item);
        }
        [HttpPost]
        [ValidateInput(false)]
        public ActionResult Save(FormCollection form, HttpPostedFileBase[] files)
        {
            Guid Id = Guid.Parse(form["Id"]);
            Product product = new Product();
            if (Id == Guid.Empty)
            {
                product.Id = Guid.NewGuid();
                product.CreatedDate = DateTime.Now;
                product.CreatedBy = member.Id;
                db.Products.Add(product);
            }
            product.Name = form["Name"];
            product.Description = form["Description"];
            product.Information = form["Information"];
            product.Additional = form["Additional"];
            product.Shipping = form["Shipping"];
            product.BrandId = Guid.Parse(form["BrandId"]);
            List<string> picture = new List<string>();
            foreach (HttpPostedFileBase file in files)
            {
                //Checking file is available to save.  
                if (file != null)
                {
                    var InputFileName = Path.GetFileName(file.FileName);
                    picture.Add(InputFileName);
                    string pic_big = InputFileName.Substring(0, InputFileName.LastIndexOf('.')) + "_big" + InputFileName.Substring(InputFileName.LastIndexOf("."));
                    var ServerSavePath = Path.Combine(Server.MapPath("~/assets/images/products/") + pic_big);
                    //Save file to server folder                    
                    string pic_normal = Server.MapPath("~/assets/images/products/") + InputFileName;
                    SaveResizeImage(Image.FromStream(file.InputStream), 458, pic_normal);
                    string pic_small = Server.MapPath("~/assets/images/products/") + InputFileName.Substring(0, InputFileName.LastIndexOf('.')) + "_small" + InputFileName.Substring(InputFileName.LastIndexOf("."));
                    SaveResizeImage(Image.FromStream(file.InputStream), 107, pic_small);
                    file.SaveAs(ServerSavePath);
                }
            }
            product.Picture = string.Join(",", picture.ToArray());
            db.SaveChanges();
            return RedirectToAction("Index", "Product", new { area = "Admin" });
        }
        public bool SaveResizeImage(Image img, int width, string path)
        {
            try
            {
                int originalW = img.Width;
                int originalH = img.Height;
                int resizedW = width;
                int resizedH = (originalH * resizedW) / originalW;
                Bitmap b = new Bitmap(resizedW, resizedH);
                Graphics g = Graphics.FromImage((Image)b);
                g.InterpolationMode = InterpolationMode.Bicubic;
                g.DrawImage(img, 0, 0, resizedW, resizedH);
                g.Dispose();
                b.Save(path);
                return true;
            }
            catch (Exception e)
            {
                return false;
            }
        }
        public ActionResult Remove(Guid Id)
        {
            db.Product_Voting.RemoveRange(db.Product_Voting.Where(p => p.ProductId == Id).ToList());
            List<string> picture_product_price = db.Product_Price.Where(p => p.ProductId == Id).Select(p => p.Picture).ToList();
            db.Product_Price.RemoveRange(db.Product_Price.Where(p => p.ProductId == Id).ToList());
            foreach(var item in picture_product_price)
            {
                string path = Server.MapPath("~/assets/images/products/" + item);
                if(System.IO.File.Exists(path))
                {
                    System.IO.File.Delete(path);
                }
            }
            db.Product_Category.RemoveRange(db.Product_Category.Where(p => p.ProductId == Id).ToList());
            var product = db.Products.Find(Id);
            string[] picture_product = product.Picture.Split(',');
            for(int i=0; i<picture_product.Length; i++)
            {
                string path = Server.MapPath("~/assets/images/products/" + picture_product[i]);
                if (System.IO.File.Exists(path))
                {
                    System.IO.File.Delete(path);
                }
                //Xoa hinh _big
                string path_big = path.Substring(0, path.LastIndexOf('.')) + "_big" + path.Substring(path.LastIndexOf("."));
                if (System.IO.File.Exists(path_big))
                {
                    System.IO.File.Delete(path_big);
                }
                //Xoa hinh _small
                string path_small = path.Substring(0, path.LastIndexOf('.')) + "_small" + path.Substring(path.LastIndexOf("."));
                if (System.IO.File.Exists(path_small))
                {
                    System.IO.File.Delete(path_small);
                }
            }
            db.Products.Remove(product);
            db.SaveChanges();
            return RedirectToAction("Index", "Product", new { area = "Admin" });
        }
    }
}