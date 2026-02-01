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
    public static class ChatRoomService
    {
        public static List<UserModalModel> GetChatRoomUsersByChatRoomId(long ChatRoomId)
        {
            var _list = new List<UserModalModel>();
            try
            {
                using (var _dbContext = new MatesupEntities())
                {
                    var _users = _dbContext.ChatRoomUserMapping.
                                    Include(_ => _.UserProfileMaster).
                                    Include(_ => _.UserProfileMaster.LookupGender).
                                    Include(_ => _.UserProfileMaster.LookupCountry).
                                    Include(_ => _.UserProfileMaster.LookupState).
                                    Include(_ => _.UserProfileMaster.LookupCity).
                                    Include(_ => _.UserProfileMaster.LookupRelationshipStatus).
                                    Include(_ => _.UserProfileMaster.ActiveUsers).
                                    Include(_ => _.UserProfileMaster.AspNetUsers).
                                    Include(_ => _.ChatRoomMaster.ChatRoomBlockedUsers).
                                    Where(_ => _.ChatRoomId == ChatRoomId).
                                    Select(_ => _).
                                    ToList().
                                    Select(_ => new UserModalModel()
                                    {
                                        UserId = _.UserId,
                                        FirstName = _.UserProfileMaster.FirstName,
                                        LastName = _.UserProfileMaster.LastName,
                                        NickName = _.UserProfileMaster.NickName,
                                        Description = _.UserProfileMaster.Description,
                                        LookupCity = Mapper.Map<LookupCity, LookupCityDTO>(_.UserProfileMaster.LookupCity),
                                        LookupCountry = Mapper.Map<LookupCountry, LookupCountryDTO>(_.UserProfileMaster.LookupCountry),
                                        LookupState = Mapper.Map<LookupState, LookupStateDTO>(_.UserProfileMaster.LookupState),
                                        LookupGender = Mapper.Map<LookupGender, LookupGenderDTO>(_.UserProfileMaster.LookupGender),
                                        VerifiedUser = _.UserProfileMaster.AspNetUsers.EmailConfirmed,
                                        Online = _.UserProfileMaster.ActiveUsers.LastActive >= DateTime.UtcNow.AddMinutes(-15) ? true : false,
                                        IsBlocked = _.ChatRoomMaster.ChatRoomBlockedUsers.Any(x => x.BlockedUserId == _.UserId)
                                    }).
                                    ToList();

                    _list = _users;
                        //.Select(_ => Mapper.Map<UserProfileMaster, UserModalModel>(_.UserProfileMaster)).ToList();
                }
            }
            catch (Exception ex)
            {
                LogService.WriteErrorLog("ChatRoomService.GetChatRoomUsersByChatRoomId", ex);
            }

            return _list;
        }

        public static ChatRoomMasterDTO GetChatRoomByChatRoomName(string ChatRoomName)
        {
            try
            {
                using (var _dbContext = new MatesupEntities())
                {
                    var _rooms = _dbContext.ChatRoomMaster.
                                    Where(_ => _.ChatRoomName.ToLower() == ChatRoomName.ToLower()).
                                    Select(_ => _).
                                    ToList();
                    if (_rooms.Any())
                    {
                        return _rooms.Select(_ => Mapper.Map<ChatRoomMaster, ChatRoomMasterDTO>(_)).FirstOrDefault();
                    }
                }
            }
            catch (Exception ex)
            {
                LogService.WriteErrorLog("ChatRoomService.GetChatRoomByChatRoomName", ex);
            }

            return null;
        }

        public static List<RoomModalModel> GetMyActiveChatRoomsByUserId(long UserId)
        {
            var _list = new List<RoomModalModel>();
            try
            {
                using (var _dbContext = new MatesupEntities())
                {
                    var _rooms = _dbContext.GetActiveChatRoomsList(UserId).
                                    Take(20).
                                    Select(_ => _).
                                    ToList().
                                    Select(_ => new RoomModalModel()
                                    {
                                        ActiveUsers = _.ActiveUsers.HasValue ? _.ActiveUsers.Value : 0,
                                        ChatRoomName = _.ChatRoomName,
                                        Description = _.Description,
                                        RoomPrivacy = _.ChatRoomPrivacy,
                                        RoomType = _.ChatRoomType,
                                        Id = _.Id,
                                        NeedPassword = _.NeedPassword.HasValue ? _.NeedPassword.Value : false,
                                        PasswordProtected = _.PasswordProtected.HasValue ? _.PasswordProtected.Value : false,
                                        RoomOwnerId = _.RoomOwnerId,
                                        TotalUsers = _.TotalUsers.HasValue ? _.TotalUsers.Value : 0,
                                        AlreadyMember = _.AlreadyMember.HasValue ? _.AlreadyMember.Value : false,
                                        IsBlocked = _.IsBlocked.HasValue ? _.IsBlocked.Value : false,
                                        Moderator = _.Moderator.HasValue ? _.Moderator.Value : false,
                                        RoomOwner = _.RoomOwner.HasValue ? _.RoomOwner.Value : false
                                    }).
                                    OrderByDescending(_ => _.ActiveUsers).
                                    ToList();

                    _list = _rooms;
                }
            }
            catch (Exception ex)
            {
                LogService.WriteErrorLog("ChatRoomService.GetMyActiveChatRoomsByUserId", ex);
            }

            return _list;
        }

        public static List<PrivateChatRoomModel> GetMyPrivateChatRooms(long UserId, int Paging, string SearchTerm)
        {
            var _result = new List<PrivateChatRoomModel>();

            try
            {
                using (var _dbContext = new MatesupEntities())
                {
                    var _chatRooms = _dbContext.GetMyPrivateChatRoomsList(UserId).
                                Where(_ => SearchTerm != null ? _.RoomDisplayName.Contains(SearchTerm) : true).
                                OrderByDescending(_ => _.NewMessagesCount).
                                ThenByDescending(_ => _.LastMessageOn).
                                Select(_ => _).
                                Take(Paging).
                                ToList().
                                Select(_ => new PrivateChatRoomModel()
                                {
                                    ChatRoomId = _.Id,
                                    LastMessageOn = _.LastMessageOn,
                                    NewMessageCount = _.NewMessagesCount.HasValue ? _.NewMessagesCount.Value : 0,
                                    RoomName = _.RoomDisplayName,
                                    IsBlocked = _.IsBlocked.HasValue ? _.IsBlocked.Value : false,
                                    YouBlocked = _.YouBlocked.HasValue ? _.YouBlocked.Value : false
                                }).
                                ToList();

                    _result = _chatRooms.ToList();
                }
            }
            catch (Exception ex)
            {
                LogService.WriteErrorLog("ChatRoomService.GetMyPrivateChatRooms", ex);
            }

            return _result;
        }

        public static ChatRoomMasterDTO CreatePrivateChatRoom(ChatRoomMasterDTO NewChatRoom)
        {
            try
            {
                using (var _dbContext = new MatesupEntities())
                {
                    var _newChatRoom = new ChatRoomMaster();

                    _newChatRoom = Mapper.Map<ChatRoomMasterDTO, ChatRoomMaster>(NewChatRoom);

                    _dbContext.ChatRoomMaster.Add(_newChatRoom);

                    _dbContext.SaveChanges();

                    return Mapper.Map<ChatRoomMaster, ChatRoomMasterDTO>(_newChatRoom);
                }
            }
            catch (Exception ex)
            {
                LogService.WriteErrorLog("ChatRoomService.CreatePrivateChatRoom", ex);
            }

            return null;
        }

        public static ChatRoomMasterDTO CreateChatRoom(ChatRoomMasterDTO NewChatRoom)
        {
            try
            {
                using (var _dbContext = new MatesupEntities())
                {
                    var _newChatRoom = new ChatRoomMaster();

                    if (NewChatRoom.Id > 0)
                    {
                        var _existingRoom = _dbContext.ChatRoomMaster.Where(_ => _.Id == NewChatRoom.Id).Select(_ => _).FirstOrDefault();

                        if (_existingRoom != null)
                        {
                            //_existingRoom = Mapper.Map<ChatRoomMasterDTO, ChatRoomMaster>(NewChatRoom);
                            _existingRoom.ChatRoomName = NewChatRoom.ChatRoomName;
                            _existingRoom.ChatRoomPrivacy = NewChatRoom.ChatRoomPrivacy;
                            _existingRoom.ChatRoomType = NewChatRoom.ChatRoomType;
                            _existingRoom.Description = NewChatRoom.Description;
                            _existingRoom.PasswordChangedOn = NewChatRoom.PasswordChangedOn;
                            _existingRoom.PasswordHash = NewChatRoom.PasswordHash;
                            
                            _dbContext.SaveChanges();

                            _newChatRoom = _existingRoom;
                        }
                    }
                    else
                    {
                        _newChatRoom = Mapper.Map<ChatRoomMasterDTO, ChatRoomMaster>(NewChatRoom);

                        _dbContext.ChatRoomMaster.Add(_newChatRoom);
                        _dbContext.SaveChanges();
                    }

                    return Mapper.Map<ChatRoomMaster, ChatRoomMasterDTO>(_newChatRoom);
                }
            }
            catch (Exception ex)
            {
                LogService.WriteErrorLog("ChatRoomService.CreateChatRoom", ex);
            }

            return null;
        }

        public static List<RoomModalModel> GetMyOwnChatRooms(long UserId)
        {
            var _result = new List<RoomModalModel>();

            try
            {
                using (var _dbContext = new MatesupEntities())
                {
                    var _chatRooms = _dbContext.GetMyownChatRoomsList(UserId).
                                Where(_ => _.RoomOwnerId == UserId && _.IsActive).
                                Select(_ => _).
                                ToList().
                                Select(_ => new RoomModalModel()
                                {
                                    ActiveUsers = _.ActiveUsers.HasValue ? _.ActiveUsers.Value : 0,
                                    ChatRoomName = _.ChatRoomName,
                                    Description = _.Description,
                                    RoomPrivacy = _.ChatRoomPrivacy,
                                    RoomType = _.ChatRoomType,
                                    Id = _.Id,
                                    NeedPassword = _.NeedPassword.HasValue ? _.NeedPassword.Value : false,
                                    PasswordProtected = _.PasswordProtected.HasValue ? _.PasswordProtected.Value : false,
                                    RoomOwnerId = _.RoomOwnerId,
                                    TotalUsers = _.TotalUsers.HasValue ? _.TotalUsers.Value : 0,
                                    AlreadyMember = _.AlreadyMember.HasValue ? _.AlreadyMember.Value : false,
                                    IsBlocked = _.IsBlocked.HasValue ? _.IsBlocked.Value : false,
                                    Moderator = _.Moderator.HasValue ? _.Moderator.Value : false,
                                    RoomOwner = _.RoomOwner.HasValue ? _.RoomOwner.Value : false
                                }).
                                ToList();

                    _result = _chatRooms;
                }
            }
            catch (Exception ex)
            {
                LogService.WriteErrorLog("ChatRoomService.GetMyOwnChatRooms", ex);
            }

            return _result;
        }

        public static List<RoomModalModel> GetMyJoinedChatRooms(long UserId)
        {
            var _result = new List<RoomModalModel>();

            try
            {
                using (var _dbContext = new MatesupEntities())
                {
                    var _chatRooms = _dbContext.GetMyJoinedChatRoomsList(UserId).
                                Where(_ => _.RoomOwnerId != UserId && _.IsActive).
                                Select(_ => _).
                                ToList().
                                Select(_ => new RoomModalModel()
                                {
                                    ActiveUsers = _.ActiveUsers.HasValue ? _.ActiveUsers.Value : 0,
                                    ChatRoomName = _.ChatRoomName,
                                    Description = _.Description,
                                    RoomPrivacy = _.ChatRoomPrivacy,
                                    RoomType = _.ChatRoomType,
                                    Id = _.Id,
                                    NeedPassword = _.NeedPassword.HasValue ? _.NeedPassword.Value : false,
                                    PasswordProtected = _.PasswordProtected.HasValue ? _.PasswordProtected.Value : false,
                                    RoomOwnerId = _.RoomOwnerId,
                                    TotalUsers = _.TotalUsers.HasValue ? _.TotalUsers.Value : 0,
                                    AlreadyMember = _.AlreadyMember.HasValue ? _.AlreadyMember.Value : false,
                                    IsBlocked = _.IsBlocked.HasValue ? _.IsBlocked.Value : false,
                                    Moderator = _.Moderator.HasValue ? _.Moderator.Value : false,
                                    RoomOwner = _.RoomOwner.HasValue ? _.RoomOwner.Value : false
                                }).
                                ToList();

                    _result = _chatRooms;
                }
            }
            catch (Exception ex)
            {
                LogService.WriteErrorLog("ChatRoomService.GetMyJoinedChatRooms", ex);
            }

            return _result;
        }

        public static List<RoomModalModel> GetPublicChatRooms(long UserId, int paging)
        {
            var _result = new List<RoomModalModel>();

            try
            {
                using (var _dbContext = new MatesupEntities())
                {
                    var _chatRooms = _dbContext.GetPublicChatRoomsList(UserId).
                                Where(_ => _.IsActive && !_.IsBlocked.Value).
                                Select(_ => _).
                                OrderByDescending(_ => _.ActiveUsers).
                                ThenByDescending(_ => _.TotalUsers).
                                Take(paging).
                                ToList().
                                Select(_ => new RoomModalModel()
                                {
                                    ActiveUsers = _.ActiveUsers.HasValue ? _.ActiveUsers.Value : 0,
                                    ChatRoomName = _.ChatRoomName,
                                    Description = _.Description,
                                    RoomPrivacy = _.ChatRoomPrivacy,
                                    RoomType = _.ChatRoomType,
                                    Id = _.Id,
                                    NeedPassword = _.NeedPassword.HasValue ? _.NeedPassword.Value : false,
                                    PasswordProtected = _.PasswordProtected.HasValue ? _.PasswordProtected.Value : false,
                                    RoomOwnerId = _.RoomOwnerId,
                                    TotalUsers = _.TotalUsers.HasValue ? _.TotalUsers.Value : 0,
                                    AlreadyMember = _.AlreadyMember.HasValue ? _.AlreadyMember.Value : false,
                                    IsBlocked = _.IsBlocked.HasValue ? _.IsBlocked.Value : false,
                                    Moderator = _.Moderator.HasValue ? _.Moderator.Value : false,
                                    RoomOwner = _.RoomOwner.HasValue ? _.RoomOwner.Value : false
                                }).
                                ToList();

                    _result = _chatRooms;
                }
            }
            catch (Exception ex)
            {
                LogService.WriteErrorLog("ChatRoomService.GetPublicChatRooms", ex);
            }

            return _result;
        }

        public static List<RoomModalModel> GetTrendingChatRooms(long UserId, int paging)
        {
            var _result = new List<RoomModalModel>();

            try
            {
                using (var _dbContext = new MatesupEntities())
                {
                    var _chatRooms = _dbContext.GetTrendingChatRoomsList(UserId).
                                Where(_ => _.IsActive && !_.IsBlocked.Value).
                                Select(_ => _).
                                OrderByDescending(_ => _.ActiveUsers).
                                ThenByDescending(_ => _.TotalUsers).
                                Take(paging).
                                ToList().
                                Select(_ => new RoomModalModel()
                                {
                                    ActiveUsers = _.ActiveUsers.HasValue ? _.ActiveUsers.Value : 0,
                                    ChatRoomName = _.ChatRoomName,
                                    Description = _.Description,
                                    RoomPrivacy = _.ChatRoomPrivacy,
                                    RoomType = _.ChatRoomType,
                                    Id = _.Id,
                                    NeedPassword = _.NeedPassword.HasValue ? _.NeedPassword.Value : false,
                                    PasswordProtected = _.PasswordProtected.HasValue ? _.PasswordProtected.Value : false,
                                    RoomOwnerId = _.RoomOwnerId,
                                    TotalUsers = _.TotalUsers.HasValue ? _.TotalUsers.Value : 0,
                                    AlreadyMember = _.AlreadyMember.HasValue ? _.AlreadyMember.Value : false,
                                    IsBlocked = _.IsBlocked.HasValue ? _.IsBlocked.Value : false,
                                    Moderator = _.Moderator.HasValue ? _.Moderator.Value : false,
                                    RoomOwner = _.RoomOwner.HasValue ? _.RoomOwner.Value : false
                                }).
                                ToList();

                    _result = _chatRooms;
                }
            }
            catch (Exception ex)
            {
                LogService.WriteErrorLog("ChatRoomService.GetPublicChatRooms", ex);
            }

            return _result;
        }

        public static List<RoomModalModel> GetUserChatRooms(long UserId, long CurrentUserId, int paging)
        {
            var _result = new List<RoomModalModel>();

            try
            {
                using (var _dbContext = new MatesupEntities())
                {
                    var _chatRooms = _dbContext.GetUserChatRoomsList(UserId, CurrentUserId).
                                Where(_ => _.IsActive && !_.IsBlocked.Value).
                                Select(_ => _).
                                OrderByDescending(_ => _.ActiveUsers).
                                ThenByDescending(_ => _.TotalUsers).
                                Take(paging).
                                ToList().
                                Select(_ => new RoomModalModel()
                                {
                                    ActiveUsers = _.ActiveUsers.HasValue ? _.ActiveUsers.Value : 0,
                                    ChatRoomName = _.ChatRoomName,
                                    Description = _.Description,
                                    RoomPrivacy = _.ChatRoomPrivacy,
                                    RoomType = _.ChatRoomType,
                                    Id = _.Id,
                                    NeedPassword = _.NeedPassword.HasValue ? _.NeedPassword.Value : false,
                                    PasswordProtected = _.PasswordProtected.HasValue ? _.PasswordProtected.Value : false,
                                    RoomOwnerId = _.RoomOwnerId,
                                    TotalUsers = _.TotalUsers.HasValue ? _.TotalUsers.Value : 0,
                                    AlreadyMember = _.AlreadyMember.HasValue ? _.AlreadyMember.Value : false,
                                    IsBlocked = _.IsBlocked.HasValue ? _.IsBlocked.Value : false,
                                    Moderator = _.Moderator.HasValue ? _.Moderator.Value : false,
                                    RoomOwner = _.RoomOwner.HasValue ? _.RoomOwner.Value : false
                                }).
                                ToList();

                    _result = _chatRooms;
                }
            }
            catch (Exception ex)
            {
                LogService.WriteErrorLog("ChatRoomService.GetUserChatRooms", ex);
            }

            return _result;
        }

        public static bool IsActiveChatRoomByChatRoomId(long ChatRoomId)
        {
            return true;
        }

        public static bool IsActiveChatRoomByChatRoomName(string ChatRoomName)
        {
            return true;
        }

        public static bool IsActivePrivateChatRoomUserByChatRoomId(long ChatRoomId, long UserId)
        {
            try
            {
                var _details = GetPrivateChatRoomDetailsByIdUserId(ChatRoomId, UserId);

                if (_details != null)
                {
                    return !_details.IsBlocked && _details.AlreadyMember && !_details.NeedPassword;
                }
            }
            catch (Exception ex)
            {
                LogService.WriteErrorLog("ChatRoomService.IsActivePrivateChatRoomUserByChatRoomId", ex);
            }

            return false;
        }

        public static bool IsActiveChatRoomUserByChatRoomId(long ChatRoomId, long UserId)
        {
            try
            {
                var _details = GetChatRoomDetailsByIdUserId(ChatRoomId, UserId);
                
                if (_details != null)
                {
                    if (_details.RoomOwnerId == UserId)
                    {
                        return true;
                    }

                    return !_details.IsBlocked && _details.AlreadyMember && !_details.NeedPassword;
                }
            }
            catch (Exception ex)
            {
                LogService.WriteErrorLog("ChatRoomService.IsActiveChatRoomUserByChatRoomId", ex);
            }

            return false;
        }

        public static bool IsActiveChatRoomUserByChatRoomName(string ChatRoomName, long UserId)
        {
            try
            {
                if (!IsBlockedChatRoomUserByChatRoomName(ChatRoomName, UserId))
                {

                }
                else
                {

                }
            }
            catch (Exception ex)
            {

            }

            return true;
        }

        public static bool IsBlockedChatRoomUserByChatRoomId(long ChatRoomId, long UserId)
        {
            try
            {
                using (var _dbContext = new MatesupEntities())
                {
                    return _dbContext.ChatRoomBlockedUsers.Where(_ => _.ChatRoomId == ChatRoomId && _.BlockedUserId == UserId).Any();
                }
            }
            catch (Exception ex)
            {
                LogService.WriteErrorLog("ChatRoomService.IsBlockedChatRoomUserByChatRoomId", ex);
            }

            return false;
        }

        public static bool IsBlockedChatRoomUserByChatRoomName(string ChatRoomName, long UserId)
        {
            try
            {
                using (var _dbContext = new MatesupEntities())
                {
                    return _dbContext.ChatRoomBlockedUsers.
                            Where(_ => _.ChatRoomMaster.ChatRoomName.ToLower() == ChatRoomName.ToLower()
                                && _.BlockedUserId == UserId).
                            Any();
                }
            }
            catch (Exception ex)
            {
                LogService.WriteErrorLog("ChatRoomService.IsBlockedChatRoomUserByChatRoomName", ex);
            }

            return false;
        }

        public static bool CanUserJoinChatRoomByChatRoomId(long ChatRoomId, long UserId)
        {
            if (IsPublicChatRoomByChatRoomId(ChatRoomId) && !IsBlockedChatRoomUserByChatRoomId(ChatRoomId, UserId))
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        public static bool IsPublicChatRoomByChatRoomId(long ChatRoomId)
        {
            try
            {
                using (var _dbContext = new MatesupEntities())
                {
                    var _chatRoom = _dbContext.ChatRoomMaster.Where(_ => _.Id == ChatRoomId).FirstOrDefault();

                    if (_chatRoom != null)
                    {
                        if (MatesUpConstants.PublicChatRoomPrivacy.Contains(_chatRoom.ChatRoomPrivacy)
                            && MatesUpConstants.PublicChatRoomTypes.Contains(_chatRoom.ChatRoomType)
                            && _chatRoom.PasswordHash == null)
                        {
                            return true;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                LogService.WriteErrorLog("ChatRoomService.IsPublicChatRoomByChatRoomId", ex);
            }

            return false;
        }

        public static bool JoinChatRoomId(long ChatRoomId, long UserId)
        {

            try
            {
                using (var _dbContext = new MatesupEntities())
                {
                    _dbContext.ChatRoomUserMapping.Add(new ChatRoomUserMapping()
                    {
                        ChatRoomId = ChatRoomId,
                        UserId = UserId,
                        LastSeen = DateTime.UtcNow
                    });

                    _dbContext.SaveChanges();

                    return true;
                }
            }
            catch (Exception ex)
            {
                LogService.WriteErrorLog("ChatRoomService.JoinChatRoomId", ex);
            }

            return false;
        }

        public static bool IsChatRoomOwnerByChatRoomId(long ChatRoomId, long UserId)
        {
            try
            {
                using (var _dbContext = new MatesupEntities())
                {
                    return _dbContext.ChatRoomMaster.Where(_ => _.Id == ChatRoomId && _.RoomOwnerId == UserId).Any();
                }
            }
            catch (Exception ex)
            {
                LogService.WriteErrorLog("ChatRoomService.IsChatRoomOwnerByChatRoomId", ex);
            }

            return false;
        }

        public static ChatRoomMasterDTO GetChatRoomDetailsById(long ChatRoomId)
        {
            try
            {
                using (var _dbContext = new MatesupEntities())
                {
                    var _rooms = _dbContext.ChatRoomMaster.
                                    Include(_ => _.LookupChatRoomType).
                                    Include(_ => _.LookupChatRoomPrivacy).
                                    Where(_ => _.Id == ChatRoomId).
                                    Select(_ => _).
                                    ToList();
                    if (_rooms.Any())
                    {
                        return _rooms.Select(_ => Mapper.Map<ChatRoomMaster, ChatRoomMasterDTO>(_)).FirstOrDefault();
                    }
                }
            }
            catch (Exception ex)
            {
                LogService.WriteErrorLog("ChatRoomService.GetChatRoomDetailsById", ex);
            }

            return null;
        }

        public static RoomModalModel GetPrivateChatRoomDetailsByIdUserId(long ChatRoomId, long UserId)
        {
            try
            {
                using (var _dbContext = new MatesupEntities())
                {
                    var _room = _dbContext.GetPrivateChatRoomsDetails(ChatRoomId, UserId).
                                    Where(_ => _.Id == ChatRoomId).
                                    Select(_ => _).
                                    FirstOrDefault();

                    if (_room != null)
                    {
                        return new RoomModalModel()
                        {
                            ActiveUsers = _room.ActiveUsers.HasValue ? _room.ActiveUsers.Value : 0,
                            AlreadyMember = _room.AlreadyMember.HasValue ? _room.AlreadyMember.Value : false,
                            ChatRoomName = _room.ChatRoomName,
                            Description = _room.Description,
                            RoomPrivacy = _room.ChatRoomPrivacy,
                            RoomType = _room.ChatRoomType,
                            Id = _room.Id,
                            IsBlocked = _room.IsBlocked.HasValue ? _room.IsBlocked.Value : false,
                            Moderator = _room.Moderator.HasValue ? _room.Moderator.Value : false,
                            NeedPassword = _room.NeedPassword.HasValue ? _room.NeedPassword.Value : false,
                            PasswordProtected = _room.PasswordProtected.HasValue ? _room.PasswordProtected.Value : false,
                            RoomOwner = _room.RoomOwner.HasValue ? _room.RoomOwner.Value : false,
                            RoomOwnerId = _room.RoomOwnerId,
                            TotalUsers = _room.TotalUsers.HasValue ? _room.TotalUsers.Value : 0
                        };
                    }
                }
            }
            catch (Exception ex)
            {
                LogService.WriteErrorLog("ChatRoomService.GetChatRoomDetailsByIdUserId", ex);
            }

            return null;
        }

        public static RoomModalModel GetChatRoomDetailsByIdUserId(long ChatRoomId, long UserId)
        {
            try
            {
                using (var _dbContext = new MatesupEntities())
                {
                    var _room = _dbContext.GetChatRoomsDetails(ChatRoomId, UserId).
                                    Where(_ => _.Id == ChatRoomId).
                                    Select(_ => _).
                                    FirstOrDefault();

                    if (_room != null)
                    {
                        return new RoomModalModel()
                        {
                            ActiveUsers = _room.ActiveUsers.HasValue ? _room.ActiveUsers.Value : 0,
                            AlreadyMember = _room.AlreadyMember.HasValue ? _room.AlreadyMember.Value : false,
                            ChatRoomName = _room.ChatRoomName,
                            Description = _room.Description,
                            RoomPrivacy = _room.ChatRoomPrivacy,
                            RoomType = _room.ChatRoomType,
                            Id = _room.Id,
                            IsBlocked = _room.IsBlocked.HasValue ? _room.IsBlocked.Value : false,
                            Moderator = _room.Moderator.HasValue ? _room.Moderator.Value : false,
                            NeedPassword = _room.NeedPassword.HasValue ? _room.NeedPassword.Value : false,
                            PasswordProtected = _room.PasswordProtected.HasValue ? _room.PasswordProtected.Value : false,
                            RoomOwner = _room.RoomOwner.HasValue ? _room.RoomOwner.Value : false,
                            RoomOwnerId = _room.RoomOwnerId,
                            TotalUsers = _room.TotalUsers.HasValue ? _room.TotalUsers.Value : 0
                        };
                    }
                }
            }
            catch (Exception ex)
            {
                LogService.WriteErrorLog("ChatRoomService.GetChatRoomDetailsByIdUserId", ex);
            }

            return null;
        }

        public static ChatRoomMasterDTO GetChatRoomDetailsByName(string ChatRoomName)
        {
            try
            {
                using (var _dbContext = new MatesupEntities())
                {
                    var _rooms = _dbContext.ChatRoomMaster.
                                    Include(_ => _.LookupChatRoomType).
                                    Include(_ => _.LookupChatRoomPrivacy).
                                    Where(_ => _.ChatRoomName.ToLower() == ChatRoomName.ToLower()).
                                    Select(_ => _).
                                    ToList();

                    if (_rooms.Any())
                    {
                        return _rooms.Select(_ => Mapper.Map<ChatRoomMaster, ChatRoomMasterDTO>(_)).FirstOrDefault();
                    }
                }
            }
            catch (Exception ex)
            {
                LogService.WriteErrorLog("ChatRoomService.GetChatRoomDetailsByName", ex);
            }

            return null;
        }

        public static RoomModalModel GetChatRoomDetailsByNameUserId(string ChatRoomName, long UserId)
        {
            try
            {
                using (var _dbContext = new MatesupEntities())
                {
                    var _room = _dbContext.GetChatRoomsDetailsByName(ChatRoomName, UserId).
                                    Select(_ => _).
                                    FirstOrDefault();

                    if (_room != null)
                    {
                        return new RoomModalModel()
                        {
                            ActiveUsers = _room.ActiveUsers.HasValue ? _room.ActiveUsers.Value : 0,
                            AlreadyMember = _room.AlreadyMember.HasValue ? _room.AlreadyMember.Value : false,
                            ChatRoomName = _room.ChatRoomName,
                            Description = _room.Description,
                            RoomPrivacy = _room.ChatRoomPrivacy,
                            RoomType = _room.ChatRoomType,
                            Id = _room.Id,
                            IsBlocked = _room.IsBlocked.HasValue ? _room.IsBlocked.Value : false,
                            Moderator = _room.Moderator.HasValue ? _room.Moderator.Value : false,
                            NeedPassword = _room.NeedPassword.HasValue ? _room.NeedPassword.Value : false,
                            PasswordProtected = _room.PasswordProtected.HasValue ? _room.PasswordProtected.Value : false,
                            RoomOwner = _room.RoomOwner.HasValue ? _room.RoomOwner.Value : false,
                            RoomOwnerId = _room.RoomOwnerId,
                            TotalUsers = _room.TotalUsers.HasValue ? _room.TotalUsers.Value : 0
                        };
                    }
                }
            }
            catch (Exception ex)
            {
                LogService.WriteErrorLog("ChatRoomService.GetChatRoomDetailsByNameUserId", ex);
            }

            return null;
        }

        public static List<UserModalModel> GetActiveUsersList()
        {
            var _list = new List<UserModalModel>();
            try
            {
                using (var _dbContext = new MatesupEntities())
                {
                    var _users = _dbContext.ActiveUsers.
                                    Include(_ => _.UserProfileMaster).
                                    Include(_ => _.UserProfileMaster.LookupGender).
                                    Include(_ => _.UserProfileMaster.LookupCountry).
                                    Include(_ => _.UserProfileMaster.LookupState).
                                    Include(_ => _.UserProfileMaster.LookupCity).
                                    Include(_ => _.UserProfileMaster.LookupRelationshipStatus).
                                    OrderByDescending(_ => _.LastActive).
                                    Select(_ => _).
                                    Take(20).
                                    ToList();

                    _list = _users.Select(_ => Mapper.Map<UserProfileMaster, UserModalModel>(_.UserProfileMaster)).ToList();
                }
            }
            catch (Exception ex)
            {
                LogService.WriteErrorLog("ChatRoomService.GetActiveUsersList", ex);
            }

            return _list;
        }

        public static List<UserModalModel> GetActiveUsersList(UserModalModel UserProfile, int Gender)
        {
            var _list = new List<UserModalModel>();
            try
            {
                using (var _dbContext = new MatesupEntities())
                {
                    var _users = _dbContext.GetActiveUsersList(
                                        UserProfile.LookupCity != null ? UserProfile.LookupCity.ID : 19210,
                                        UserProfile.LookupState != null ? UserProfile.LookupState.ID : 1659,
                                        UserProfile.LookupCountry != null ? UserProfile.LookupCountry.ID : 101,
                                        UserProfile.UserId).
                                    Join(_dbContext.UserProfileMaster.Include(_ => _.LookupGender).
                                    Include(_ => _.LookupCountry).
                                    Include(_ => _.LookupState).
                                    Include(_ => _.LookupCity).
                                    Include(_ => _.LookupRelationshipStatus), x => x.UserId, y => y.UserId, (x, y) => new { x, y }).
                                    Where(_ => Gender != 0 ? (_.y.Gender == Gender) : true).
                                    OrderBy(_ => _.x.CountryRank).
                                    ThenBy(_ => _.x.StateRank).
                                    ThenBy(_ => _.x.CityRank).
                                    ThenBy(_ => _.x.LastSeenRank).
                                    Select(_ => _).
                                    Take(20).
                                    ToList().
                                    Select(_ => new UserModalModel()
                                    {
                                        UserId = _.x.UserId,
                                        FirstName = _.x.FirstName,
                                        LastName = _.x.LastName,
                                        NickName = _.x.NickName,
                                        Description = _.x.Description,
                                        Gender = _.y.Gender,
                                        LookupCity = Mapper.Map<LookupCity, LookupCityDTO>(_.y.LookupCity),
                                        LookupCountry = Mapper.Map<LookupCountry, LookupCountryDTO>(_.y.LookupCountry),
                                        LookupState = Mapper.Map<LookupState, LookupStateDTO>(_.y.LookupState),
                                        LookupGender = Mapper.Map<LookupGender, LookupGenderDTO>(_.y.LookupGender),
                                        VerifiedUser = _.x.EmailConfirmed,
                                        Online = _.x.LastActive >= DateTime.UtcNow.AddMinutes(-15) ? true : false,
                                        Followers = _.x.Followers.HasValue ? _.x.Followers.Value : 0,
                                        Following = _.x.Following.HasValue ? _.x.Following.Value : 0,
                                        IsBlocked = _.x.IsBlocked.HasValue ? _.x.IsBlocked.Value : false,
                                        YouBlocked = _.x.YouBlocked.HasValue ? _.x.YouBlocked.Value : false,
                                        IsFollowing = _.x.IsFollowing.HasValue ? _.x.IsFollowing.Value : false
                                    }).
                                    ToList();

                    _list = _users;
                        //.Select(_ => Mapper.Map<UserProfileMaster, UserModalModel>(_)).ToList();
                }
            }
            catch (Exception ex)
            {
                LogService.WriteErrorLog("ChatRoomService.GetActiveUsersList", ex);
            }

            return _list;
        }

        public static UserModalModel GetUserDetailsByIdUserId(long UserId, long CurrentUserId)
        {
            try
            {
                using (var _dbContext = new MatesupEntities())
                {
                    var _user = _dbContext.GetUserDetails(UserId, CurrentUserId).
                                    Join(_dbContext.UserProfileMaster.Include(_ => _.LookupGender).
                                    Include(_ => _.LookupCountry).
                                    Include(_ => _.LookupState).
                                    Include(_ => _.LookupCity).
                                    Include(_ => _.LookupRelationshipStatus), x => x.UserId, y => y.UserId, (x, y) => new { x, y }).
                                    Select(_ => _).
                                    FirstOrDefault();

                    if (_user != null)
                    {
                        return new UserModalModel()
                        {
                            UserId = _user.y.UserId,
                            FirstName = _user.y.FirstName,
                            LastName = _user.y.LastName,
                            NickName = _user.y.NickName,
                            Description = _user.y.Description,
                            Gender = _user.y.Gender,
                            LookupCity = Mapper.Map<LookupCity, LookupCityDTO>(_user.y.LookupCity),
                            LookupCountry = Mapper.Map<LookupCountry, LookupCountryDTO>(_user.y.LookupCountry),
                            LookupState = Mapper.Map<LookupState, LookupStateDTO>(_user.y.LookupState),
                            LookupGender = Mapper.Map<LookupGender, LookupGenderDTO>(_user.y.LookupGender),
                            VerifiedUser = _user.x.EmailConfirmed,
                            Online = _user.x.LastActive >= DateTime.UtcNow.AddMinutes(-15) ? true : false,
                            Followers = _user.x.Followers.HasValue ? _user.x.Followers.Value : 0,
                            Following = _user.x.Following.HasValue ? _user.x.Following.Value : 0,
                            IsBlocked = _user.x.IsBlocked.HasValue ? _user.x.IsBlocked.Value : false,
                            YouBlocked = _user.x.YouBlocked.HasValue ? _user.x.YouBlocked.Value : false,
                            IsFollowing = _user.x.IsFollowing.HasValue ? _user.x.IsFollowing.Value : false
                        };
                    }
                }
            }
            catch (Exception ex)
            {
                LogService.WriteErrorLog("ChatRoomService.GetUserDetailsByIdUserId", ex);
            }

            return null;
        }

        public static UserModalModel GetMyDetailsById(long UserId)
        {
            try
            {
                using (var _dbContext = new MatesupEntities())
                {
                    var _user = _dbContext.GetUserDetails(UserId, UserId).
                                    Join(_dbContext.UserProfileMaster.Include(_ => _.LookupGender).
                                    Include(_ => _.LookupCountry).
                                    Include(_ => _.LookupState).
                                    Include(_ => _.LookupCity).
                                    Include(_ => _.LookupRelationshipStatus), x => x.UserId, y => y.UserId, (x, y) => new { x, y }).
                                    Select(_ => _).
                                    FirstOrDefault();

                    if (_user != null)
                    {
                        return new UserModalModel()
                        {
                            UserId = _user.y.UserId,
                            FirstName = _user.y.FirstName,
                            LastName = _user.y.LastName,
                            NickName = _user.y.NickName,
                            Description = _user.y.Description,
                            Gender = _user.y.Gender,
                            DOB = _user.y.DOB.HasValue ? _user.y.DOB.Value : DateTime.MinValue,
                            LookupCity = Mapper.Map<LookupCity, LookupCityDTO>(_user.y.LookupCity),
                            LookupCountry = Mapper.Map<LookupCountry, LookupCountryDTO>(_user.y.LookupCountry),
                            LookupState = Mapper.Map<LookupState, LookupStateDTO>(_user.y.LookupState),
                            LookupGender = Mapper.Map<LookupGender, LookupGenderDTO>(_user.y.LookupGender),
                            VerifiedUser = _user.x.EmailConfirmed,
                            Online = _user.x.LastActive >= DateTime.UtcNow.AddMinutes(-15) ? true : false,
                            Followers = _user.x.Followers.HasValue ? _user.x.Followers.Value : 0,
                            Following = _user.x.Following.HasValue ? _user.x.Following.Value : 0,
                            IsBlocked = _user.x.IsBlocked.HasValue ? _user.x.IsBlocked.Value : false,
                            YouBlocked = _user.x.YouBlocked.HasValue ? _user.x.YouBlocked.Value : false,
                            IsFollowing = _user.x.IsFollowing.HasValue ? _user.x.IsFollowing.Value : false
                        };
                    }
                }
            }
            catch (Exception ex)
            {
                LogService.WriteErrorLog("ChatRoomService.GetMyDetailsById", ex);
            }

            return null;
        }

        public static bool IsValidChatRoomType(int ChatRoomType)
        {
            if (ChatRoomType != (int)MatesUpConstants.ChatRoomType.MatesUpArena
                && ChatRoomType != (int)MatesUpConstants.ChatRoomType.Private)
                return true;
            return false;
        }

        public static bool ClearChatRoomMessagesByChatRoomId(long ChatRoomId)
        {
            try
            {
                using (var _dbContext = new MatesupEntities())
                {
                    var _messages = _dbContext.ChatMaster.Where(_ => _.ChatRoomId == ChatRoomId).Select(_ => _);

                    _dbContext.ChatMaster.RemoveRange(_messages);
                    _dbContext.SaveChanges();

                    return true;
                }
            }
            catch (Exception ex)
            {
                LogService.WriteErrorLog("ChatRoomService.ClearChatRoomMessagesByChatRoomId", ex);
            }

            return false;
        }

        public static bool ClearChatRoomAnnoucementsByChatRoomId(long ChatRoomId)
        {
            try
            {
                using (var _dbContext = new MatesupEntities())
                {
                    var _messages = _dbContext.MegaPhoneMaster.Where(_ => _.ChatRoomId == ChatRoomId).Select(_ => _);

                    _dbContext.MegaPhoneMaster.RemoveRange(_messages);
                    _dbContext.SaveChanges();

                    return true;
                }
            }
            catch (Exception ex)
            {
                LogService.WriteErrorLog("ChatRoomService.ClearChatRoomAnnoucementsByChatRoomId", ex);
            }

            return false;
        }

        public static ChatRoomAccessModel ChatRoomUserAccessByChatRoomId(long ChatRoomId, long UserId)
        {
            var _result = new ChatRoomAccessModel();

            _result.ChatRoomId = ChatRoomId;
            _result.IsActiveUser = IsActiveChatRoomUserByChatRoomId(ChatRoomId, UserId);
            _result.IsRoomOwner = IsChatRoomOwnerByChatRoomId(ChatRoomId, UserId);

            return _result;
        }

        public static void UpdateChatRoomLastseenByChatRoomId(long ChatRoomId, long UserId)
        {
            try
            {
                using (var _dbContext = new MatesupEntities())
                {
                    var _lastSeen = _dbContext.ChatRoomUserMapping.Where(_ => _.ChatRoomId == ChatRoomId && _.UserId == UserId).Select(_ => _).FirstOrDefault();

                    if(_lastSeen != null)
                    {
                        _lastSeen.LastSeen = DateTime.UtcNow;
                    }
                    else
                    {
                        _lastSeen = new ChatRoomUserMapping()
                        {
                            ChatRoomId = ChatRoomId,
                            LastSeen = DateTime.UtcNow,
                            UserId = UserId
                        };
                        _dbContext.ChatRoomUserMapping.Add(_lastSeen);
                    }

                    _dbContext.SaveChanges();
                }
            }
            catch (Exception ex)
            {
                LogService.WriteErrorLog("ChatRoomService.ClearChatRoomMessagesByChatRoomId", ex);
            }
        }

        public static List<PrivateChatRoomModel> GetMessageNotifications(long UserId, int Paging)
        {
            var _result = new List<PrivateChatRoomModel>();

            try
            {
                using (var _dbContext = new MatesupEntities())
                {
                    DateTime lastNotificationTime = DateTime.UtcNow.AddDays(-1);
                    var _userActivity = _dbContext.ActiveUsers.Where(_ => _.UserId == UserId).FirstOrDefault();

                    if (_userActivity != null)
                    {
                        lastNotificationTime = _userActivity.LastNotification != null ? _userActivity.LastNotification :
                                    (_userActivity.LastActive != null ? _userActivity.LastActive :
                                    (_userActivity.LastLogin != null ? _userActivity.LastLogin : DateTime.UtcNow.AddDays(-1)));
                    }

                    var _chatRooms = _dbContext.GetMyPrivateChatRoomsList(UserId).
                                Where(_ => _.NewMessagesCount > 0
                                    && _.LastMessageOn > lastNotificationTime).
                                OrderByDescending(_ => _.LastMessageOn).
                                Select(_ => _).
                                Take(Paging).
                                ToList().
                                Select(_ => new PrivateChatRoomModel()
                                {
                                    ChatRoomId = _.Id,
                                    LastMessageOn = _.LastMessageOn,
                                    NewMessageCount = _.NewMessagesCount.HasValue ? _.NewMessagesCount.Value : 0,
                                    RoomName = _.RoomDisplayName
                                }).
                                ToList();

                    _result = _chatRooms.ToList();
                }
            }
            catch (Exception ex)
            {
                LogService.WriteErrorLog("ChatRoomService.GetMessageNotifications", ex);
            }

            return _result;
        }

        public static bool BlockChatRoomUser(long ChatRoomId, long UserId, long BlockedBy)
        {
            try
            {
                using (var _dbContext = new MatesupEntities())
                {
                    if(!_dbContext.ChatRoomBlockedUsers.Where(_ => _.ChatRoomId == ChatRoomId && _.BlockedUserId == UserId).Select(_ => _).Any())
                    {
                        _dbContext.ChatRoomBlockedUsers.Add(new ChatRoomBlockedUsers()
                        {
                            BlockedBy = BlockedBy,
                            BlockedUserId = UserId,
                            BlockedOn = DateTime.UtcNow,
                            ChatRoomId = ChatRoomId
                        });

                        _dbContext.SaveChanges();
                    }

                    return true;
                }
            }
            catch (Exception ex)
            {
                LogService.WriteErrorLog("ChatRoomService.BlockChatRoomUser", ex);
            }

            return false;
        }

        public static bool UnBlockChatRoomUser(long ChatRoomId, long UserId, long BlockedBy)
        {
            try
            {
                using (var _dbContext = new MatesupEntities())
                {
                    var _blocked = _dbContext.ChatRoomBlockedUsers.Where(_ => _.ChatRoomId == ChatRoomId && _.BlockedUserId == UserId).Select(_ => _).FirstOrDefault();

                    if (_blocked != null)
                    {
                        _dbContext.ChatRoomBlockedUsers.Remove(_blocked);
                        _dbContext.SaveChanges();
                    }

                    return true;
                }
            }
            catch (Exception ex)
            {
                LogService.WriteErrorLog("ChatRoomService.UnBlockChatRoomUser", ex);
            }

            return false;
        }

        public static bool AddChatRoomUser(long ChatRoomId, long UserId)
        {
            try
            {
                using (var _dbContext = new MatesupEntities())
                {
                    var _blocked = _dbContext.ChatRoomUserMapping.Where(_ => _.ChatRoomId == ChatRoomId && _.UserId == UserId).Select(_ => _).FirstOrDefault();

                    if (_blocked == null)
                    {
                        _dbContext.ChatRoomUserMapping.Add(new ChatRoomUserMapping()
                        {
                            ChatRoomId = ChatRoomId,
                            LastSeen = DateTime.UtcNow,
                            UserId = UserId
                        });
                        _dbContext.SaveChanges();

                        return true;
                    }
                }
            }
            catch (Exception ex)
            {
                LogService.WriteErrorLog("ChatRoomService.AddChatRoomUser", ex);
            }

            return false;
        }

        public static List<UserModalModel> GetUsersList(UserModalModel UserProfile, UserSearchModel search, int Paging)
        {
            var _list = new List<UserModalModel>();
            try
            {
                using (var _dbContext = new MatesupEntities())
                {
                    var _onlineTime = DateTime.UtcNow.AddMinutes(-15);

                    var _users = _dbContext.GetActiveUsersList(
                                        UserProfile.LookupCity != null ? UserProfile.LookupCity.ID : 19210,
                                        UserProfile.LookupState != null ? UserProfile.LookupState.ID : 1659,
                                        UserProfile.LookupCountry != null ? UserProfile.LookupCountry.ID : 101,
                                        UserProfile.UserId).
                                    Where(_ => (search.Gender != 0 ? _.Gender == search.Gender : true)
                                        && (search.OnlyVerifiedUsers ? _.EmailConfirmed : true)
                                        && (search.OnlyOnline ? _.LastActive >= _onlineTime : true)
                                        && (search.SearchTerm != null && search.SearchTerm != "" ? _.NickName.Contains(search.SearchTerm) : true)).
                                    Join(_dbContext.UserProfileMaster.Include(_ => _.LookupGender).
                                    Include(_ => _.LookupCountry).
                                    Include(_ => _.LookupState).
                                    Include(_ => _.LookupCity).
                                    Include(_ => _.LookupRelationshipStatus), x => x.UserId, y => y.UserId, (x, y) => new { x, y }).
                                    OrderBy(_ => _.x.CountryRank).
                                    ThenBy(_ => _.x.StateRank).
                                    ThenBy(_ => _.x.CityRank).
                                    ThenBy(_ => _.x.LastSeenRank).
                                    Select(_ => _).
                                    Take(Paging).
                                    ToList().
                                    Select(_ => new UserModalModel()
                                    {
                                        UserId = _.x.UserId,
                                        FirstName = _.x.FirstName,
                                        LastName = _.x.LastName,
                                        NickName = _.x.NickName,
                                        Description = _.x.Description,
                                        Gender = _.y.Gender,
                                        LookupCity = Mapper.Map<LookupCity, LookupCityDTO>(_.y.LookupCity),
                                        LookupCountry = Mapper.Map<LookupCountry, LookupCountryDTO>(_.y.LookupCountry),
                                        LookupState = Mapper.Map<LookupState, LookupStateDTO>(_.y.LookupState),
                                        LookupGender = Mapper.Map<LookupGender, LookupGenderDTO>(_.y.LookupGender),
                                        VerifiedUser = _.x.EmailConfirmed,
                                        Online = _.x.LastActive >= DateTime.UtcNow.AddMinutes(-15) ? true : false,
                                        Followers = _.x.Followers.HasValue ? _.x.Followers.Value : 0,
                                        Following = _.x.Following.HasValue ? _.x.Following.Value : 0,
                                        IsBlocked = _.x.IsBlocked.HasValue ? _.x.IsBlocked.Value : false,
                                        YouBlocked = _.x.YouBlocked.HasValue ? _.x.YouBlocked.Value : false,
                                        IsFollowing = _.x.IsFollowing.HasValue ? _.x.IsFollowing.Value : false
                                    }).
                                    ToList();

                    _list = _users;
                    //.Select(_ => Mapper.Map<UserProfileMaster, UserModalModel>(_)).ToList();
                }
            }
            catch (Exception ex)
            {
                LogService.WriteErrorLog("ChatRoomService.GetActiveUsersList", ex);
            }

            return _list;
        }

        public static List<RoomModalModel> GetRoomsList(RoomSearchModel search, int paging, long UserId)
        {
            var _result = new List<RoomModalModel>();

            try
            {
                using (var _dbContext = new MatesupEntities())
                {
                    var _chatRooms = _dbContext.GetSearchChatRoomsList(UserId).
                                Where(_ => _.IsActive && !_.IsBlocked.Value
                                    && (search.SearchTerm != null && search.SearchTerm != "" ? _.ChatRoomName.Contains(search.SearchTerm) : true)
                                    && (search.SkipAlreadyJoined ? (_.AlreadyMember.HasValue ? !_.AlreadyMember.Value : true) : true)
                                    && (search.SkipAlreadyOwned ? (_.RoomOwner.HasValue ? !_.RoomOwner.Value : true) : true)).
                                Select(_ => _).
                                OrderByDescending(_ => _.ActiveUsers).
                                ThenByDescending(_ => _.TotalUsers).
                                Take(paging).
                                ToList().
                                Select(_ => new RoomModalModel()
                                {
                                    ActiveUsers = _.ActiveUsers.HasValue ? _.ActiveUsers.Value : 0,
                                    ChatRoomName = _.ChatRoomName,
                                    Description = _.Description,
                                    RoomPrivacy = _.ChatRoomPrivacy,
                                    RoomType = _.ChatRoomType,
                                    Id = _.Id,
                                    NeedPassword = _.NeedPassword.HasValue ? _.NeedPassword.Value : false,
                                    PasswordProtected = _.PasswordProtected.HasValue ? _.PasswordProtected.Value : false,
                                    RoomOwnerId = _.RoomOwnerId,
                                    TotalUsers = _.TotalUsers.HasValue ? _.TotalUsers.Value : 0,
                                    AlreadyMember = _.AlreadyMember.HasValue ? _.AlreadyMember.Value : false,
                                    IsBlocked = _.IsBlocked.HasValue ? _.IsBlocked.Value : false,
                                    Moderator = _.Moderator.HasValue ? _.Moderator.Value : false,
                                    RoomOwner = _.RoomOwner.HasValue ? _.RoomOwner.Value : false
                                }).
                                ToList();

                    _result = _chatRooms;
                }
            }
            catch (Exception ex)
            {
                LogService.WriteErrorLog("ChatRoomService.GetRoomsList", ex);
            }

            return _result;
        }
    }
}