namespace adowithlayeredarchitecture.Controllers
{
    using adowithlayeredarchitecture.Services.Interfaces;
    using Microsoft.AspNetCore.Mvc;
    [ApiController]
    [Route("api/[controller]")]
    public class ProductContoller: ControllerBase
    {
        private readonly IproductService _pservice;
        public ProductContoller(IproductService service)
        {
            _pservice = service;
        }
        [HttpGet]
        public IActionResult GetAllProducts()
        {
            var products = _pservice.GetAllproduct();
            return Ok(products);
        }
    }
}
