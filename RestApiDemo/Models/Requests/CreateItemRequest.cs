using System.ComponentModel.DataAnnotations;

namespace RestApiDemo.Models.Requests;

public class CreateItemRequest
{
    [Required]
    [StringLength(100, MinimumLength = 1)]
    public string Name { get; set; } = string.Empty;

    [StringLength(500)]
    public string Description { get; set; } = string.Empty;
}
