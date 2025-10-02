using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Helpers;
using System.Web.Mvc;

namespace Molla.Areas.Admin.Controllers
{
    public class NewsController : BaseController
    {
        // GET: Admin/News
        [HasCredential(RoleCode = "view-news-list")]
        public ActionResult Index()
        {
            return View();
        }
        
        public ActionResult getNews()
        {
            var draw = Request.Form.GetValues("draw").FirstOrDefault();
            var start = Request.Form.GetValues("start").FirstOrDefault();
            var length = Request.Form.GetValues("length").FirstOrDefault();
            var searchValue = Request.Form.GetValues("search[value]").FirstOrDefault();
            int pageSize = length != null ? Convert.ToInt32(length) : 0;
            int skip = start != null ? Convert.ToInt32(start) : 0;
            int recordsTotal = 0;
            var items = db.News.ToList().Select(n => new 
            {
                n.Id,
                n.Title,
                n.CreatedDate,
                MemberName = db.Members.Find(n.CreatedBy).Name
            });
            if (!string.IsNullOrEmpty(searchValue))
            {
                items = items.Where(n => n.Title.Contains(searchValue)).ToList();
            }
            recordsTotal = items.Count();
            items = items.OrderByDescending(n => n.CreatedDate).Skip(skip).Take(pageSize).ToList();
            return Json(new { draw = draw, recordsFiltered = recordsTotal, recordsTotal = recordsTotal, data = items });
        }
        [HasCredential(RoleCode = "add-edit-news")]
        public ActionResult Edit(Guid? Id)
        {
            Molla.Models.News item = new Models.News();
            if(Id != null)
            {
                item = db.News.Find(Id);
            }
            return View(item);
        }
        [HttpPost]
        [ValidateInput(false)]
        public ActionResult Save(FormCollection form)
        {
            try
            {
                Guid Id = Guid.Parse(form["Id"]);
                Molla.Models.News item;
                if (Id == Guid.Empty)//Them
                {
                    item = new Models.News();
                    item.Id = Guid.NewGuid();
                    item.CreatedDate = DateTime.Now;
                    item.CreatedBy = member.Id;
                    db.News.Add(item);
                }
                else
                {
                    item = db.News.Find(Id);
                }
                item.Title = form["Title"];
                item.Description = form["Description"];
                HttpPostedFileBase file = Request.Files[0];
                if (file != null && file.ContentLength > 0)
                {
                    item.Picture = file.FileName.Substring(file.FileName.LastIndexOf(@"/") + 1);
                    file.SaveAs(Server.MapPath("~/assets/images/news/" + item.Picture));
                }
                item.Content = form["Content"];
                db.SaveChanges();
            }
            catch { }
            return RedirectToAction("Index", "News", new { area = "Admin" });
        }
        [HasCredential(RoleCode = "remove-news")]
        public ActionResult Remove(Guid Id)
        {
            try
            {
                var item = db.News.Find(Id);
                db.News.Remove(item);
                db.SaveChanges();
            }
            catch { }
            return RedirectToAction("Index", "News", new { area = "Admin" });
        }
    }
}