using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

using AutoMapper;

using Iprogs.Matesup.Models;
using Iprogs.Matesup.ExchangeProviderAPI.Models;

namespace Iprogs.Matesup.ExchangeProviderAPI
{
    public static class CommonService
    {

        #region Lookups

        public static List<LookupCountryDTO> GetLookupCountry()
        {
            try
            {
                using (var _dbContext = new MatesupEntities())
                {
                    var _list = _dbContext.LookupCountry.Select(_ => _).ToList();

                    return _list.Select(_ => Mapper.Map<LookupCountry, LookupCountryDTO>(_)).ToList();
                }
            }
            catch (Exception ex)
            {
                LogService.WriteErrorLog("CommonService.GetLookupCountry", ex);
            }

            return null;
        }

        public static List<LookupStateDTO> GetLookupStateByCountryId(int CountryId)
        {
            try
            {
                using (var _dbContext = new MatesupEntities())
                {
                    var _list = _dbContext.LookupState.
                                    Where(_ => _.CountryID == CountryId).
                                    Select(_ => _).ToList();

                    return _list.Select(_ => Mapper.Map<LookupState, LookupStateDTO>(_)).ToList();
                }
            }
            catch (Exception ex)
            {
                LogService.WriteErrorLog("CommonService.GetLookupStateByCountryId", ex);
            }

            return null;
        }

        public static List<LookupCityDTO> GetLookupCityByStateId(int StateId)
        {
            try
            {
                using (var _dbContext = new MatesupEntities())
                {
                    var _list = _dbContext.LookupCity.
                                    Where(_ => _.StateID == StateId).
                                    Select(_ => _).ToList();

                    return _list.Select(_ => Mapper.Map<LookupCity, LookupCityDTO>(_)).ToList();
                }
            }
            catch (Exception ex)
            {
                LogService.WriteErrorLog("CommonService.GetLookupCityByStateId", ex);
            }

            return null;
        }

        public static List<LookupChatRoomTypeDTO> GetLookupRoomType()
        {
            try
            {
                using (var _dbContext = new MatesupEntities())
                {
                    var _list = _dbContext.LookupChatRoomType.
                                    Where(_ => _.Id != 1 && _.Id != 2 //Matesup Arena or Private Messages
                                        && _.IsActive).
                                    Select(_ => _).ToList();

                    return _list.Select(_ => Mapper.Map<LookupChatRoomType, LookupChatRoomTypeDTO>(_)).ToList();
                }
            }
            catch (Exception ex)
            {
                LogService.WriteErrorLog("CommonService.GetLookupRoomType", ex);
            }

            return null;
        }

        public static List<LookupChatRoomPrivacyDTO> GetLookupRoomPrivacy()
        {
            try
            {
                using (var _dbContext = new MatesupEntities())
                {
                    var _list = _dbContext.LookupChatRoomPrivacy.
                                    Where(_ => _.IsActive).
                                    Select(_ => _).ToList();

                    return _list.Select(_ => Mapper.Map<LookupChatRoomPrivacy, LookupChatRoomPrivacyDTO>(_)).ToList();
                }
            }
            catch (Exception ex)
            {
                LogService.WriteErrorLog("CommonService.GetLookupRoomPrivacy", ex);
            }

            return null;
        }

        #endregion Lookups
    }
}