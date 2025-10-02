using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Molla.Models;

namespace Molla.Controllers
{
    public class NewsController : Controller
    {
        MollaEntities db = new MollaEntities();

        public ActionResult RightMenu()
        {
            var categories = db.Categories.Where(c => c.ParentId.ToString() == "59874B57-3F98-491B-8C31-94AC6B00C248").Select(c => new List<string> { c.Id.ToString(), c.Name, db.News_Category.Where(n => n.CategoryId == c.Id).Count().ToString() }).ToList();
            ViewBag.Categories = categories;

            var news = db.News.OrderByDescending(n => n.CreatedDate).Take(4).ToList();
            ViewBag.News = news;

            return PartialView("RightMenu");
        }
        // GET: News
        public ActionResult Index(Guid? CategoryId, string ws = "", int Page = 1)
        {
            int itemPerPage = 6;           

            var items = db.News.ToList();
            if (CategoryId != null)
                items = items.Where(n => db.News_Category.Where(c => c.CategoryId == CategoryId).Select(c => c.NewsId).Contains(n.Id)).ToList();
            if (ws != "")
                items = items.Where(n => n.Title.Contains(ws)).ToList();
            int TotalPage = items.Count()/itemPerPage;
            if (TotalPage * itemPerPage < items.Count())
                TotalPage++;
            ViewBag.TotalPage = TotalPage;

            items = items.OrderByDescending(n => n.CreatedDate).Skip((Page - 1) * itemPerPage).Take(itemPerPage).ToList();

            var news = items.Select(i => new List<string>
            {
                i.Picture,
                db.Members.Find(i.CreatedBy).Name,
                i.CreatedDate.Value.ToString("dd-MM-yyyy"),
                db.Comments.Where(c=>c.NewsId == i.Id).Count().ToString(),
                i.Title,
                String.Join(", ", db.Categories.Where(b=>db.News_Category.Where(d => d.NewsId == i.Id).Select(d=>d.CategoryId).Contains(b.Id)).Select(b=>b.Name).ToArray()),
                i.Description,
                i.Id.ToString()
            }).ToList();
            ViewBag.News = news;


            return View();
        }
        public ActionResult Details(Guid Id)
        {
            var news = db.News.Where(i=>i.Id == Id).ToList().Select(i => new List<string>
            {
                i.Picture,
                db.Members.Find(i.CreatedBy.Value).Name,
                i.CreatedDate.Value.ToString("dd-MM-yyyy"),
                db.Comments.Where(c=>c.NewsId == i.Id).Count().ToString(),
                i.Title,
                String.Join(", ", db.Categories.Where(b=>db.News_Category.Where(d => d.NewsId == i.Id).Select(d=>d.CategoryId).Contains(b.Id)).Select(b=>b.Name).ToArray()),
                i.Description,
                i.Id.ToString(),
                i.Content
            }).ToList()[0];

            var idCats = db.News_Category.Where(n => n.NewsId == Id).Select(n => n.CategoryId).ToList();
            var relatedNews = db.News.Where(c => idCats.Contains(db.News_Category.Where(d => d.NewsId == c.Id).Select(d => d.CategoryId).FirstOrDefault())).OrderByDescending(c=>c.CreatedDate).ToList();
            var preNextNews = relatedNews.OrderByDescending(c => c.CreatedDate).ToList();
            int step = 0;
            for(; step < preNextNews.Count; step++)
            {
                if(preNextNews[step].Id == Id)
                {
                    break;
                }
            }
            News pre = null, next = null;
            if (relatedNews.Count > 0)
            {
                pre = preNextNews[0];
                next = preNextNews[preNextNews.Count - 1];
            }
            if (step - 1 > 0)
                pre = preNextNews[step - 1];
            if (step + 1 < preNextNews.Count - 1)
                next = preNextNews[step + 1];

            relatedNews = relatedNews.Where(c=>c.Id != Id).Take(4).ToList();
            ViewBag.RelatedNews = relatedNews;

            ViewBag.Pre = pre;
            ViewBag.Next = next;

            var commentList = db.Comments.Where(d => d.NewsId == Id).ToList();
            var comments = commentList.ToList().Select(d => new List<string>
            {
                d.Id.ToString(),
                d.Content,
                d.CreatedDate.Value.ToString("dd-MM-yyyy lúc hh:mm"),
                db.Members.Find(d.CreatedBy).Name,
                db.Members.Find(d.CreatedBy).Picture
            }).ToList();
            ViewBag.Comments = comments;
            return View(news);
        }
    }
}