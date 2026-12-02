using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OnlineStoreApi.Auth;
using OnlineStoreApi.Dtos;
using OnlineStoreApi.Services;

namespace OnlineStoreApi.Controllers;

/// <summary>
/// Список, создание и удаление — только Admin (role-based).
/// Просмотр и изменение конкретного пользователя — владелец профиля или Admin (resource-based).
/// </summary>
[ApiController]
[Route("api/users")]
[Authorize]
public class UsersController : CrudController<UserDto, CreateUserDto, UpdateUserDto, PatchUserDto>
{
    private readonly IUserService _users;

    public UsersController(IUserService service) : base(service)
    {
        _users = service;
    }

    // Владелец профиля — сам пользователь.
    protected override Task<int?> OwnerOfAsync(UserDto dto) => Task.FromResult<int?>(dto.Id);

    [Authorize(Policy = AuthPolicies.AdminOnly)]
    public override Task<ActionResult<List<UserDto>>> GetAll([FromQuery] int page = 1, [FromQuery] int pageSize = 10)
        => base.GetAll(page, pageSize);

    [Authorize(Policy = AuthPolicies.AdminOnly)]
    public override Task<ActionResult<UserDto>> Create(CreateUserDto dto)
        => base.Create(dto);

    [Authorize(Policy = AuthPolicies.AdminOnly)]
    public override Task<IActionResult> Delete(int id)
        => base.Delete(id);

    public override async Task<IActionResult> Update(int id, UpdateUserDto dto)
    {
        // Обычный пользователь не может сам себе сменить роль.
        if (await IsPrivilegeChangeByNonAdminAsync(id, dto.RoleId, null))
        {
            return Forbid();
        }

        return await base.Update(id, dto);
    }

    public override async Task<IActionResult> Patch(int id, PatchUserDto dto)
    {
        // Ни роль, ни флаг активности обычный пользователь менять не может (иначе — повышение привилегий).
        if (await IsPrivilegeChangeByNonAdminAsync(id, dto.RoleId, dto.IsActive))
        {
            return Forbid();
        }

        return await base.Patch(id, dto);
    }

    private async Task<bool> IsPrivilegeChangeByNonAdminAsync(int id, int? newRoleId, bool? newIsActive)
    {
        if (User.IsInRole(AppRoles.Admin))
        {
            return false;
        }

        if (newIsActive != null)
        {
            return true;
        }

        if (newRoleId == null)
        {
            return false;
        }

        var current = await _users.GetByIdAsync(id);
        return current.IsSuccess && current.Value!.RoleId != newRoleId.Value;
    }
}
