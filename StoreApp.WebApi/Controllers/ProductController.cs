using Microsoft.AspNetCore.Mvc;
using StoreApp.Application.CQRS.Categories.Query.Request;
using StoreApp.Application.CQRS.Products.Command.Request;
using StoreApp.Application.CQRS.Products.Query.Request;

namespace StoreApp.WebApi.Controllers;

[Route("api/[controller]")]
[ApiController]
public class ProductController : BaseController
{
    [HttpPost]
    public async Task<IActionResult> CreateProduct(CreateProductCommandRequest request)
    {
        return Ok(await Sender.Send(request));
    }
    [HttpGet]
    public async Task<IActionResult> GetAllProduct()
    {
        return Ok(await Sender.Send(new GetAllProductQueryRequest()));
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteProduct([FromRoute] int id)
    {
        var request = new DeleteProductCommandRequest { Id = id };
        var result = await Sender.Send(request);
        return Ok(result);
    }
    [HttpPatch]
    public async Task<IActionResult> UpdateProduct(UpdateProductCommandRequest request)
    {
        var result = await Sender.Send(request);
        return Ok(result);

    }
    [HttpGet("{id}")]
    public async Task<IActionResult> GetProductById([FromRoute] int id)
    {
        var result = await Sender.Send(new GetByIdProductQueryRequest { Id = id });
        return Ok(result);
    }
}