namespace BabyShop.Domain.Entities;

public class ChildProfile
{
    /// <summary>
    /// Primary Key
    /// </summary>
    public Guid Id { get; private set; }

    /// <summary>
    /// Created At
    /// </summary>
    public DateTimeOffset CreatedAt { get; private set; }

    /// <summary>
    /// Updated At
    /// </summary>
    public DateTimeOffset? UpdatedAt { get; private set; }

    /// <summary>
    /// User Id
    /// </summary>
    public Guid UserId { get; private set; }
    public User User { get; private set; } = null!;

    /// <summary>
    /// Nickname
    /// </summary>
    public string? Nickname { get; private set; }

    /// <summary>
    /// Due Date (before birth)
    /// </summary>
    public DateOnly? DueDate { get; private set; }

    /// <summary>
    /// Birth Date
    /// </summary>
    public DateOnly? BirthDate { get; private set; }

    private ChildProfile() { }

    private ChildProfile(Guid userId, string? nickname, DateOnly? dueDate, DateOnly? birthDate)
    {
        UserId = userId;
        Nickname = nickname;
        DueDate = dueDate;
        BirthDate = birthDate;
    }

    public static ChildProfile Create(Guid userId, string? nickname, DateOnly? dueDate, DateOnly? birthDate)
        => new ChildProfile(userId, nickname, dueDate, birthDate);
}
