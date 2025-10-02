using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Molla.Models;

namespace Molla.Areas.Admin.Controllers
{
    public class BaseController : Controller
    {
        public MollaEntities db = new MollaEntities();
        public Member member;
        protected override void OnActionExecuting(ActionExecutingContext filterContext)
        {
            if(Session["Member"] == null && filterContext.RouteData.Values["controller"].ToString() != "Member")
            {
                filterContext.Result = new RedirectResult("/Admin/Member/Login");
            }
            else
            {
                member = (Member)Session["Member"];
            }
            base.OnActionExecuting(filterContext);
        }
    }
}