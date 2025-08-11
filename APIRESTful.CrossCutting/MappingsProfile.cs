using APIRESTful.Application.DTOs.Auth;
using APIRESTful.Application.DTOs.Products;
using APIRESTful.Application.DTOs.Users;
using APIRESTful.Domain.Entities;
using AutoMapper;

namespace APIRESTful.CrossCutting
{
	public class MappingsProfile : Profile
	{
		public MappingsProfile()
		{
			CreateMap<User, UserDto>();
			CreateMap<CreateUserDto, User>()
				.ForMember(dest => dest.PasswordHash, opt => opt.Ignore());

			CreateMap<UpdateUserDto, User>()
				.ForMember(dest => dest.PasswordHash, opt => opt.Ignore());

			CreateMap<Product, ProductDto>();
			CreateMap<CreateProductDto, Product>();
			CreateMap<UpdateProductDto, Product>();
			CreateMap<RefreshToken, RefreshTokenDto>();
		}
	}
}