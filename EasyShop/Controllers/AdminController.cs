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
    public class AdminController : Controller
    {
        private readonly string cs = ConfigurationManager.ConnectionStrings["Dbcs"].ConnectionString;
        // GET: Admin
        public ActionResult Dashboard()
        {
            return View();
        }
        [HttpGet]
        public ActionResult AddProducts()
        {
            return View();
        }
        [HttpPost]
        public ActionResult AddProducts(Products products)
        {
            try
            {
                string fileName = products.CoverImgName;
                string fileName2 = products.SecongImgName;
                string fileName3 = products.ThirdImgName;
                string fileName4 = products.FourthImgName;
                if (products.CoverImg != null)
                {
                    fileName = Path.GetFileName(products.CoverImg.FileName);
                    string filePath = Path.Combine(Server.MapPath("/Content/Dashboard/assets/images/UploadProducts/"), fileName);
                    products.CoverImg.SaveAs(filePath);
                }
                if (products.SecongImg != null)
                {
                    fileName2 = Path.GetFileName(products.SecongImg.FileName);
                    string filePath2 = Path.Combine(Server.MapPath("/Content/Dashboard/assets/images/UploadProducts/"), fileName2);
                    products.SecongImg.SaveAs(filePath2);
                }
                if (products.ThirdImg != null)
                {
                    fileName3 = Path.GetFileName(products.ThirdImg.FileName);
                    string filePath3 = Path.Combine(Server.MapPath("/Content/Dashboard/assets/images/UploadProducts/"), fileName3);
                    products.ThirdImg.SaveAs(filePath3);
                }
                if (products.FourthImg != null)
                {
                    fileName4 = Path.GetFileName(products.FourthImg.FileName);
                    string filePath4 = Path.Combine(Server.MapPath("/Content/Dashboard/assets/images/UploadProducts/"), fileName4);
                    products.FourthImg.SaveAs(filePath4);
                }
                using (SqlConnection con = new SqlConnection(cs))
                {
                    string InsQuery = "INSERT INTO tbl_Products (ProductName, ProductDescription, ActualPrice, SellingPrice, Stock, CoverImg, SecongImg, ThirdImg, FourthImg, Created_dt) VALUES(@ProductName, @ProductDescription, @ActualPrice, @SellingPrice, @Stock, @CoverImg, @SecongImg, @ThirdImg, @FourthImg, @Created_dt)";
                    using (SqlCommand command = new SqlCommand(InsQuery, con))
                    {
                        command.Parameters.AddWithValue("@ProductName", products.ProductName);
                        command.Parameters.AddWithValue("@ProductDescription", products.ProductDescription);
                        command.Parameters.AddWithValue("@ActualPrice", products.ActualPrice);
                        command.Parameters.AddWithValue("@SellingPrice", products.SellingPrice);
                        command.Parameters.AddWithValue("@Stock", products.Stock);
                        command.Parameters.AddWithValue("@CoverImg", fileName);
                        command.Parameters.AddWithValue("@SecongImg", fileName2);
                        command.Parameters.AddWithValue("@ThirdImg", fileName3);
                        command.Parameters.AddWithValue("@FourthImg", fileName4);
                        command.Parameters.AddWithValue("@Created_dt", DateTime.Now);
                        con.Open();
                        command.ExecuteNonQuery();
                        
                        TempData["ProductSuccMsg"] = "Product Added Successfully";
                    }
                    return RedirectToAction("ProductLists", "Admin");
                }
                
            }
            catch (Exception ex)
            {
                ViewBag.ErrorMessage = "This error occur" + ex.Message;
            }
            return View();
        }
        public ActionResult ProductLists()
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
        [HttpPost]
        public ActionResult DeleteProducts(int ProductID)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(cs))
                {
                    string delQuery = "DELETE FROM tbl_Products WHERE ProductID = @ProductID";
                    using (SqlCommand cmd = new SqlCommand(delQuery, con))
                    {
                        cmd.Parameters.AddWithValue("@ProductID", ProductID);
                        con.Open();
                        cmd.ExecuteNonQuery();
                        //return RedirectToAction()
                        //TempData["DelProSuccMsg"] = "Your product has been deleted successfully";
                        ViewBag.DelProSuccMsg = "Your product has been deleted successfully";
                    }
                }
            }
            catch (Exception ex)
            {
                ViewBag.ErrorMessage = ex.Message;
            }
            return RedirectToAction("ProductLists", "Admin");
            //return View();
        }
        [HttpGet]
        public ActionResult EditPrpduct(int ProductID = 0)
        {
            Products editproducts = new Products();
            if (ProductID != 0)
            {
                using (SqlConnection con = new SqlConnection(cs))
                {
                    con.Open();
                    string seleQuery = "SELECT * FROM tbl_Products WHERE ProductID = @ProductID";
                    using (SqlCommand cmd = new SqlCommand(seleQuery, con))
                    {
                        cmd.Parameters.AddWithValue("@ProductID", ProductID);
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                editproducts.ProductID = Convert.ToInt32(reader["ProductID"]);
                                editproducts.ProductName = reader["ProductName"].ToString();
                                editproducts.ProductDescription = reader["ProductDescription"].ToString();
                                editproducts.ActualPrice = Convert.ToInt32(reader["ActualPrice"]);
                                editproducts.SellingPrice = Convert.ToInt32(reader["SellingPrice"]);
                                editproducts.Stock = reader["Stock"].ToString();
                                editproducts.CoverImgName = reader["CoverImg"].ToString();
                                editproducts.SecongImgName = reader["SecongImg"].ToString();
                                editproducts.ThirdImgName = reader["ThirdImg"].ToString();
                                editproducts.FourthImgName = reader["FourthImg"].ToString();
                            }
                        }
                    }
                }
            }

            return View(editproducts);
        }
        [HttpPost]
        public ActionResult EditPrpduct(Products products)
        {
            string fileName = products.CoverImgName;
            string fileName1 = products.SecongImgName; 
            string fileName2 = products.ThirdImgName; 
            string fileName3 = products.FourthImgName;

            if (products.CoverImg != null && products.CoverImg.ContentLength > 0)
            {
                fileName = Path.GetFileName(products.CoverImg.FileName);
                string filePath = Path.Combine(Server.MapPath("~/Content/Dashboard/assets/images/UploadProducts/"), fileName);
                products.CoverImg.SaveAs(filePath);
            }
            if (products.SecongImg != null && products.SecongImg.ContentLength > 0)
            {
                fileName1 = Path.GetFileName(products.SecongImg.FileName);
                string filePath1 = Path.Combine(Server.MapPath("~/Content/Dashboard/assets/images/UploadProducts/"), fileName);
                products.SecongImg.SaveAs(filePath1);
            }

            if (products.ThirdImg != null && products.ThirdImg.ContentLength > 0)
            {
                fileName2 = Path.GetFileName(products.ThirdImg.FileName);
                string filePath2 = Path.Combine(Server.MapPath("~/Content/Dashboard/assets/images/UploadProducts/"), fileName);
                products.ThirdImg.SaveAs(filePath2);
            }

            if (products.FourthImg != null && products.FourthImg.ContentLength > 0)
            {
                fileName3 = Path.GetFileName(products.FourthImg.FileName);
                string filePath3 = Path.Combine(Server.MapPath("~/Content/Dashboard/assets/images/UploadProducts/"), fileName);
                products.FourthImg.SaveAs(filePath3);
            }

            using (SqlConnection con = new SqlConnection(cs))
            {
                string UpdateQuery = "UPDATE tbl_Products SET ProductName = @ProductName, ProductDescription = @ProductDescription, ActualPrice = @ActualPrice, SellingPrice = @SellingPrice, Stock = @Stock, CoverImg = @CoverImg, SecongImg = @SecongImg, ThirdImg = @ThirdImg, FourthImg = @FourthImg WHERE ProductID = @ProductID";
                using (SqlCommand cmd = new SqlCommand(UpdateQuery, con))
                {
                    cmd.Parameters.AddWithValue("@ProductName", products.ProductName);
                    cmd.Parameters.AddWithValue("@ProductDescription", products.ProductDescription);
                    cmd.Parameters.AddWithValue("@ActualPrice", products.ActualPrice);
                    cmd.Parameters.AddWithValue("@SellingPrice", products.SellingPrice);
                    cmd.Parameters.AddWithValue("@Stock", products.Stock);
                    cmd.Parameters.AddWithValue("@CoverImg", fileName);
                    cmd.Parameters.AddWithValue("@SecongImg", fileName1);
                    cmd.Parameters.AddWithValue("@ThirdImg", fileName2);
                    cmd.Parameters.AddWithValue("@FourthImg", fileName3);
                    cmd.Parameters.AddWithValue("@ProductID", products.ProductID);
                    con.Open();
                    cmd.ExecuteNonQuery();
                }
            }

            return RedirectToAction("ProductLists", "Admin");
        }
    }
}