using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OnlineStoreApi.Auth;
using OnlineStoreApi.Dtos;
using OnlineStoreApi.Services;

namespace OnlineStoreApi.Controllers;

/// <summary>Позиции заказов обслуживает администратор; пользователь видит свои позиции внутри OrderDto.Items.</summary>
[ApiController]
[Route("api/order-items")]
[Authorize(Policy = AuthPolicies.AdminOnly)]
public class OrderItemsController : CrudController<OrderItemDto, CreateOrderItemDto, UpdateOrderItemDto, PatchOrderItemDto>
{
    public OrderItemsController(IOrderItemService service) : base(service)
    {
    }
}
