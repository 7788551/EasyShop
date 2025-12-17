using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using EasyShop.Models;

namespace EasyShop.Controllers
{
    public class AccountController : Controller
    {
        private readonly string cs = ConfigurationManager.ConnectionStrings["Dbcs"].ConnectionString;
        // GET: Account
        public ActionResult Index()
        {
            return View();
        }
        [HttpGet]
        public ActionResult LogIn()
        {
            return View();
        }
        public ActionResult LogIn(User user)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(cs))
                {
                    string query = "SELECT * FROM tbl_Users WHERE UserEmail = @UserEmail AND Password = @Password AND RoleID = 1";
                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@UserEmail", user.UserEmail);
                        cmd.Parameters.AddWithValue("@Password", user.Password);
                        con.Open();
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                Session["UserID"] = Convert.ToInt32(reader["UserID"]);
                                Session["UserName"] = reader["UserName"].ToString();
                                Session["UserEmail"] = reader["UserEmail"].ToString();
                                return RedirectToAction("Dashboard", "Admin");
                            }
                            else
                            {
                                TempData["ErrMsg"] = "Invalid Credential";
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ViewBag.ErrMsg = ex.Message;
            }
            return View();
        }
        public ActionResult LogOut()
        {
            Session.Clear();
            return RedirectToAction("LogIn", "Account");
        }
    }
}