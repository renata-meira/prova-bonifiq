using Microsoft.AspNetCore.Mvc;
using ProvaPub.Models;

[ApiController]
[Route("[controller]")]
public class Parte2Controller : ControllerBase
{
    private readonly ProductService _productService;
    private readonly CustomerService _customerService;

    public Parte2Controller(ProductService productService, CustomerService customerService)
    {
        _productService = productService;
        _customerService = customerService;
    }

    [HttpGet("products")]
    public PagedResult<Product> ListProducts(int page)
    {
        return _productService.ListProducts(page);
    }

    [HttpGet("customers")]
    public PagedResult<Customer> ListCustomers(int page)
    {
        return _customerService.ListCustomers(page);
    }
}
