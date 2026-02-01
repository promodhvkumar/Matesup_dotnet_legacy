using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

using Microsoft.AspNet.Identity;
using System.Text.RegularExpressions;

using Iprogs.Matesup.Models;
using Iprogs.Matesup.ExchangeProviderAPI.Models;

using HtmlAgilityPack;
using Newtonsoft.Json;
using AutoMapper;

namespace Iprogs.Matesup.ExchangeProviderAPI.Controllers
{
    [Authorize]
    public class ChatController : Controller
    {
        // GET: Chat
        public ActionResult MyChats()
        {
            UserService.UpdateLastActiveByUserId(ContextService.UserId);
            return View();
        }

        public ActionResult MyRooms()
        {
            UserService.UpdateLastActiveByUserId(ContextService.UserId);
            return View();
        }

        public ActionResult Search()
        {
            UserService.UpdateLastActiveByUserId(ContextService.UserId);
            return View();
        }

        [OutputCache(Duration = 1440, Location = System.Web.UI.OutputCacheLocation.ServerAndClient, NoStore = false, VaryByParam = "*")]
        public FileResult Attachment(string Id)
        {
            try
            {
                var _attachment = ChatService.GetAttachment(Id);

                if (_attachment != null)
                {
                    return File(_attachment.Attachment, "image/jpeg", _attachment.AttachmentName + _attachment.FileExtn);
                }
            }
            catch (Exception ex)
            {
                LogService.WriteErrorLog("ChatController.Attachment", ex);
            }

            return null;
        }

        [HttpPost, ValidateInput(false)]
        public JsonResult NewMessage(ChatMessageModel message)
        {
            try
            {
                UserService.UpdateLastActiveByUserId(ContextService.UserId);
                if (message != null && message.Message != null)
                {
                    if (!ChatRoomService.IsActiveChatRoomUserByChatRoomId(message.ChatRoomId, ContextService.UserId))
                    {
                        return Json(new { status = "Failure", responseText = "You're not an active Member of the ChatRoom!" }, JsonRequestBehavior.AllowGet);
                    }

                    if (message.Message.Length > 204800)
                    {
                        return Json(new { status = "Failure", responseText = "Content size Exceeded the Limit!" }, JsonRequestBehavior.AllowGet);
                    }

                    var _message = new ChatMasterDTO();
                    _message.ChatRoomId = message.ChatRoomId;
                    _message.Message = message.Message;
                    _message.MessageType = 1;
                    _message.SentOn = DateTime.UtcNow;
                    _message.UserId = ContextService.UserId;

                    var _result = ChatService.SaveChatMessage(_message);

                    if (_result)
                    {
                        return Json(new { status = "Success", responseText = "Message sent successfully!" }, JsonRequestBehavior.AllowGet);
                    }
                }
                else
                {
                    return Json(new { status = "Failure", responseText = "Invalid Message!" }, JsonRequestBehavior.AllowGet);
                }
            }
            catch (Exception ex)
            {
                LogService.WriteErrorLog("ChatController.NewMessage", ex);
            }

            return Json(new { status = "Failure", responseText = "Error Occurred!" }, JsonRequestBehavior.AllowGet);
        }

        [HttpPost, ValidateInput(false)]
        public JsonResult NewPrivateMessage(ChatMessageModel message)
        {
            try
            {
                UserService.UpdateLastActiveByUserId(ContextService.UserId);
                if (message != null && message.Message != null)
                {
                    if (!ChatRoomService.IsActivePrivateChatRoomUserByChatRoomId(message.ChatRoomId, ContextService.UserId))
                    {
                        return Json(new { status = "Failure", responseText = "You're not an active Member of the ChatRoom!" }, JsonRequestBehavior.AllowGet);
                    }

                    if (message.Message.Length > 204800)
                    {
                        return Json(new { status = "Failure", responseText = "Content size Exceeded the Limit!" }, JsonRequestBehavior.AllowGet);
                    }

                    var _message = new ChatMasterDTO();
                    _message.ChatRoomId = message.ChatRoomId;
                    _message.Message = message.Message;
                    _message.MessageType = 1;
                    _message.SentOn = DateTime.UtcNow;
                    _message.UserId = ContextService.UserId;

                    var _result = ChatService.SaveChatMessage(_message);

                    if (_result)
                    {
                        return Json(new { status = "Success", responseText = "Message sent successfully!" }, JsonRequestBehavior.AllowGet);
                    }
                }
                else
                {
                    return Json(new { status = "Failure", responseText = "Invalid Message!" }, JsonRequestBehavior.AllowGet);
                }
            }
            catch (Exception ex)
            {
                LogService.WriteErrorLog("ChatController.NewPrivateMessage", ex);
            }

            return Json(new { status = "Failure", responseText = "Error Occurred!" }, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public JsonResult GetMyConversations(int Paging, string SearchTerm)
        {
            try
            {
                var _userId = ContextService.UserId;

                var _chatRooms = ChatRoomService.GetMyPrivateChatRooms(_userId, Paging, string.IsNullOrWhiteSpace(SearchTerm) ? null : SearchTerm);

                if (_chatRooms != null && _chatRooms.Any())
                {
                    return Json(new { status = "Success", MyChatsList = JsonConvert.SerializeObject(_chatRooms) }, JsonRequestBehavior.AllowGet);
                }
            }
            catch (Exception ex)
            {
                LogService.WriteErrorLog("ChatController.GetMyConversations", ex);
            }

            return Json(new { status = "Failure", responseText = "Error Occurred" }, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public JsonResult GetConversationwithUser(long UserId)
        {
            try
            {
                var _senderId = ContextService.UserId;

                if (_senderId == UserId)
                {
                    return Json(new { status = "Failure", responseText = "Error Occurred" }, JsonRequestBehavior.AllowGet);
                }

                var _chatRoom = ChatService.GetPrivateChatRoomBySenderReceiverId(_senderId, UserId);

                if (_chatRoom == null)
                {
                    _chatRoom = new ChatRoomMasterDTO();
                    _chatRoom.ChatRoomName = DateTime.UtcNow.ToString("ddMMyyyyhhmmssfff") + "_" + _senderId.ToString() + "_" + UserId.ToString();
                    _chatRoom.RoomOwnerId = _senderId;
                    _chatRoom.CreatedBy = _senderId;
                    _chatRoom.CreatedOn = DateTime.UtcNow;
                    _chatRoom.ChatRoomPrivacy = (int)MatesUpConstants.ChatRoomPrivacy.Private;
                    _chatRoom.ChatRoomType = (int)MatesUpConstants.ChatRoomType.Private;
                    _chatRoom.IsActive = true;
                    _chatRoom.LastMessageOn = DateTime.UtcNow;

                    _chatRoom.ChatRoomUserMapping = new List<ChatRoomUserMappingDTO>();
                    _chatRoom.ChatRoomUserMapping.Add(new ChatRoomUserMappingDTO()
                    {
                        UserId = _senderId,
                        LastSeen = DateTime.UtcNow
                    });
                    _chatRoom.ChatRoomUserMapping.Add(new ChatRoomUserMappingDTO()
                    {
                        UserId = UserId,
                        LastSeen = null
                    });

                    _chatRoom = ChatRoomService.CreatePrivateChatRoom(_chatRoom);

                    return Json(new { status = "Success", ChatRoomId = _chatRoom.Id }, JsonRequestBehavior.AllowGet);
                }
                else
                {
                    return Json(new { status = "Success", ChatRoomId = _chatRoom.Id }, JsonRequestBehavior.AllowGet);
                }
            }
            catch (Exception ex)
            {
                LogService.WriteErrorLog("ChatController.GetConversationwithUser", ex);
            }

            return Json(new { status = "Failure", responseText = "Error Occurred" }, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public JsonResult GetPrivateChatRoomMessages(long ChatRoomId, int Paging)
        {
            try
            {
                if (ChatRoomService.IsActivePrivateChatRoomUserByChatRoomId(ChatRoomId, ContextService.UserId))
                {
                    ChatRoomService.UpdateChatRoomLastseenByChatRoomId(ChatRoomId, ContextService.UserId);
                    var _messages = ChatService.GetChatMessagesByChatRoomId(ChatRoomId, Paging);

                    return Json(new { status = "Success", Messages = JsonConvert.SerializeObject(_messages) }, JsonRequestBehavior.AllowGet);
                }
                else
                {
                    return Json(new { status = "Failure", responseText = "You're not allowed to this Conversation!" }, JsonRequestBehavior.AllowGet);
                }
            }
            catch (Exception ex)
            {
                LogService.WriteErrorLog("ChatController.GetPrivateChatRoomMessages", ex);
            }

            return Json(new { status = "Failure", responseText = "Error Occurred" }, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public JsonResult GetChatRoomMessages(long ChatRoomId, int Paging)
        {
            try
            {
                if (ChatRoomService.IsActiveChatRoomUserByChatRoomId(ChatRoomId, ContextService.UserId))
                {
                    ChatRoomService.UpdateChatRoomLastseenByChatRoomId(ChatRoomId, ContextService.UserId);
                    var _messages = ChatService.GetChatMessagesByChatRoomId(ChatRoomId, Paging);

                    return Json(new { status = "Success", Messages = JsonConvert.SerializeObject(_messages) }, JsonRequestBehavior.AllowGet);
                }
                else if (ChatRoomService.CanUserJoinChatRoomByChatRoomId(ChatRoomId, ContextService.UserId))
                {
                    if (ChatRoomService.JoinChatRoomId(ChatRoomId, ContextService.UserId))
                    {
                        ChatRoomService.UpdateChatRoomLastseenByChatRoomId(ChatRoomId, ContextService.UserId);
                    }
                    return Json(new { status = "Success", Messages = JsonConvert.SerializeObject(new List<ChatMessagesModel>()) }, JsonRequestBehavior.AllowGet);
                }
            }
            catch (Exception ex)
            {
                LogService.WriteErrorLog("ChatController.GetChatRoomMessages", ex);
            }

            return Json(new { status = "Failure", responseText = "Error Occurred" }, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public JsonResult GetNewChatRoomMessages(long ChatRoomId, long Last)
        {
            try
            {
                if (ChatRoomService.IsActiveChatRoomUserByChatRoomId(ChatRoomId, ContextService.UserId))
                {
                    var _messages = ChatService.GetNewChatMessagesByChatRoomId(ChatRoomId, Last);

                    return Json(new { status = "Success", Messages = JsonConvert.SerializeObject(_messages) }, JsonRequestBehavior.AllowGet);
                }
            }
            catch (Exception ex)
            {
                LogService.WriteErrorLog("ChatController.GetNewChatRoomMessages", ex);
            }

            return Json(new { status = "Failure", responseText = "Error Occurred" }, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public JsonResult GetNewPrivateChatRoomMessages(long ChatRoomId, long Last)
        {
            try
            {
                if (ChatRoomService.IsActivePrivateChatRoomUserByChatRoomId(ChatRoomId, ContextService.UserId))
                {
                    var _messages = ChatService.GetNewChatMessagesByChatRoomId(ChatRoomId, Last);

                    return Json(new { status = "Success", Messages = JsonConvert.SerializeObject(_messages) }, JsonRequestBehavior.AllowGet);
                }
            }
            catch (Exception ex)
            {
                LogService.WriteErrorLog("ChatController.GetNewPrivateChatRoomMessages", ex);
            }

            return Json(new { status = "Failure", responseText = "Error Occurred" }, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        public JsonResult NewChatRoom(NewChatRoomModel NewChatRoom)
        {
            try
            {
                if (!ChatRoomService.IsValidChatRoomType(NewChatRoom.ChatRoomType))
                {
                    return Json(new { status = "Failure", responseText = "Invalid Room Type!" }, JsonRequestBehavior.AllowGet);
                }

                var regexExp = "^[0-9a-zA-Z]+$";

                if (string.IsNullOrWhiteSpace(NewChatRoom.ChatRoomName)
                    || !Regex.Match(NewChatRoom.ChatRoomName, regexExp).Success)
                {
                    return Json(new { status = "Failure", responseText = "Invalid Room Name!" }, JsonRequestBehavior.AllowGet);
                }

                var _ownerId = ContextService.UserId;

                var _newChatRoom = new ChatRoomMasterDTO();

                if (NewChatRoom.ChatRoomId == 0)
                {
                    _newChatRoom = ChatRoomService.GetChatRoomByChatRoomName(NewChatRoom.ChatRoomName);
                }
                else
                {
                    _newChatRoom = ChatRoomService.GetChatRoomDetailsById(NewChatRoom.ChatRoomId);
                }

                if (_newChatRoom != null)
                {
                    if (ChatRoomService.IsChatRoomOwnerByChatRoomId(_newChatRoom.Id, _ownerId))
                    {
                        _newChatRoom.Id = NewChatRoom.ChatRoomId;
                    }
                    else
                    {
                        return Json(new { status = "Failure", responseText = "Room name already taken!" }, JsonRequestBehavior.AllowGet);
                    }
                }
                else
                {
                    _newChatRoom = new ChatRoomMasterDTO();
                    _newChatRoom.LastMessageOn = DateTime.UtcNow;

                    _newChatRoom.ChatRoomUserMapping = new List<ChatRoomUserMappingDTO>();
                    _newChatRoom.ChatRoomUserMapping.Add(new ChatRoomUserMappingDTO()
                    {
                        UserId = _ownerId,
                        LastSeen = DateTime.UtcNow
                    });
                }

                _newChatRoom.ChatRoomName = NewChatRoom.ChatRoomName;
                _newChatRoom.Description = NewChatRoom.Description;
                _newChatRoom.RoomOwnerId = _ownerId;
                _newChatRoom.CreatedBy = _ownerId;
                _newChatRoom.CreatedOn = DateTime.UtcNow;
                _newChatRoom.ChatRoomPrivacy = NewChatRoom.ChatRoomPrivacy;
                _newChatRoom.ChatRoomType = NewChatRoom.ChatRoomType;
                _newChatRoom.IsActive = true;
                if (NewChatRoom.ChatRoomType == (int)MatesUpConstants.ChatRoomType.Group)
                {
                    _newChatRoom.PasswordHash = new PasswordHasher().HashPassword(NewChatRoom.Password);
                }
                else
                {
                    _newChatRoom.PasswordHash = null;
                }

                if (!string.IsNullOrWhiteSpace(NewChatRoom.Password))
                {
                    _newChatRoom.PasswordChangedOn = DateTime.UtcNow;
                }
                else
                {
                    _newChatRoom.PasswordChangedOn = null;
                }

                _newChatRoom = ChatRoomService.CreateChatRoom(_newChatRoom);

                if (_newChatRoom.ChatRoomType == (int)MatesUpConstants.ChatRoomType.Public
                    && _newChatRoom.ChatRoomPrivacy == (int)MatesUpConstants.ChatRoomPrivacy.Public)
                {
                    UserService.UserArenaCreationAnnouncement(ContextService.UserId, _newChatRoom.Id);
                }

                if (NewChatRoom.ChatRoomId != 0)
                {
                    return Json(new
                    {
                        status = "Success",
                        responseText = "Arena Details has been udpated successfully!"
                    }, JsonRequestBehavior.AllowGet);
                }
                else
                {
                    return Json(new
                    {
                        status = "Success",
                        responseText = "New Arena has been created successfully!"
                    }, JsonRequestBehavior.AllowGet);
                }
            }
            catch (Exception ex)
            {
                LogService.WriteErrorLog("ChatController.NewChatRoom", ex);
            }

            return Json(new { status = "Failure", responseText = "Error Occurred" }, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public JsonResult GetMyOwnChatRooms()
        {
            try
            {
                var _chatRooms = ChatRoomService.GetMyOwnChatRooms(ContextService.UserId);

                return Json(new { status = "Success", MyOwnChatRooms = _chatRooms }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                LogService.WriteErrorLog("ChatController.GetMyOwnChatRooms", ex);
            }

            return Json(new { status = "Failure", responseText = "Error Occurred" }, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public JsonResult GetMyJoinedChatRooms()
        {
            try
            {
                var _chatRooms = ChatRoomService.GetMyJoinedChatRooms(ContextService.UserId);

                return Json(new { status = "Success", MyJoinedChatRooms = _chatRooms }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                LogService.WriteErrorLog("ChatController.GetMyJoinedChatRooms", ex);
            }

            return Json(new { status = "Failure", responseText = "Error Occurred" }, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public JsonResult GetPublicChatRooms()
        {
            try
            {
                var _chatRooms = ChatRoomService.GetPublicChatRooms(ContextService.UserId, 50);

                return Json(new { status = "Success", PublicChatRooms = _chatRooms }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                LogService.WriteErrorLog("ChatController.GetPublicChatRooms", ex);
            }

            return Json(new { status = "Failure", responseText = "Error Occurred" }, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public JsonResult GetTrendingChatRooms()
        {
            try
            {
                var _chatRooms = ChatRoomService.GetTrendingChatRooms(ContextService.UserId, 20);

                return Json(new { status = "Success", PublicChatRooms = _chatRooms }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                LogService.WriteErrorLog("ChatController.GetPublicChatRooms", ex);
            }

            return Json(new { status = "Failure", responseText = "Error Occurred" }, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public JsonResult GetChatRoomDetailsById(long ChatRoomId)
        {
            try
            {
                var _roomDetails = ChatRoomService.GetChatRoomDetailsByIdUserId(ChatRoomId, ContextService.UserId);

                if (_roomDetails != null)
                {
                    return Json(new { status = "Success", ChatRoomDetails = _roomDetails }, JsonRequestBehavior.AllowGet);
                }
            }
            catch (Exception ex)
            {
                LogService.WriteErrorLog("ChatController.GetChatRoomDetailsById", ex);
            }

            return Json(null, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public JsonResult GetChatRoomDetailsByName(string ChatRoomName)
        {
            try
            {
                var _roomDetails = ChatRoomService.GetChatRoomDetailsByNameUserId(ChatRoomName, ContextService.UserId);

                if (_roomDetails != null)
                {
                    return Json(new { status = "Success", ChatRoomDetails = _roomDetails }, JsonRequestBehavior.AllowGet);
                }
            }
            catch (Exception ex)
            {
                LogService.WriteErrorLog("ChatController.GetChatRoomDetailsByName", ex);
            }

            return Json(null, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        public JsonResult ValidatePasswordById(long ChatRoomId, TextModel password)
        {
            try
            {
                var _roomDetails = ChatRoomService.GetChatRoomDetailsById(ChatRoomId);

                if (_roomDetails != null
                    && !string.IsNullOrWhiteSpace(_roomDetails.PasswordHash)
                    && !string.IsNullOrWhiteSpace(password.Content))
                {
                    var _result = new PasswordHasher().VerifyHashedPassword(_roomDetails.PasswordHash, password.Content);
                    if (_result == PasswordVerificationResult.Success)
                    {
                        ChatRoomService.UpdateChatRoomLastseenByChatRoomId(_roomDetails.Id, ContextService.UserId);
                        return Json(new
                        {
                            status = "Success",
                            Validation = true,
                        }, JsonRequestBehavior.AllowGet);
                    }
                    else
                    {
                        return Json(new
                        {
                            status = "Success",
                            Validation = false,
                        }, JsonRequestBehavior.AllowGet);
                    }
                }
                else
                {
                    return Json(new
                    {
                        status = "Success",
                        Validation = false,
                    }, JsonRequestBehavior.AllowGet);
                }
            }
            catch (Exception ex)
            {
                LogService.WriteErrorLog("ChatController.ValidatePasswordById", ex);
            }

            return Json("", JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public JsonResult GetChatRoomMembers(long ChatRoomId)
        {
            try
            {
                if (ChatRoomService.IsActiveChatRoomUserByChatRoomId(ChatRoomId, ContextService.UserId)
                        || ChatRoomService.IsChatRoomOwnerByChatRoomId(ChatRoomId, ContextService.UserId))
                {
                    var _users = ChatRoomService.GetChatRoomUsersByChatRoomId(ChatRoomId);

                    return Json(new { status = "Success", Members = JsonConvert.SerializeObject(_users) }, JsonRequestBehavior.AllowGet);
                }
            }
            catch (Exception ex)
            {
                LogService.WriteErrorLog("ChatController.GetChatRoomMembers", ex);
            }

            return Json(new { status = "Failure", responseText = "Error Occurred!" }, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public JsonResult GetUserDetailsById(long UserId)
        {
            try
            {
                var _userDetails = ChatRoomService.GetUserDetailsByIdUserId(UserId, ContextService.UserId);

                if (_userDetails != null)
                {
                    return Json(new { status = "Success", UserDetails = _userDetails }, JsonRequestBehavior.AllowGet);
                }
            }
            catch (Exception ex)
            {
                LogService.WriteErrorLog("ChatController.GetUserDetailsById", ex);
            }

            return Json(null, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public JsonResult ClearChatRoomMessages(long ChatRoomId)
        {
            try
            {
                if (ChatRoomService.IsChatRoomOwnerByChatRoomId(ChatRoomId, ContextService.UserId))
                {
                    ChatRoomService.ClearChatRoomMessagesByChatRoomId(ChatRoomId);
                    return Json(new { status = "Success" }, JsonRequestBehavior.AllowGet);
                }
                else
                {
                    return Json(new { status = "Failure", responseText = "Not Authorized!" }, JsonRequestBehavior.AllowGet);
                }
            }
            catch (Exception ex)
            {
                LogService.WriteErrorLog("ChatController.ClearChatRoomMessages", ex);
            }

            return Json(new { status = "Failure", responseText = "Error Occurred!" }, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public JsonResult ClearChatRoomAnnouncements(long ChatRoomId)
        {
            try
            {
                if (ChatRoomService.IsChatRoomOwnerByChatRoomId(ChatRoomId, ContextService.UserId))
                {
                    ChatRoomService.ClearChatRoomAnnoucementsByChatRoomId(ChatRoomId);
                    return Json(new { status = "Success" }, JsonRequestBehavior.AllowGet);
                }
                else
                {
                    return Json(new { status = "Failure", responseText = "Not Authorized!" }, JsonRequestBehavior.AllowGet);
                }
            }
            catch (Exception ex)
            {
                LogService.WriteErrorLog("ChatController.ClearChatRoomAnnouncements", ex);
            }

            return Json(new { status = "Failure", responseText = "Error Occurred!" }, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public JsonResult ChatRoomUserAccess(long ChatRoomId)
        {
            try
            {
                var _result = ChatRoomService.ChatRoomUserAccessByChatRoomId(ChatRoomId, ContextService.UserId);

                return Json(new { status = "Success", UserAccess = _result }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                LogService.WriteErrorLog("ChatController.ChatRoomUserAccess", ex);
            }

            return Json(new { status = "Failure", responseText = "Error Occurred!" }, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public JsonResult GetChatRoomAnnouncements(long ChatRoomId, int Paging)
        {
            try
            {
                var _messages = ChatService.GetAnnouncementsByChatRoomId(ChatRoomId, Paging);

                return Json(new { status = "Success", Announcements = JsonConvert.SerializeObject(_messages) }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                LogService.WriteErrorLog("ChatController.GetChatRoomAnnouncements", ex);
            }

            return Json(new { status = "Failure", responseText = "Error Occurred!" }, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public JsonResult GetNewChatRoomAnnouncements(long ChatRoomId, long last)
        {
            try
            {
                var _messages = ChatService.GetNewAnnoucementsByChatRoomId(ChatRoomId, last);

                return Json(new { status = "Success", Announcements = JsonConvert.SerializeObject(_messages) }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                LogService.WriteErrorLog("ChatController.GetNewChatRoomAnnouncements", ex);
            }

            return Json(new { status = "Failure", responseText = "Error Occurred!" }, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public JsonResult ChatRoomBlockUser(long ChatRoomId, long UserId)
        {
            try
            {
                if (ChatRoomService.IsChatRoomOwnerByChatRoomId(ChatRoomId, ContextService.UserId) &&
                    (ChatRoomService.BlockChatRoomUser(ChatRoomId, UserId, ContextService.UserId)))
                {
                    return Json(new { status = "Success" }, JsonRequestBehavior.AllowGet);
                }
            }
            catch (Exception ex)
            {
                LogService.WriteErrorLog("ChatController.ChatRoomBlockUser", ex);
            }

            return Json(new { status = "Failure", responseText = "Error Occurred!" }, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public JsonResult ChatRoomUnBlockUser(long ChatRoomId, long UserId)
        {
            try
            {
                if (ChatRoomService.IsChatRoomOwnerByChatRoomId(ChatRoomId, ContextService.UserId) &&
                    (ChatRoomService.UnBlockChatRoomUser(ChatRoomId, UserId, ContextService.UserId)))
                {
                    return Json(new { status = "Success" }, JsonRequestBehavior.AllowGet);
                }
            }
            catch (Exception ex)
            {
                LogService.WriteErrorLog("ChatController.ChatRoomBlockUser", ex);
            }

            return Json(new { status = "Failure", responseText = "Error Occurred!" }, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public JsonResult PrivateRoomBlockUser(long ChatRoomId)
        {
            try
            {
                if (ChatRoomService.IsActivePrivateChatRoomUserByChatRoomId(ChatRoomId, ContextService.UserId))
                {
                    var _member = ChatRoomService.GetChatRoomUsersByChatRoomId(ChatRoomId).Where(_ => _.UserId != ContextService.UserId).Select(_ => _).FirstOrDefault();

                    if (_member != null && (ChatRoomService.BlockChatRoomUser(ChatRoomId, _member.UserId, ContextService.UserId)))
                    {
                        return Json(new { status = "Success" }, JsonRequestBehavior.AllowGet);
                    }
                }
            }
            catch (Exception ex)
            {
                LogService.WriteErrorLog("ChatController.PrivateRoomBlockUser", ex);
            }

            return Json(new { status = "Failure", responseText = "Error Occurred!" }, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public JsonResult PrivateRoomUnBlockUser(long ChatRoomId)
        {
            try
            {
                if (ChatRoomService.IsActivePrivateChatRoomUserByChatRoomId(ChatRoomId, ContextService.UserId))
                {
                    var _member = ChatRoomService.GetChatRoomUsersByChatRoomId(ChatRoomId).Where(_ => _.UserId != ContextService.UserId).Select(_ => _).FirstOrDefault();

                    if (_member != null && (ChatRoomService.UnBlockChatRoomUser(ChatRoomId, _member.UserId, ContextService.UserId)))
                    {
                        return Json(new { status = "Success" }, JsonRequestBehavior.AllowGet);
                    }
                }
            }
            catch (Exception ex)
            {
                LogService.WriteErrorLog("ChatController.ChatRoomBlockUser", ex);
            }

            return Json(new { status = "Failure", responseText = "Error Occurred!" }, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public JsonResult CheckUserJoinChatRoom(long ChatRoomId)
        {
            try
            {
                var _room = ChatRoomService.GetChatRoomDetailsByIdUserId(ChatRoomId, ContextService.UserId);

                if (_room.RoomType == MatesUpConstants.MatesUpArenaId || _room.RoomType == (int)MatesUpConstants.ChatRoomType.Private
                        || _room.NeedPassword)
                {
                    return Json(new { status = "Failure", responseText = "Error Occurred!" }, JsonRequestBehavior.AllowGet);
                }

                if (ChatRoomService.IsActiveChatRoomUserByChatRoomId(ChatRoomId, ContextService.UserId))
                {
                    return Json(new { status = "Success", Validation = true }, JsonRequestBehavior.AllowGet);
                }
                else if (!ChatRoomService.IsBlockedChatRoomUserByChatRoomId(ChatRoomId, ContextService.UserId)
                    && ChatRoomService.AddChatRoomUser(ChatRoomId, ContextService.UserId))
                {
                    return Json(new { status = "Success", Validation = true }, JsonRequestBehavior.AllowGet);
                }
            }
            catch (Exception ex)
            {
                LogService.WriteErrorLog("ChatController.CheckUserJoinChatRoom", ex);
            }

            return Json(new { status = "Failure", responseText = "Error Occurred!" }, JsonRequestBehavior.AllowGet);

        }

        [HttpGet]
        public JsonResult GetUserChatRoomsList(long UserId, int Paging)
        {
            try
            {
                var _rooms = ChatRoomService.GetUserChatRooms(UserId, ContextService.UserId, Paging);

                return Json(new { status = "Success", Rooms = _rooms }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                LogService.WriteErrorLog("ChatController.GetUserChatRoomsList", ex);
            }

            return Json(new { status = "Failure", responseText = "Error Occurred!" }, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        public JsonResult GetUsersList(int paging, UserSearchModel search)
        {
            try
            {
                var _currentUser = ContextService.UserContext.UserProfile;

                var _users = ChatRoomService.GetUsersList(_currentUser, search, paging);

                return Json(new { status = "Success", Users = _users }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                LogService.WriteErrorLog("ChatController.GetUsersList", ex);
            }

            return Json(new { status = "Failure", responseText = "Error Occurred!" }, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        public JsonResult GetRoomsList(int paging, RoomSearchModel search)
        {
            try
            {
                var _rooms = ChatRoomService.GetRoomsList(search, paging, ContextService.UserId);

                return Json(new { status = "Success", Rooms = _rooms }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                LogService.WriteErrorLog("ChatController.GetRoomsList", ex);
            }

            return Json(new { status = "Failure", responseText = "Error Occurred!" }, JsonRequestBehavior.AllowGet);
        }
    }
}