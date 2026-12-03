using System.ComponentModel.DataAnnotations;

namespace DSW1_T2_Grupo2.Dtos;

public class CourseRequest
{
    [Required]
    [StringLength(100)]
    public string Name { get; set; } = string.Empty;

    [Required]
    public int? Credit { get; set; }

    [StringLength(255)]
    public string? Description { get; set; }
}
