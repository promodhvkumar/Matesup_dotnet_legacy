using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

using Iprogs.Matesup.ExchangeProviderAPI.Models;

using AutoMapper;

namespace Iprogs.Matesup.ExchangeProviderAPI.Helpers
{
    public static class ModelHelper
    {
        public static UserModalModel UserProfileToModal(UserProfileMaster UserProfile)
        {
            var _model = new UserModalModel();
            try
            {
                _model = Mapper.Map<UserProfileMaster, UserModalModel>(UserProfile);

                _model.Online = UserProfile.ActiveUsers.LastActive > DateTime.UtcNow.AddMinutes(-15);

                _model.VerifiedUser = UserProfile.AspNetUsers.EmailConfirmed;
            }
            catch (Exception ex)
            {
                LogService.WriteErrorLog("ModelHelper.UserProfileToModal", ex);
            }

            return _model;
        }

        public static RoomModalModel RoomDetailsToModal(ChatRoomMaster ChatRoomMaster)
        {
            var _model = new RoomModalModel();

            try
            {
                _model = Mapper.Map<ChatRoomMaster, RoomModalModel>(ChatRoomMaster);

                _model.PasswordProtected = !string.IsNullOrWhiteSpace(ChatRoomMaster.PasswordHash) ? true : false;
                _model.NeedPassword = true;
            }
            catch (Exception ex)
            {
                LogService.WriteErrorLog("ModelHelper.RoomDetailsToModal", ex);
            }

            return _model;
        }
    }
}