using AutoMapper;
using BlazorAssemblyExample.Domain.Entities;
using BlazorAssemblyExample.Shared.DTOs;

namespace BlazorAssemblyExample.Application.Mappings;

/// <summary>
/// Perfil de mapeamento AutoMapper entre entidades de domínio e DTOs.
/// </summary>
public class ApplicationMappingProfile : Profile
{
    public ApplicationMappingProfile()
    {
        // Categoria
        CreateMap<Categoria, CategoriaDto>().ReverseMap();

        // Produto
        CreateMap<Produto, ProdutoDto>()
            .ForMember(dest => dest.CategoriaNome, opt => opt.MapFrom(src => src.Categoria != null ? src.Categoria.Nome : null));
    }
}
