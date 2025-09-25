using System.ComponentModel.DataAnnotations;

public class ProductCategory
{
    public int Id { get; set; }

    [Required]
    public string ProductCategoryName { get; set; }
}
