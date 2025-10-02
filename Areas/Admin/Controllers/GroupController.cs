using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Molla.Areas.Admin.Controllers
{
    public class GroupController : BaseController
    {
        // GET: Admin/Group
        public ActionResult Index()
        {
            var roles = db.Roles.OrderBy(r => r.GroupName).ToList();
            ViewBag.Roles = roles;
            return View();
        }
        public ActionResult getCredential(Guid groupId)
        {
            var items = db.Credentials.Where(c => c.GroupId == groupId).Select(c => c.RoleId).ToList();
            return new JsonResult() { Data = items, JsonRequestBehavior = JsonRequestBehavior.AllowGet };
        }
        public ActionResult getGroups()
        {
            var draw = Request.Form.GetValues("draw").FirstOrDefault();
            var start = Request.Form.GetValues("start").FirstOrDefault();
            var length = Request.Form.GetValues("length").FirstOrDefault();
            var searchValue = Request.Form.GetValues("search[value]").FirstOrDefault();
            int pageSize = length != null ? Convert.ToInt32(length) : 0;
            int skip = start != null ? Convert.ToInt32(start) : 0;
            int recordsTotal = 0;

            var items = db.Groups.ToList().Select(g => new
            {
                g.Id,
                g.Name,
                CountofMember = db.Members.Where(m=>m.GroupId == g.Id).Count()
            });
            if (!string.IsNullOrEmpty(searchValue))
            {
                items = items.Where(n => n.Name.ToLower().Contains(searchValue.ToLower())).ToList();
            }
            recordsTotal = items.Count();
            items = items.OrderByDescending(n => n.Name).Skip(skip).Take(pageSize).ToList();
            return Json(new { draw = draw, recordsFiltered = recordsTotal, recordsTotal = recordsTotal, data = items });
        }
        public ActionResult saveCredential(Guid groupId, Guid roleId)
        {
            var item = db.Credentials.Where(c => c.GroupId == groupId && c.RoleId == roleId).FirstOrDefault();
            if(item != null)
            {
                db.Credentials.Remove(item);
            }
            else
            {
                db.Credentials.Add(new Models.Credential()
                {
                    Id = Guid.NewGuid(),
                    GroupId = groupId,
                    RoleId = roleId
                });
            }
            db.SaveChanges();
            return new JsonResult() { Data = "", JsonRequestBehavior = JsonRequestBehavior.AllowGet };
        }
    }
}