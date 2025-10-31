using asp_login.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore.Update;
using Microsoft.AspNetCore.Http;
using Microsoft.VisualStudio.Web.CodeGenerators.Mvc.Templates.BlazorIdentity.Pages;

namespace asp_login.Controllers
{
    public class LoginController : Controller
    {
        private readonly MedSpaceReportContext context;
        public LoginController(MedSpaceReportContext context) 
        {
            this.context = context;
        }
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Login(UserDetail user)
        {
            var user_dt = context.UserDetails.Where(login => login.UserName == user.UserName && login.UserPassword == user.UserPassword).FirstOrDefault();
            if (user_dt != null) 
            {
                HttpContext.Session.SetString("userName", user_dt.UserName);
                ViewBag.Message = "Login Success";
                return RedirectToAction("Home");
            }
            else
            {
                ViewBag.Message = "Login Failed";
            }
                return View();
        }

        public IActionResult Home(string logout)
        {
            if (HttpContext.Session.GetString("userName") == null)
            {
                return RedirectToAction("Login");
            }
            else
            {
                ViewBag.uName = HttpContext.Session.GetString("userName");
                return View();
            }

           

            // return View();


        }

        public IActionResult logout()
        {
           
                HttpContext.Session.Remove("userName");
                return RedirectToAction("Login");
            

        }
    }
}
