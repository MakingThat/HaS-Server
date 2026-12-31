public sealed class User
{
    public Guid Id { get; set;}
    public string DisplayName { get; set; } = "";
    public string? PhotoUrl { get; set; }
    public DateTimeOffset CreateAt {get; set;}
    public ICollection<ExternalLogin> ExternalLogins { get; set; } = [];
}


public sealed class ExternalLogin
{
    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    public string Provider { get; set; } = "";
    public string ProviderSubject { get; set; } = "";
    public User User { get; set; } = null!;
}

public sealed class Lobby
{
    public Guid Id {get; set;}
    public Guid CreatorId {get; set;}
    public DateTimeOffset CreatedAt {get; set;}

    public User Creator {get; set;} = null!;
    public ICollection<LobbyPlayer> Players {get; set;} = [];
}

public sealed class LobbyPlayer
{
    public Guid Id {get; set;}
    public Guid LobbyId {get; set;}
    public Guid UserId {get; set;}
    
    public Lobby Lobby {get; set;} = null!;
    public User User {get; set;} = null!;

}
