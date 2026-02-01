using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

using System.Data.Entity;

using AutoMapper;

using Iprogs.Matesup.Models;
using Iprogs.Matesup.ExchangeProviderAPI.Models;

namespace Iprogs.Matesup.ExchangeProviderAPI
{
    public static class UserService
    {
        #region ProfileDetails

        public static UserProfileMasterDTO GetUserProfileByUserId(long UserId)
        {
            try
            {
                using (var _dbContext = new MatesupEntities())
                {
                    var _profile = _dbContext.UserProfileMaster.
                                Include(_ => _.LookupGender).
                                Include(_ => _.LookupCountry).
                                Include(_ => _.LookupState).
                                Include(_ => _.LookupCity).
                                Where(_ => _.UserId == UserId).
                                FirstOrDefault();

                    if (_profile != null)
                    {
                        return Mapper.Map<UserProfileMaster, UserProfileMasterDTO>(_profile);
                    }
                }
            }
            catch (Exception ex)
            {
                LogService.WriteErrorLog("UserService.GetUserProfileByUserId", ex);
            }

            return null;
        }

        public static bool SaveUserProfile(UserProfileMasterDTO UserProfile)
        {
            try
            {
                using (var _dbContext = new MatesupEntities())
                {
                    var _exisingProfile = _dbContext.UserProfileMaster.Where(_ => _.UserId == UserProfile.UserId).FirstOrDefault();

                    if (_exisingProfile != null)
                    {
                        _exisingProfile.FirstName = UserProfile.FirstName;
                        _exisingProfile.LastName = UserProfile.LastName;
                        _exisingProfile.NickName = !CheckNickName(UserProfile.NickName, UserProfile.UserId) ? UserProfile.NickName : ("User" + UserProfile.UserId + DateTime.UtcNow.ToString("hhmmss"));
                        _exisingProfile.Gender = UserProfile.Gender;
                        _exisingProfile.DOB = UserProfile.DOB;
                        _exisingProfile.Description = UserProfile.Description;
                        if (UserProfile.DOB.HasValue)
                        {
                            _exisingProfile.Age = (int)DateTime.UtcNow.Date.Subtract(UserProfile.DOB.Value.Date).TotalDays / 365;
                        }
                        _exisingProfile.Country = UserProfile.Country;
                        _exisingProfile.State = UserProfile.State;
                        _exisingProfile.City = UserProfile.City;
                    }
                    else
                    {
                        var _newProfile = new UserProfileMaster();
                        _newProfile.UserId = UserProfile.UserId;
                        _newProfile.FirstName = "User" + UserProfile.UserId + DateTime.UtcNow.ToString("hhmmss");
                        _newProfile.NickName = _newProfile.FirstName;
                        _newProfile.Gender = 4;
                        _newProfile.Country = 101;      //India
                        _newProfile.State = 1659;       //Tamil Nadu
                        _newProfile.City = 19210;       //Chennai

                        _dbContext.UserProfileMaster.Add(_newProfile);
                    }

                    _dbContext.SaveChanges();
                }

                return true;
            }
            catch (Exception ex)
            {
                LogService.WriteErrorLog("UserService.SaveUserProfile", ex);
            }

            return false;
        }

        public static UserPicsDTO GetUserProfilePicByUserId(long UserId)
        {
            try
            {
                using (var _dbContext = new MatesupEntities())
                {
                    var _exisingProfile = _dbContext.UserPics.Where(_ => _.UserId == UserId).FirstOrDefault();

                    if (_exisingProfile != null)
                    {
                        return Mapper.Map<UserPics, UserPicsDTO>(_exisingProfile);
                    }
                }
            }
            catch (Exception ex)
            {
                LogService.WriteErrorLog("UserService.GetUserProfilePicByUserId", ex);
            }

            return null;
        }

        public static bool SaveProfilePic(long UserId, byte[] ProfilePic, string FileName)
        {
            try
            {
                using (var _dbContext = new MatesupEntities())
                {
                    var _exisingProfile = _dbContext.UserPics.Where(_ => _.UserId == UserId).FirstOrDefault();

                    if (_exisingProfile != null)
                    {
                        _exisingProfile.ProfilePic = ProfilePic;
                        _exisingProfile.ProfilePicName = FileName;
                    }
                    else
                    {
                        var _newProfile = new UserPics();
                        _newProfile.UserId = UserId;
                        _newProfile.ProfilePic = ProfilePic;
                        _newProfile.ProfilePicName = FileName;

                        _dbContext.UserPics.Add(_newProfile);
                    }

                    _dbContext.SaveChanges();
                }

                return true;
            }
            catch (Exception ex)
            {
                LogService.WriteErrorLog("UserService.SaveProfilePic", ex);
            }

            return false;
        }

        public static bool CheckNickName(string NickName, long CurrentUserId)
        {
            try
            {
                using (var _dbContext = new MatesupEntities())
                {
                    var _exists = _dbContext.UserProfileMaster.Where(_ => _.NickName.ToLower() == NickName.ToLower()
                        && _.UserId != CurrentUserId).Any();

                    return _exists;
                }
            }
            catch (Exception ex)
            {
                LogService.WriteErrorLog("UserService.CheckNickName", ex);
            }

            return false;
        }

        public static void UpdateLastLoginByUserId(long UserId)
        {
            try
            {
                using (var _dbContext = new MatesupEntities())
                {
                    if (_dbContext.ActiveUsers.Where(_ => _.UserId == UserId).Any())
                    {
                        _dbContext.ActiveUsers.Where(_ => _.UserId == UserId).FirstOrDefault().LastLogin = DateTime.UtcNow;
                        _dbContext.SaveChanges();
                    }
                    else
                    {
                        _dbContext.ActiveUsers.Add(new ActiveUsers()
                        {
                            UserId = UserId,
                            LastActive = DateTime.UtcNow,
                            LastLogin = DateTime.UtcNow,
                            LastNotification = DateTime.UtcNow
                        });
                        _dbContext.SaveChanges();
                    }
                }
            }
            catch (Exception ex)
            {
                LogService.WriteErrorLog("UserService.UpdateLastLoginByUserId", ex);
            }
        }

        public static bool UpdateLastActiveByUserId(long UserId)
        {
            try
            {
                using (var _dbContext = new MatesupEntities())
                {
                    var _user = _dbContext.ActiveUsers.Where(_ => _.UserId == UserId).Select(_ => _).FirstOrDefault();
                    if (_user != null)
                    {
                        _user.LastActive = DateTime.UtcNow;
                        _dbContext.SaveChanges();
                    }
                    else
                    {
                        _dbContext.ActiveUsers.Add(new ActiveUsers()
                        {
                            UserId = UserId,
                            LastActive = DateTime.UtcNow,
                            LastLogin = DateTime.UtcNow,
                            LastNotification = DateTime.UtcNow
                        });
                        _dbContext.SaveChanges();
                    }

                    return true;
                }
            }
            catch (Exception ex)
            {
                LogService.WriteErrorLog("UserService.UpdateLastActiveByUserId", ex);
            }

            return false;
        }

        public static bool UpdateLastNotificationByUserId(long UserId)
        {
            try
            {
                using (var _dbContext = new MatesupEntities())
                {
                    if (_dbContext.ActiveUsers.Where(_ => _.UserId == UserId).Any())
                    {
                        var _notification = _dbContext.ActiveUsers.Where(_ => _.UserId == UserId).FirstOrDefault();
                        if (_notification != null)
                        {
                            _notification.LastActive = DateTime.UtcNow;
                            _notification.LastNotification = DateTime.UtcNow;
                        }
                        _dbContext.SaveChanges();
                    }
                    else
                    {
                        _dbContext.ActiveUsers.Add(new ActiveUsers()
                        {
                            UserId = UserId,
                            LastActive = DateTime.UtcNow,
                            LastLogin = DateTime.UtcNow,
                            LastNotification = DateTime.UtcNow
                        });
                        _dbContext.SaveChanges();
                    }

                    return true;
                }
            }
            catch (Exception ex)
            {
                LogService.WriteErrorLog("UserService.UpdateLastNotificationByUserId", ex);
            }

            return false;
        }

        public static void UserArenaEntryAnnouncement(long UserId)
        {
            try
            {
                using (var _dbContext = new MatesupEntities())
                {
                    _dbContext.MatesUpArenaAnnouncement(UserId, "has entered the MatesUp Arena!", null);
                    _dbContext.SaveChanges();
                }
            }
            catch (Exception ex)
            {
                LogService.WriteErrorLog("UserService.UserArenaEntry", ex);
            }
        }

        public static void UserArenaCreationAnnouncement(long UserId, long ChatRoomId)
        {
            try
            {
                using (var _dbContext = new MatesupEntities())
                {
                    _dbContext.MatesUpArenaAnnouncement(UserId, "has created a public Arena!", ChatRoomId);
                    _dbContext.SaveChanges();
                }
            }
            catch (Exception ex)
            {
                LogService.WriteErrorLog("UserService.UserArenaEntry", ex);
            }
        }

        public static void UserChatRoomEntryAnnouncement(long ChatRoomId, long UserId)
        {
            try
            {
                using (var _dbContext = new MatesupEntities())
                {
                    _dbContext.ChatRoomAnnouncement(ChatRoomId, UserId, "has entered the Arena!", null);
                    _dbContext.SaveChanges();
                }
            }
            catch (Exception ex)
            {
                LogService.WriteErrorLog("UserService.UserChatRoomEntryAnnouncement", ex);
            }
        }

        public static List<UserModalModel> GetFollowersByUserId(long UserId, long CurrentUserId)
        {
            var _results = new List<UserModalModel>();
            try
            {
                using (var _dbContext = new MatesupEntities())
                {
                    var _followers = _dbContext.FollowersMaster.
                                    Include(_ => _.UserProfileMaster).
                                    Include(_ => _.UserProfileMaster.LookupCity).
                                    Include(_ => _.UserProfileMaster.LookupCountry).
                                    Include(_ => _.UserProfileMaster.LookupGender).
                                    Include(_ => _.UserProfileMaster.LookupState).
                                    Include(_ => _.UserProfileMaster.ActiveUsers).
                                    Include(_ => _.UserProfileMaster.AspNetUsers.EmailConfirmed).
                                    Where(_ => _.UserId == UserId).
                                    OrderByDescending(_ => _.FollowedOn).
                                    Select(_ => new
                                    {
                                        _.Id,
                                        _.UserId,
                                        _.FollowerUserId,
                                        UserDetails = _.UserProfileMaster
                                    }).
                                    ToList();

                    if (_followers.Any())
                    {
                        _followers.ForEach(_ =>
                        {
                            if (_.UserDetails != null)
                            {
                                _results.Add(new UserModalModel()
                                {
                                    UserId = _.UserDetails.UserId,
                                    FirstName = _.UserDetails.FirstName,
                                    LastName = _.UserDetails.LastName,
                                    NickName = _.UserDetails.NickName,
                                    Description = _.UserDetails.Description,
                                    Gender = _.UserDetails.Gender,
                                    LookupCity = Mapper.Map<LookupCity, LookupCityDTO>(_.UserDetails.LookupCity),
                                    LookupCountry = Mapper.Map<LookupCountry, LookupCountryDTO>(_.UserDetails.LookupCountry),
                                    LookupState = Mapper.Map<LookupState, LookupStateDTO>(_.UserDetails.LookupState),
                                    LookupGender = Mapper.Map<LookupGender, LookupGenderDTO>(_.UserDetails.LookupGender),
                                    Online = _.UserDetails.ActiveUsers.LastActive > DateTime.UtcNow.AddMinutes(-15),
                                    VerifiedUser = _.UserDetails.AspNetUsers.EmailConfirmed
                                });
                            }
                        });

                        return _results;
                    }
                }
            }
            catch (Exception ex)
            {
                LogService.WriteErrorLog("UserService.GetFollowersByUserId", ex);
            }

            return null;

        }

        public static List<UserModalModel> GetFollowingsByUserId(long UserId, long CurrentUserId)
        {
            var _results = new List<UserModalModel>();
            try
            {
                using (var _dbContext = new MatesupEntities())
                {
                    var _followers = _dbContext.FollowersMaster.
                        Include(_ => _.UserProfileMaster1).
                                    Include(_ => _.UserProfileMaster1.LookupCity).
                                    Include(_ => _.UserProfileMaster1.LookupCountry).
                                    Include(_ => _.UserProfileMaster1.LookupGender).
                                    Include(_ => _.UserProfileMaster1.LookupState).
                                    Include(_ => _.UserProfileMaster1.ActiveUsers).
                                    Include(_ => _.UserProfileMaster1.AspNetUsers.EmailConfirmed).
                                    Where(_ => _.FollowerUserId == UserId).
                                    OrderByDescending(_ => _.FollowedOn).
                                    Select(_ => new
                                    {
                                        _.Id,
                                        _.UserId,
                                        _.FollowerUserId,
                                        UserDetails = _.UserProfileMaster1
                                    }).
                                    ToList();

                    if (_followers.Any())
                    {
                        _followers.ForEach(_ =>
                        {
                            if (_.UserDetails != null)
                            {
                                _results.Add(new UserModalModel()
                                {
                                    UserId = _.UserDetails.UserId,
                                    FirstName = _.UserDetails.FirstName,
                                    LastName = _.UserDetails.LastName,
                                    NickName = _.UserDetails.NickName,
                                    Description = _.UserDetails.Description,
                                    Gender = _.UserDetails.Gender,
                                    LookupCity = Mapper.Map<LookupCity, LookupCityDTO>(_.UserDetails.LookupCity),
                                    LookupCountry = Mapper.Map<LookupCountry, LookupCountryDTO>(_.UserDetails.LookupCountry),
                                    LookupState = Mapper.Map<LookupState, LookupStateDTO>(_.UserDetails.LookupState),
                                    LookupGender = Mapper.Map<LookupGender, LookupGenderDTO>(_.UserDetails.LookupGender),
                                    VerifiedUser = _.UserDetails.AspNetUsers.EmailConfirmed,
                                    Online = _.UserDetails.ActiveUsers.LastActive >= DateTime.UtcNow.AddMinutes(-15) ? true : false
                                });
                            }
                        });

                        return _results;
                    }
                }
            }
            catch (Exception ex)
            {
                LogService.WriteErrorLog("UserService.GetFollowingsByUserId", ex);
            }

            return null;

        }

        public static bool FollowUser(long UserId, long FollowerUserId)
        {
            try
            {
                using (var _dbContext = new MatesupEntities())
                {
                    if (!_dbContext.FollowersMaster.Where(_ => _.UserId == UserId && _.FollowerUserId == FollowerUserId).Any())
                    {
                        _dbContext.FollowersMaster.Add(new FollowersMaster()
                        {
                            FollowedOn = DateTime.UtcNow,
                            FollowerUserId = FollowerUserId,
                            UserId = UserId
                        });
                    }
                    _dbContext.SaveChanges();

                    return true;
                }
            }
            catch (Exception ex)
            {
                LogService.WriteErrorLog("UserService.FollowUser", ex);
            }

            return false;
        }

        public static bool UnFollowUser(long UserId, long FollowerUserId)
        {
            try
            {
                using (var _dbContext = new MatesupEntities())
                {
                    if (_dbContext.FollowersMaster.Where(_ => _.UserId == UserId && _.FollowerUserId == FollowerUserId).Any())
                    {
                        var _items = _dbContext.FollowersMaster.Where(_ => _.UserId == UserId && _.FollowerUserId == FollowerUserId).Select(_ => _).ToList();

                        _dbContext.FollowersMaster.RemoveRange(_items);
                    }
                    _dbContext.SaveChanges();

                    return true;
                }
            }
            catch (Exception ex)
            {
                LogService.WriteErrorLog("UserService.UnFollowUser", ex);
            }

            return false;
        }

        #endregion ProfileDetails
    }
}