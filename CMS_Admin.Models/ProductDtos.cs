using System;
using System.ComponentModel.DataAnnotations;

namespace CMS_Admin.Models
{
    public class ProductListItemDto
    {
        public long ProductId { get; set; }
        public long CompanyId { get; set; }
        public int? SiteId { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public string ProductCode { get; set; } = string.Empty;
        public int CategoryId { get; set; }
        public string? CategoryName { get; set; }
        public long? BusinessId { get; set; }
        public string? BusinessName { get; set; }
        public string? ShortDescription { get; set; }
        public string? Description { get; set; }
        public decimal Price { get; set; }
        public decimal? DiscountPrice { get; set; }
        public int StockQuantity { get; set; }
        public string Unit { get; set; } = "Piece";
        public string? ImageUrl { get; set; }
        public string Status { get; set; } = "Active";
        public bool IsFeatured { get; set; }
        public bool IsActive { get; set; }
        public DateTime DateCreated { get; set; }
        public DateTime? LastUpdated { get; set; }
        public string Id { get; set; } = string.Empty;
    }

    public class ProductDetailDto : ProductListItemDto
    {
        public string CreatedBy { get; set; } = string.Empty;
        public string? UpdatedBy { get; set; }
    }

    public class CreateProductRequest
    {
        [Required(ErrorMessage = "Product Name is required.")]
        [StringLength(200, MinimumLength = 2, ErrorMessage = "Product Name must be between 2 and 200 characters.")]
        public string ProductName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Product Code / SKU is required.")]
        [StringLength(60, MinimumLength = 2, ErrorMessage = "Product Code must be between 2 and 60 characters.")]
        public string ProductCode { get; set; } = string.Empty;

        [Required(ErrorMessage = "Category is required.")]
        public int CategoryId { get; set; }

        public string? CategoryName { get; set; }
        public long? BusinessId { get; set; }
        public string? BusinessName { get; set; }
        public string? ShortDescription { get; set; }
        public string? Description { get; set; }

        [Range(0, 10000000, ErrorMessage = "Price must be greater than or equal to 0.")]
        public decimal Price { get; set; } = 0.00m;

        [Range(0, 10000000, ErrorMessage = "Discount Price must be greater than or equal to 0.")]
        public decimal? DiscountPrice { get; set; }

        [Range(0, 1000000, ErrorMessage = "Stock Quantity must be greater than or equal to 0.")]
        public int StockQuantity { get; set; } = 0;

        [StringLength(50, ErrorMessage = "Unit cannot exceed 50 characters.")]
        public string Unit { get; set; } = "Piece";

        public string? ImageUrl { get; set; }
        public string Status { get; set; } = "Active";
        public bool IsFeatured { get; set; } = false;
    }

    public class UpdateProductRequest
    {
        [Required(ErrorMessage = "Product Name is required.")]
        [StringLength(200, MinimumLength = 2, ErrorMessage = "Product Name must be between 2 and 200 characters.")]
        public string ProductName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Product Code / SKU is required.")]
        [StringLength(60, MinimumLength = 2, ErrorMessage = "Product Code must be between 2 and 60 characters.")]
        public string ProductCode { get; set; } = string.Empty;

        [Required(ErrorMessage = "Category is required.")]
        public int CategoryId { get; set; }

        public string? CategoryName { get; set; }
        public long? BusinessId { get; set; }
        public string? BusinessName { get; set; }
        public string? ShortDescription { get; set; }
        public string? Description { get; set; }

        [Range(0, 10000000, ErrorMessage = "Price must be greater than or equal to 0.")]
        public decimal Price { get; set; } = 0.00m;

        [Range(0, 10000000, ErrorMessage = "Discount Price must be greater than or equal to 0.")]
        public decimal? DiscountPrice { get; set; }

        [Range(0, 1000000, ErrorMessage = "Stock Quantity must be greater than or equal to 0.")]
        public int StockQuantity { get; set; } = 0;

        [StringLength(50, ErrorMessage = "Unit cannot exceed 50 characters.")]
        public string Unit { get; set; } = "Piece";

        public string? ImageUrl { get; set; }
        public string Status { get; set; } = "Active";
        public bool IsFeatured { get; set; } = false;
    }
}
