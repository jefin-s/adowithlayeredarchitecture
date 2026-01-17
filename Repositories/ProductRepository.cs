using adowithlayeredarchitecture.Models;
using adowithlayeredarchitecture.Repositories.Interfaces;
using Microsoft.Data.SqlClient;
using System.Data;

namespace adowithlayeredarchitecture.Repositories
{
    public class ProductRepository:IproductRepostry
    {
        public IConfiguration Configuration;
        public ProductRepository(IConfiguration configuration)
        {
            Configuration = configuration;
        }
      
        public List<Products> GetAllproducts()
        {
            string connectionString = Configuration.GetConnectionString("DefaultConnection");
            List<Products> products = new List<Products>();
            using (SqlConnection con=new SqlConnection(connectionString))
            {
                string query = "SELECT Id, Name, Price FROM Products";
                SqlDataAdapter adapter  = new SqlDataAdapter(query, con);
                DataTable dt = new DataTable();
                adapter.Fill(dt);

                foreach (DataRow row in dt.Rows)
                {
                    Products product = new Products
                    {
                        Id = Convert.ToInt32(row["Id"]),
                        Name = row["Name"].ToString(),
                        Price = Convert.ToDecimal(row["Price"])
                    };
                    products.Add(product);
                }
                return products;
            }
        }
    }
}
