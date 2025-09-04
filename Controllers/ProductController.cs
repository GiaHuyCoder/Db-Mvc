using Db_Mvc.Models;
using Microsoft.AspNetCore.Mvc;
using System.Data.SqlClient;

namespace Db_Mvc.Controllers
{
    public class ProductController : Controller
    {
        private readonly string _sqlconnection;

        public ProductController(IConfiguration ic)
        {
            _sqlconnection = ic.GetConnectionString("DefaultConnection");
        }
        public IActionResult Index()
        {
            var baotai = new List<Product>();
            using (SqlConnection conn=new SqlConnection(_sqlconnection)) 
            {
                conn.Open();
                var cmd = new SqlCommand("SELECT * FROM Product",conn );
                var reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    baotai.Add(new Product
                    {
                        Id = (int)reader["Id"],
                        Name = (string)reader["Name"],
                        Price = (decimal)reader["Price"]
                    });


                }
                
            }
            return View(baotai);
        }
        
    }
}
