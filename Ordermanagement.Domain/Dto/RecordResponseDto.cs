namespace BabyShop.Domain.Dto;

public class RecordResponseDto
{
    /// <summary>
    /// Represents Category Translations Responses
    /// </summary>
    /// <param name="CategoryTranslationId">Category Translation Id</param>
    /// <param name="CategoryId">Category Id</param>
    /// <param name="Language">Language</param>
    /// <param name="Name">Name</param>
    /// <param name="Description">Description</param>
    /// <param name="MetaTitle">Meta Title</param>
    /// <param name="MetaDescription">Meta Description</param>
    public record CategoryTanslationsResponseDto(Guid CategoryTranslationId, Guid CategoryId, string Language, string Name, string? Description, string? MetaTitle, string? MetaDescription);
}