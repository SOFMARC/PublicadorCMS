using AutoMapper;
using Cabesp.Publicador.Domain.Entities;
using Cabesp.Publicador.Application.DTOs;

namespace Cabesp.Publicador.Application.Mappings
{
    public class DomainToDtoMappingProfile : Profile
    {
        public DomainToDtoMappingProfile()
        {
            // Mapeamentos existentes
            CreateMap<Usuario, UsuarioDto>().ReverseMap();
            CreateMap<Usuario, CreateUsuarioDto>().ReverseMap();
            CreateMap<Usuario, UpdateUsuarioDto>().ReverseMap();

            CreateMap<ParametroSistema, ParametroSistemaDto>().ReverseMap();
            CreateMap<Pedido, PedidoDto>().ReverseMap();
            CreateMap<Recibo, ReciboDto>().ReverseMap();
            CreateMap<Sessao, SessaoDto>().ReverseMap();

            // Novos mapeamentos para sistema de publicação
            CreateMap<TipoPublicacao, TipoPublicacaoDto>().ReverseMap();
            CreateMap<TipoPublicacao, CreateTipoPublicacaoDto>().ReverseMap();
            CreateMap<TipoPublicacao, UpdateTipoPublicacaoDto>().ReverseMap();

            CreateMap<StatusPublicacao, StatusPublicacaoDto>().ReverseMap();
            CreateMap<StatusPublicacao, CreateStatusPublicacaoDto>().ReverseMap();
            CreateMap<StatusPublicacao, UpdateStatusPublicacaoDto>().ReverseMap();

            CreateMap<Publicacao, PublicacaoDto>()
                .ForMember(dest => dest.TipoPublicacaoNome, opt => opt.MapFrom(src => src.TipoPublicacao.Nome))
                .ForMember(dest => dest.StatusPublicacaoNome, opt => opt.MapFrom(src => src.StatusPublicacao.Nome))
                .ForMember(dest => dest.CriadoPorNome, opt => opt.MapFrom(src => src.CriadoPor.Nome))
                .ForMember(dest => dest.ModificadoPorNome, opt => opt.MapFrom(src => src.ModificadoPor != null ? src.ModificadoPor.Nome : null));

            CreateMap<Publicacao, PublicacaoListDto>()
                .ForMember(dest => dest.TipoPublicacaoNome, opt => opt.MapFrom(src => src.TipoPublicacao.Nome))
                .ForMember(dest => dest.StatusPublicacaoNome, opt => opt.MapFrom(src => src.StatusPublicacao.Nome))
                .ForMember(dest => dest.CriadoPorNome, opt => opt.MapFrom(src => src.CriadoPor.Nome));

            CreateMap<CreatePublicacaoDto, Publicacao>()
                .ForMember(dest => dest.PublicacaoId, opt => opt.Ignore())
                .ForMember(dest => dest.DataCriacao, opt => opt.Ignore())
                .ForMember(dest => dest.StatusPublicacaoId, opt => opt.Ignore())
                .ForMember(dest => dest.CriadoPorUsuarioId, opt => opt.Ignore());

            CreateMap<UpdatePublicacaoDto, Publicacao>()
                .ForMember(dest => dest.DataCriacao, opt => opt.Ignore())
                .ForMember(dest => dest.CriadoPorUsuarioId, opt => opt.Ignore())
                .ForMember(dest => dest.DataModificacao, opt => opt.Ignore());

            CreateMap<Banner, BannerDto>()
                .ForMember(dest => dest.CriadoPorNome, opt => opt.MapFrom(src => src.CriadoPor.Nome))
                .ForMember(dest => dest.ModificadoPorNome, opt => opt.MapFrom(src => src.ModificadoPor != null ? src.ModificadoPor.Nome : null))
                .ForMember(dest => dest.TotalClicks, opt => opt.MapFrom(src => src.ClicksLinks.Count));

            CreateMap<Banner, BannerListDto>()
                .ForMember(dest => dest.CriadoPorNome, opt => opt.MapFrom(src => src.CriadoPor.Nome))
                .ForMember(dest => dest.EstaAtivo, opt => opt.MapFrom(src => src.EstaAtivo()))
                .ForMember(dest => dest.ImagemPrincipal, opt => opt.MapFrom(src => src.Imagens.FirstOrDefault() != null ? src.Imagens.FirstOrDefault().CaminhoArquivo : null))
                .ForMember(dest => dest.TotalClicks, opt => opt.MapFrom(src => src.ClicksLinks.Count));

            CreateMap<Banner, BannerPublicoDto>()
                .ForMember(dest => dest.ImagemUrl, opt => opt.MapFrom(src => src.Imagens.FirstOrDefault() != null ? src.Imagens.FirstOrDefault().CaminhoArquivo : null))
                .ForMember(dest => dest.ImagemAlt, opt => opt.MapFrom(src => src.Imagens.FirstOrDefault() != null ? src.Imagens.FirstOrDefault().AltText : null));

            CreateMap<CreateBannerDto, Banner>()
                .ForMember(dest => dest.BannerId, opt => opt.Ignore())
                .ForMember(dest => dest.DataCriacao, opt => opt.Ignore())
                .ForMember(dest => dest.CriadoPorUsuarioId, opt => opt.Ignore())
                .ForMember(dest => dest.Ativo, opt => opt.MapFrom(src => true));

            CreateMap<UpdateBannerDto, Banner>()
                .ForMember(dest => dest.DataCriacao, opt => opt.Ignore())
                .ForMember(dest => dest.CriadoPorUsuarioId, opt => opt.Ignore())
                .ForMember(dest => dest.DataModificacao, opt => opt.Ignore());

            CreateMap<Imagem, ImagemDto>()
                .ForMember(dest => dest.UploadPorNome, opt => opt.MapFrom(src => src.UploadPor.Nome))
                .ForMember(dest => dest.UrlCompleta, opt => opt.Ignore())
                .ForMember(dest => dest.TamanhoFormatado, opt => opt.Ignore());

            CreateMap<CreateImagemDto, Imagem>()
                .ForMember(dest => dest.ImagemId, opt => opt.Ignore())
                .ForMember(dest => dest.DataUpload, opt => opt.Ignore())
                .ForMember(dest => dest.UploadPorUsuarioId, opt => opt.Ignore());

            CreateMap<EmailEnviado, EmailEnviadoDto>()
                .ForMember(dest => dest.PublicacaoTitulo, opt => opt.MapFrom(src => src.Publicacao != null ? src.Publicacao.Titulo : null))
                .ForMember(dest => dest.EnviadoPorNome, opt => opt.MapFrom(src => src.EnviadoPor.Nome))
                .ForMember(dest => dest.DestinatariosList, opt => opt.Ignore())
                .ForMember(dest => dest.CCList, opt => opt.Ignore())
                .ForMember(dest => dest.StatusEnvio, opt => opt.Ignore());

            CreateMap<EmailEnviado, EmailEnviadoListDto>()
                .ForMember(dest => dest.PublicacaoTitulo, opt => opt.MapFrom(src => src.Publicacao != null ? src.Publicacao.Titulo : null))
                .ForMember(dest => dest.EnviadoPorNome, opt => opt.MapFrom(src => src.EnviadoPor.Nome))
                .ForMember(dest => dest.StatusEnvio, opt => opt.Ignore());

            CreateMap<CreateEmailEnviadoDto, EmailEnviado>()
                .ForMember(dest => dest.EmailEnviadoId, opt => opt.Ignore())
                .ForMember(dest => dest.DataCriacao, opt => opt.Ignore())
                .ForMember(dest => dest.EnviadoPorUsuarioId, opt => opt.Ignore())
                .ForMember(dest => dest.Enviado, opt => opt.MapFrom(src => false))
                .ForMember(dest => dest.TentativasEnvio, opt => opt.MapFrom(src => 0));

            CreateMap<AcessoPublicacao, AcessoPublicacaoDto>()
                .ForMember(dest => dest.PublicacaoTitulo, opt => opt.MapFrom(src => src.Publicacao.Titulo));

            CreateMap<ClickLink, ClickLinkDto>()
                .ForMember(dest => dest.PublicacaoTitulo, opt => opt.MapFrom(src => src.Publicacao != null ? src.Publicacao.Titulo : null))
                .ForMember(dest => dest.BannerTitulo, opt => opt.MapFrom(src => src.Banner != null ? src.Banner.Titulo : null))
                .ForMember(dest => dest.Dominio, opt => opt.MapFrom(src => src.ObterDominio()))
                .ForMember(dest => dest.EhLinkExterno, opt => opt.MapFrom(src => src.EhLinkExterno()));

            CreateMap<RegistrarAcessoDto, AcessoPublicacao>()
                .ForMember(dest => dest.AcessoPublicacaoId, opt => opt.Ignore())
                .ForMember(dest => dest.DataAcesso, opt => opt.Ignore());

            CreateMap<RegistrarClickDto, ClickLink>()
                .ForMember(dest => dest.ClickLinkId, opt => opt.Ignore())
                .ForMember(dest => dest.DataClick, opt => opt.Ignore());
        }
    }
}

