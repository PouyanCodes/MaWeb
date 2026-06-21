
using AutoMapper;
using MaWeb.Domain.Entities.Blog;
using MaWeb.Application.DTOs.Blog;
using MaWeb.Domain.Entities.Shop;
using MaWeb.Application.DTOs.Shop;
using MaWeb.Domain.Entities.Identity;
using MaWeb.Domain.Entities.Grouping;
using MaWeb.Application.DTOs.Grouping;
using MaWeb.Application.DTOs.Identity;

namespace MaWeb.Application.AutoMapper
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            #region Identity

            CreateMap<User, CreateUserDTO>().ReverseMap();
            CreateMap<User, EditUserDTO>().ReverseMap();
            CreateMap<User, UserDTO>().ReverseMap();

            CreateMap<Role, CreateRoleDTO>().ReverseMap();
            CreateMap<Role, EditRoleDTO>().ReverseMap();
            CreateMap<Role, RoleDTO>().ReverseMap();


            #endregion

            #region Grouping

            CreateMap<Category, CreateCategoryDTO>().ReverseMap();
            CreateMap<Category, EditCategoryDTO>().ReverseMap();
            CreateMap<Category, CategoryDTO>().ReverseMap();

            #endregion

            #region Blog

            CreateMap<Article, CreateArticleDTO>().ReverseMap();
            CreateMap<Article, EditArticleDTO>().ReverseMap();
            CreateMap<Article, ArticleDTO>().ReverseMap();

            #endregion

            #region Shop

            // Product

            CreateMap<Product, CreateProductDTO>().ReverseMap();
            CreateMap<Product, EditProductDTO>().ReverseMap();
            CreateMap<Product, ProductDTO>().ReverseMap();

            // Order

            CreateMap<Order, CreateOrderDTO>().ReverseMap();
            CreateMap<Order, EditOrderDTO>().ReverseMap();
            CreateMap<Order, OrderDTO>().ReverseMap();

            // Order detail

            CreateMap<OrderDetail, OrderDetailDTO>().ReverseMap();

            #endregion

        }
    }
}
