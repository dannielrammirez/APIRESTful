using APIRESTful.Application.DTOs.Products;
using APIRESTful.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.JsonPatch;
using Microsoft.AspNetCore.Mvc;

namespace APIRESTful.API.Controllers.v1
{
	[ApiController]
	[ApiVersion("1.0")]
	[Route("api/v{version:apiVersion}/[controller]")]
	public class ProductsController : ControllerBase
	{
		private readonly IProductService _productService;

		public ProductsController(IProductService productService)
		{
			_productService = productService;
		}

		[HttpGet]
		public async Task<IActionResult> Get([FromQuery] ProductQueryParams query)
		{
			var paged = await _productService.GetPagedAsync(query);
			// Ejemplo: añadir cabeceras de paginación
			Response.Headers.Add("X-Total-Count", paged.Total.ToString());
			return Ok(paged.Items);
		}

		[HttpGet("{id:guid}")]
		public async Task<IActionResult> GetById(Guid id)
		{
			var product = await _productService.GetByIdAsync(id);
			if (product == null) return NotFound();

			// Ejemplo de ETag
			if (!string.IsNullOrEmpty(product.ETag))
			{
				Response.Headers["ETag"] = product.ETag;
				if (Request.Headers.TryGetValue("If-None-Match", out var clientTag) && clientTag == product.ETag)
				{
					return StatusCode(StatusCodes.Status304NotModified);
				}
			}

			return Ok(product);
		}

		[HttpPost]
		[Authorize(Roles = "Admin")]
		public async Task<IActionResult> Create([FromBody] CreateProductDto dto)
		{
			var created = await _productService.CreateAsync(dto);
			return CreatedAtAction(nameof(GetById), new { id = created.Id, version = HttpContext.GetRequestedApiVersion()?.ToString() ?? "1.0" }, created);
		}

		[HttpPatch("{id:guid}")]
		[Authorize(Roles = "Admin")]
		public async Task<IActionResult> Patch(Guid id, [FromBody] JsonPatchDocument<UpdateProductDto> patch)
		{
			var result = await _productService.PatchAsync(id, patch);
			if (!result) return NotFound();
			return NoContent();
		}

		[HttpDelete("{id:guid}")]
		[Authorize(Roles = "Admin")]
		public async Task<IActionResult> Delete(Guid id)
		{
			var removed = await _productService.DeleteAsync(id);
			if (!removed) return NotFound();
			return NoContent();
		}
	}
}