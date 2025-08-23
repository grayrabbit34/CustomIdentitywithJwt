using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using CustomIdentitywithJwt.Dtos;
using CustomIdentitywithJwt.Models;
using CustomIdentitywithJwt.Services;
using Microsoft.AspNetCore.Mvc;

// For more information on enabling MVC for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace CustomIdentitywithJwt.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductsController : ControllerBase
    {
        private readonly IProductService _productService;

        public ProductsController(IProductService productService)
        {
            _productService = productService;
        }

        public IActionResult Create(ProductAddRequest request)
        {
            var productDto = new ProductAddDto
            {
                Name = request.Name
            };

            _productService.AddProduct(productDto);

            return Ok();
        }


        
    }
}

