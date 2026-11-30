using System.Collections.Generic;
using CMS_Admin.Models;

namespace CMS_Admin.BAL.Services
{
    public interface IProductService
    {
        List<ProductListItemDto> GetAllProducts(string? searchText, int? categoryId, string? status);
        ProductDetailDto? GetProductById(long productId);
        (bool Success, string Message, long? NewProductId) CreateProduct(CreateProductRequest request, string ipAddress, string createdBy);
        (bool Success, string Message) UpdateProduct(long productId, UpdateProductRequest request, string ipAddress, string updatedBy);
        (bool Success, string Message) DeleteProduct(long productId, string deletedBy);
        (bool Success, string Message, bool? NewStatus) ToggleProductStatus(long productId, string updatedBy);
    }
}
