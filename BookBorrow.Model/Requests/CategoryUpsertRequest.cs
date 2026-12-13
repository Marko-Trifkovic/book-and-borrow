using System.ComponentModel.DataAnnotations;

namespace BookBorrow.Model.Requests;

public class CategoryUpsertRequest
{
    [Required(ErrorMessage = "Naziv kategorije je obavezan.")]
    [MaxLength(100, ErrorMessage = "Naziv kategorije može imati najviše 100 znakova.")]
    public string Name { get; set; } = null!;
}
