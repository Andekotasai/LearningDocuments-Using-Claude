using AutoMapper;
using eCommerce.Core.DTO;
using eCommerce.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace eCommerce.Core.Mappings
{
    public class ApplicationUserMappingProfile : Profile
    {
        public ApplicationUserMappingProfile()
        {
            CreateMap<ApplicationUser, AuthenticationResponseDTO>()
                 .ForMember(dest => dest.UserId, opt => opt.MapFrom(src => src.UserId))
                 .ForMember(dest => dest.Email, opt => opt.MapFrom(src => src.Email))
                 .ForMember(dest => dest.PersonName, opt => opt.MapFrom(src => src.PersonName))
                 .ForMember(dest => dest.Gender, opt => opt.MapFrom(src => src.Gender))
                 .ForMember(dest => dest.Success, opt => opt.Ignore())
                 .ForMember(dest => dest.Token, opt => opt.Ignore());

            #region AutoMapper Via Constructor

            //CreateMap<ApplicationUser, AuthenticationResponseDTO>()
            //    .ConstructUsing(src => new AuthenticationResponseDTO(src.UserId, src.Email, src.PersonName, src.Gender, null, false));


            //CreateMap<ApplicationUser, AuthenticationResponseDTO>()
            //    .ForCtorParam("UserId", opt => opt.MapFrom(src => src.UserId))
            //    .ForCtorParam("Email", opt => opt.MapFrom(src => src.Email))
            //    .ForCtorParam("PersonName", opt => opt.MapFrom(src => src.PersonName))
            //    .ForCtorParam("Gender", opt => opt.MapFrom(src => src.Gender))
            //    .ForCtorParam("Success", opt => opt.MapFrom(src => false))
            //    .ForCtorParam("Token", opt => opt.MapFrom(src =>(string?) null));

            //CreateMap<ApplicationUser, AuthenticationResponseDTO>()
            //   .ForCtorParam("Success", opt => opt.MapFrom(src => false))
            //   .ForCtorParam("Token", opt => opt.MapFrom(src => (string?)null));


            #endregion

        }
    }
}
