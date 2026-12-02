using OnlineStoreApi.Common;

namespace OnlineStoreApi.Models;

public class User : IEntity
{
    public int Id { get; set; }
    public string Login { get; set; } = null!;
    public string PasswordHash { get; set; } = null!;
    public int RoleId { get; set; }
    public DateTime CreatedAt { get; set; }

    /// <summary>Флаг активности: неактивный пользователь не может войти, а его токены перестают приниматься.</summary>
    public bool IsActive { get; set; } = true;

    public Role Role { get; set; } = null!;
    public Cart? Cart { get; set; }
    public List<Order> Orders { get; set; } = new();
    public List<Reservation> Reservations { get; set; } = new();
}
