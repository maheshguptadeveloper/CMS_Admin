using System.Collections.Generic;
using CMS_Admin.Models;

namespace CMS_Admin.DAL.Repositories
{
    public interface IProductDal
    {
        List<ProductListItemDto> GetAllProducts(string? searchText, int? categoryId, string? status);
        ProductDetailDto? GetProductById(long productId);
        long CreateProduct(CreateProductRequest request, string ipAddress, string createdBy);
        bool UpdateProduct(long productId, UpdateProductRequest request, string ipAddress, string updatedBy);
        bool DeleteProduct(long productId, string deletedBy);
        bool? ToggleProductStatus(long productId, string updatedBy);
    }
}
