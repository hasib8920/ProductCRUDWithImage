using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

public class Product
{
    public int Id { get; set; }
    public int ProductCategoryId { get; set; }
    public string ProductName { get; set; }
    public string? Image { get; set; }

    public ProductCategory? ProductCategory { get; set; }
}

