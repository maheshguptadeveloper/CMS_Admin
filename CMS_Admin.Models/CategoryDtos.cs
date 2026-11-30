using System;
using System.ComponentModel.DataAnnotations;

namespace CMS_Admin.Models
{
    public class CategoryListItemDto
    {
        public int CategoryId { get; set; }
        public long CompanyId { get; set; }
        public int? SiteId { get; set; }
        public string CategoryName { get; set; } = string.Empty;
        public string CategoryCode { get; set; } = string.Empty;
        public string ModuleType { get; set; } = "General";
        public int? ParentCategoryId { get; set; }
        public string? Description { get; set; }
        public string? Icon { get; set; }
        public string? ImageUrl { get; set; }
        public int DisplayOrder { get; set; }
        public string Status { get; set; } = "Active";
        public bool IsActive { get; set; }
        public DateTime DateCreated { get; set; }
        public DateTime? LastUpdated { get; set; }
        public string Id { get; set; } = string.Empty;
    }

    public class CategoryDetailDto : CategoryListItemDto
    {
        public string CreatedBy { get; set; } = string.Empty;
        public string? UpdatedBy { get; set; }
    }

    public class CreateCategoryRequest
    {
        [Required(ErrorMessage = "Category Name is required.")]
        [StringLength(120, MinimumLength = 2, ErrorMessage = "Category Name must be between 2 and 120 characters.")]
        public string CategoryName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Category Code is required.")]
        [StringLength(60, MinimumLength = 2, ErrorMessage = "Category Code must be between 2 and 60 characters.")]
        public string CategoryCode { get; set; } = string.Empty;

        public string ModuleType { get; set; } = "General";
        public int? ParentCategoryId { get; set; }
        public string? Description { get; set; }
        public string? Icon { get; set; }
        public string? ImageUrl { get; set; }
        public int DisplayOrder { get; set; }
        public string Status { get; set; } = "Active";
    }

    public class UpdateCategoryRequest
    {
        [Required(ErrorMessage = "Category Name is required.")]
        [StringLength(120, MinimumLength = 2, ErrorMessage = "Category Name must be between 2 and 120 characters.")]
        public string CategoryName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Category Code is required.")]
        [StringLength(60, MinimumLength = 2, ErrorMessage = "Category Code must be between 2 and 60 characters.")]
        public string CategoryCode { get; set; } = string.Empty;

        public string ModuleType { get; set; } = "General";
        public int? ParentCategoryId { get; set; }
        public string? Description { get; set; }
        public string? Icon { get; set; }
        public string? ImageUrl { get; set; }
        public int DisplayOrder { get; set; }
        public string Status { get; set; } = "Active";
    }
}
