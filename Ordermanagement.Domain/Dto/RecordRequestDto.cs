namespace BabyShop.Domain.Dto;

public class RecordRequestDto
{
    /// <summary>
    /// Represents Creation of Category Translations Request Dto
    /// </summary>
    /// <param name="Language">Language</param>
    /// <param name="Name">Name</param>
    /// <param name="Description">Description</param>
    /// <param name="MetaTitle">Meta Title</param>
    /// <param name="MetaDescription">Meta Description</param>
    public record CreateCategoryTranslationsRequestDto(string Language, string Name, string? Description, string? MetaTitle, string? MetaDescription);

    /// <summary>
    /// Represents Edition of Category Translations Req Dto.
    /// </summary>
    /// <param name="CategoryId">Category Id</param>
    /// <param name="CategoryTranslationId">Category Translation Id</param>
    /// <param name="Name">Name</param>
    /// <param name="MetaTitle">Meta Title</param>
    /// <param name="MetaDescription">Meta Description</param>
    public record EditCategoryTranslationsRequestDto(Guid CategoryId, Guid CategoryTranslationId, string Name, string? MetaTitle, string? MetaDescription);
}
