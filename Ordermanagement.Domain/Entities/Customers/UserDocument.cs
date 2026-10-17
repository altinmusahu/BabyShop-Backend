using BabyShop.Domain.Enums;

namespace BabyShop.Domain.Entities;

/// <summary>
/// Metadata of a file a user uploaded; the file itself lives in blob storage
/// </summary>
public class UserDocument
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
    /// Type
    /// </summary>
    public UserDocumentType Type { get; private set; }

    /// <summary>
    /// File Name
    /// </summary>
    public string FileName { get; private set; } = null!;

    /// <summary>
    /// Content Type
    /// </summary>
    public string ContentType { get; private set; } = null!;

    /// <summary>
    /// Size Bytes
    /// </summary>
    public long SizeBytes { get; private set; }

    /// <summary>
    /// Storage Key (path of the file in blob storage)
    /// </summary>
    public string StorageKey { get; private set; } = null!;

    /// <summary>
    /// Status
    /// </summary>
    public UserDocumentStatus Status { get; private set; }

    /// <summary>
    /// Reviewed By User Id
    /// </summary>
    public Guid? ReviewedByUserId { get; private set; }

    /// <summary>
    /// Reviewed At
    /// </summary>
    public DateTimeOffset? ReviewedAt { get; private set; }

    /// <summary>
    /// Rejection Reason
    /// </summary>
    public string? RejectionReason { get; private set; }

    /// <summary>
    /// Delete After (retention limit for the file)
    /// </summary>
    public DateTimeOffset? DeleteAfter { get; private set; }

    private UserDocument() { }

    private UserDocument(Guid userId, UserDocumentType type, string fileName, string contentType, long sizeBytes, string storageKey, DateTimeOffset? deleteAfter)
    {
        UserId = userId;
        Type = type;
        FileName = fileName;
        ContentType = contentType;
        SizeBytes = sizeBytes;
        StorageKey = storageKey;
        DeleteAfter = deleteAfter;
        Status = UserDocumentStatus.Pending;
    }

    public static UserDocument Create(Guid userId, UserDocumentType type, string fileName, string contentType, long sizeBytes, string storageKey, DateTimeOffset? deleteAfter)
        => new UserDocument(userId, type, fileName, contentType, sizeBytes, storageKey, deleteAfter);
}
