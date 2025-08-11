using APIRESTful.Application.DTOs.Common;
using APIRESTful.Application.DTOs.Products;
using Microsoft.AspNetCore.JsonPatch;

namespace APIRESTful.Application.Interfaces
{
	public interface IProductService
	{
		Task<PagedResult<ProductDto>> GetPagedAsync(ProductQueryParams query);
		Task<ProductDto?> GetByIdAsync(Guid id);
		Task<ProductDto> CreateAsync(CreateProductDto dto);
		Task<bool> PatchAsync(Guid id, JsonPatchDocument<UpdateProductDto> patch);
		Task<bool> DeleteAsync(Guid id);
	}
}