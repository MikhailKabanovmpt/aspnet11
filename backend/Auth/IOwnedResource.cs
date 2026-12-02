namespace OnlineStoreApi.Auth;

/// <summary>Ресурс, у которого есть владелец (пользователь).</summary>
public interface IOwnedResource
{
    int OwnerId { get; }
}

/// <summary>Простой ресурс-обёртка: «этот объект принадлежит пользователю OwnerId».</summary>
public sealed record ResourceOwner(int OwnerId) : IOwnedResource;
