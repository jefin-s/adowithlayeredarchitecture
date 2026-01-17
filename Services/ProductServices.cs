using adowithlayeredarchitecture.Models;
using adowithlayeredarchitecture.Repositories.Interfaces;
using adowithlayeredarchitecture.Services.Interfaces;

namespace adowithlayeredarchitecture.Services
{
    public class ProductServices:IproductService
    {
        public IproductRepostry _productRepostry;
        public ProductServices(IproductRepostry productRepostry)
        {
            _productRepostry = productRepostry;
        }
        public List<Products> GetAllproduct()
        {
            return _productRepostry.GetAllproducts();
        }
    }
}
