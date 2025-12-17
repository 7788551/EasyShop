using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using EasyShop.Models;

namespace EasyShop.Controllers
{
    public class HomeController : Controller
    {
        private readonly string cs = ConfigurationManager.ConnectionStrings["Dbcs"].ConnectionString;
        public ActionResult Index()
        {
            List<Products> productList = new List<Products>();

            try
            {
                using (SqlConnection con = new SqlConnection(cs))
                {
                    string query = "SELECT * FROM tbl_Products";
                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        con.Open();
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                productList.Add(new Products
                                {
                                    ProductID = Convert.ToInt32(reader["ProductID"]),
                                    ProductName = reader["ProductName"].ToString(),
                                    ProductDescription = reader["ProductDescription"].ToString(),
                                    ActualPrice = Convert.ToDecimal(reader["ActualPrice"]),
                                    SellingPrice = Convert.ToDecimal(reader["SellingPrice"]),
                                    Stock = reader["Stock"].ToString(),
                                    CoverImgName = reader["CoverImg"].ToString(),
                                    SecongImgName = reader["SecongImg"].ToString(),
                                    ThirdImgName = reader["ThirdImg"].ToString(),
                                    FourthImgName = reader["FourthImg"].ToString(),
                                    Created_dt = Convert.ToDateTime(reader["Created_dt"])
                                });
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ViewBag.ErrorMessage = ex.Message;
            }

            return View(productList); // ✅ IMPORTANT
        }

        public ActionResult About() 
        {
            return View();
        }
        [HttpGet]
        public ActionResult OurProducts()
        {
            List<Products> productList = new List<Products>();
            try
            {
                string cs = ConfigurationManager.ConnectionStrings["Dbcs"].ConnectionString;
                using (SqlConnection con = new SqlConnection(cs))
                {
                    string selectQuery = "SELECT * FROM tbl_Products";
                    SqlCommand cmd = new SqlCommand(selectQuery, con);
                    con.Open();
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            productList.Add(new Products()
                            {
                                ProductID = Convert.ToInt32(reader["ProductID"]),
                                ProductName = reader["ProductName"].ToString(),
                                ProductDescription = reader["ProductDescription"].ToString(),
                                ActualPrice = Convert.ToDecimal(reader["ActualPrice"]),
                                SellingPrice = Convert.ToDecimal(reader["SellingPrice"]),
                                Stock = reader["Stock"].ToString(),
                                CoverImgName = reader["CoverImg"].ToString(),
                                SecongImgName = reader["SecongImg"].ToString(),
                                ThirdImgName = reader["ThirdImg"].ToString(),
                                FourthImgName = reader["FourthImg"].ToString(),
                                Created_dt = Convert.ToDateTime(reader["Created_dt"]),
                            });
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ViewBag.ErrorMessage = ex.Message;
            }
            return View(productList);
        }
        [HttpGet]
        public ActionResult Contact()
        {
            return View();
        }
        [HttpPost]
        public ActionResult Contact(ContactEnquiry enquiry)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(cs))
                {
                    string InsQuery = "INSERT INTO tbl_ContactEnquiry (Name, Email, Phone, Subject, Message, Created_dt) VALUES(@Name, @Email, @Phone, @Subject, @Message, @Created_dt)";
                    using (SqlCommand command = new SqlCommand(InsQuery, con))
                    {
                        command.Parameters.AddWithValue("@Name", enquiry.Name);
                        command.Parameters.AddWithValue("@Email", enquiry.Email);
                        command.Parameters.AddWithValue("@Phone", enquiry.Phone);
                        command.Parameters.AddWithValue("@Subject", enquiry.Subject);
                        command.Parameters.AddWithValue("@Message", enquiry.Message);
                        command.Parameters.AddWithValue("@Created_dt", DateTime.Now);
                        con.Open();
                        command.ExecuteNonQuery();
                        ViewBag.EnquirySuccMsg = "Form Submitted successfully";
                    }
                    //return RedirectToAction("Contact", "Home");
                }

            }
            catch (Exception ex)
            {
                ViewBag.ErrorMessage = "This error occur" + ex.Message;
            }
            return View(enquiry);
        }
    }
}