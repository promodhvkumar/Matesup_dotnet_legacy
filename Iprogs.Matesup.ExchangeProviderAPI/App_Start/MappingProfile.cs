using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

using AutoMapper;

using Iprogs.Matesup.ExchangeProviderAPI.Models;
using Iprogs.Matesup.Models;

namespace Iprogs.Matesup.ExchangeProviderAPI
{
    public class AutoMapperConfiguration
    {
        public static void Configure()
        {
            Mapper.Initialize(cfg =>
            {
                cfg.AddProfile<MappingProfile>();
            });

            //Mapper.Configuration.AssertConfigurationIsValid();
        }
    }

    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<LookupCountry, LookupCountryDTO>();
            CreateMap<LookupState, LookupStateDTO>();
            CreateMap<LookupCity, LookupCityDTO>();
            CreateMap<LookupChatRoomPrivacy, LookupChatRoomPrivacyDTO>();
            CreateMap<LookupChatRoomType, LookupChatRoomTypeDTO>();

            CreateMap<UserProfileMaster, UserProfileMasterDTO>();
            CreateMap<ChatMaster, ChatMasterDTO>();
            CreateMap<ChatRoomMaster, ChatRoomMasterDTO>();
            CreateMap<ChatRoomUserMapping, ChatRoomUserMappingDTO>();
            CreateMap<MegaPhoneMaster, MegaPhoneMasterDTO>();

            CreateMap<UserProfileMaster, UserModalModel>();
            CreateMap<ChatRoomMaster, RoomModalModel>();
            CreateMap<ChatMaster, ChatMessagesModel>();
            CreateMap<MegaPhoneMaster, AnnouncementsModel>();

            CreateMap<LookupCountryDTO, LookupCountry>();
            CreateMap<LookupStateDTO, LookupState>();
            CreateMap<LookupCityDTO, LookupCity>();
            CreateMap<LookupChatRoomPrivacyDTO, LookupChatRoomPrivacy>();
            CreateMap<LookupChatRoomTypeDTO, LookupChatRoomType>();

            CreateMap<UserProfileMasterDTO, UserProfileMaster>();
            CreateMap<ChatMasterDTO, ChatMaster>();
            CreateMap<ChatRoomUserMappingDTO, ChatRoomUserMapping>();
            CreateMap<MegaPhoneMasterDTO, MegaPhoneMaster>();

            CreateMap<UserModalModel, UserProfileMaster>();
            CreateMap<RoomModalModel, ChatRoomMaster>();
            CreateMap<ChatMessagesModel, ChatMaster>();
            CreateMap<AnnouncementsModel, MegaPhoneMaster>();
        }
    }
}