using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

using Microsoft.AspNet.Identity;

using AutoMapper;

using Iprogs.Matesup.ExchangeProviderAPI.Models;
using Iprogs.Matesup.Models;

namespace Iprogs.Matesup.ExchangeProviderAPI
{
    public static class ContextService
    {
        public static long UserId
        {
            get
            {
                return HttpContext.Current.User.Identity.GetUserId<long>();
            }
        }

        public static UserContext UserContext
        {
            get
            {
                var _userContext = HttpContext.Current.Session["UserContext"] ?? null;
                if (_userContext != null)
                {
                    return (UserContext)_userContext;
                }
                return null;
            }
        }

        public static void SetUserContext(UserContext _userContext)
        {
            HttpContext.Current.Session["UserContext"] = Utilities.CloneUtility.DeepClone<UserContext>(_userContext);
        }

        public static void BuildUserContext(long UserId)
        {
            try
            {
                using (var _dbContext = new MatesupEntities())
                {
                    var _userProfile = ChatRoomService.GetMyDetailsById(ContextService.UserId);
                        //_dbContext.UserProfileMaster.Where(_ => _.UserId == UserId).FirstOrDefault();

                    if (_userProfile != null)
                    {
                        var _userContext = new UserContext();
                        _userContext.UserId = UserId;
                        //_userContext.DisplayName = string.IsNullOrWhiteSpace(_userProfile.NickName) ?
                        //        _userProfile.FirstName : _userProfile.NickName;
                        //_userContext.IsActiveUser = true;
                        //_userContext.IsAdmin = false;
                        //_userContext.IsModerator = false;
                        //_userContext.UserProfile = Mapper.Map<UserProfileMaster, UserProfileMasterDTO>(_userProfile);

                        //_userContext.UserProfile = new UserModalModel()
                        //{
                        //    Description = _userProfile.Description,
                        //    FirstName = _userProfile.FirstName,
                        //    LastName = _userProfile.LastName,
                        //    IsBlocked = false,
                        //    Gender = _userProfile.Gender,
                        //    LookupCity = Mapper.Map<LookupCity, LookupCityDTO>(_userProfile.LookupCity),
                        //    LookupCountry = Mapper.Map<LookupCountry, LookupCountryDTO>(_userProfile.LookupCountry),
                        //    LookupGender = Mapper.Map<LookupGender, LookupGenderDTO>(_userProfile.LookupGender),
                        //    LookupState = Mapper.Map<LookupState, LookupStateDTO>(_userProfile.LookupState),
                        //    NickName = _userProfile.NickName,
                        //    Online = true,
                        //    UserId = _userProfile.UserId
                        //};

                        _userContext.UserProfile = _userProfile;

                        SetUserContext(_userContext);
                    }
                }
            }
            catch (Exception ex)
            {
                LogService.WriteErrorLog("ContextService.BuildUserContext", ex);
            }
        }
    }
}