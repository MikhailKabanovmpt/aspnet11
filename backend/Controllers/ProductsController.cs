using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OnlineStoreApi.Auth;
using OnlineStoreApi.Dtos;
using OnlineStoreApi.Services;

namespace OnlineStoreApi.Controllers;

/// <summary>Чтение — всем, изменение — только Admin.</summary>
[ApiController]
[Route("api/products")]
[Authorize(Policy = AuthPolicies.AdminOnly)]
public class ProductsController : CrudController<ProductDto, CreateProductDto, UpdateProductDto, PatchProductDto>
{
    public ProductsController(IProductService service) : base(service)
    {
    }

    [AllowAnonymous]
    public override Task<ActionResult<List<ProductDto>>> GetAll([FromQuery] int page = 1, [FromQuery] int pageSize = 10)
        => base.GetAll(page, pageSize);

    [AllowAnonymous]
    public override Task<ActionResult<ProductDto>> GetById(int id)
        => base.GetById(id);
}
