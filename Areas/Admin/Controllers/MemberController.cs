using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Web;
using System.Web.Mvc;

namespace Molla.Areas.Admin.Controllers
{
    public class MemberController : BaseController
    {
        // GET: Admin/Member
        public ActionResult Index()
        {
            return View();
        }
        public ActionResult Login()
        {
            return View();
        }
        [HttpPost]
        public ActionResult CheckMember(FormCollection form)
        {
            string LoginName = form["LoginName"], Password = GetMD5Hash(form["Password"]);

            var item = db.Members.Where(m => m.LoginName == LoginName && m.Password == Password).FirstOrDefault();
            if(item == null)
            {
                return RedirectToAction("Login", "Member");
            }
            var RoleIdofMember = db.Credentials.Where(c => c.GroupId == item.GroupId).Select(c => c.RoleId).ToList();
            var RoleCodeList = db.Roles.Where(r=>RoleIdofMember.Contains(r.Id)).Select(r => r.Code).ToList();
            Session["Credential"] = RoleCodeList;
            Session["Member"] = item;
            return RedirectToAction("Index", "Home");
        }
        public ActionResult Logout()
        {
            Session["Member"] = null;
            return RedirectToAction("Login", "Member");
        }
        public string GetMD5Hash(string input)
        {
            using (MD5 md5Hash = MD5.Create())
            {
                // Convert the input string to a byte array and compute the hash. 
                byte[] data = md5Hash.ComputeHash(Encoding.UTF8.GetBytes(input));
                // Create a new Stringbuilder to collect the bytes 
                // and create a string. 
                StringBuilder sBuilder = new StringBuilder();
                // Loop through each byte of the hashed data
                // and format each one as a hexadecimal string. 
                for (int i = 0; i < (data.Length); i++)
                {
                    sBuilder.Append(data[i].ToString("x2"));
                }
                // Return the hexadecimal string.
                return sBuilder.ToString();
            }
        }
    }
}