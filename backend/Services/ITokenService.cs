using OnlineStoreApi.Models;

namespace OnlineStoreApi.Services;

public interface ITokenService
{
    /// <summary>Создаёт подписанный JWT access-токен. У user должна быть загружена Role.</summary>
    (string Token, DateTime ExpiresAt) CreateAccessToken(User user);
}
