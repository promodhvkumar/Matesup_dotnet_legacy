using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

using Microsoft.AspNet.Identity;

using Iprogs.Matesup.Models;
using Iprogs.Matesup.ExchangeProviderAPI.Models;

using Newtonsoft.Json;

namespace Iprogs.Matesup.ExchangeProviderAPI.Controllers
{
    [Authorize]
    public class HomeController : Controller
    {
        [AllowAnonymous]
        public ActionResult Landing()
        {
            if (User.Identity.IsAuthenticated && ContextService.UserContext == null)
            {
                ContextService.BuildUserContext(ContextService.UserId);
                UserService.UpdateLastActiveByUserId(ContextService.UserId);
                UserService.UserArenaEntryAnnouncement(ContextService.UserId);
            }
            return View();
        }

        public ActionResult Index()
        {
            try
            {
                ContextService.BuildUserContext(ContextService.UserId);
                UserService.UpdateLastActiveByUserId(ContextService.UserId);
                UserService.UserArenaEntryAnnouncement(ContextService.UserId);

                var _queryString = Request.QueryString["ReturnUrl"];

                if (_queryString != null && !string.IsNullOrEmpty(_queryString.ToString())
                    && (_queryString.ToString().ToLower().Contains("/chatroom/") || _queryString.ToString().ToLower().Contains("/cr/")) )
                {
                    ViewData["ChatRoom"] = _queryString.ToString().ToLower().Replace("/chatroom/", "");
                }
            }
            catch (Exception ex)
            {
                LogService.WriteErrorLog("HomeController.Index", ex);
            }

            return View();
        }

        public ActionResult Arena()
        {
            try
            {
                UserService.UpdateLastActiveByUserId(ContextService.UserId);
                UserService.UserArenaEntryAnnouncement(ContextService.UserId);

                if (Request.QueryString["ReturnUrl"] != null && !string.IsNullOrEmpty(Request.QueryString["ReturnUrl"].ToString()))
                {
                    ViewData["ChatRoom"] = Request.QueryString["ReturnUrl"].ToString();
                }
            }
            catch (Exception ex)
            {
                LogService.WriteErrorLog("HomeController.Arena", ex);
            }

            return View();
        }

        [AllowAnonymous]
        public ActionResult Privacy()
        {
            return View();
        }

        [AllowAnonymous]
        public ActionResult Terms()
        {
            return View();
        }

        [AllowAnonymous]
        public ActionResult Frame()
        {
            return View();
        }

        [AllowAnonymous]
        public ActionResult Error()
        {
            return View();
        }

        [AllowAnonymous]
        [HttpGet]
        public JsonResult Connectivity()
        {
            return Json("Success", JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public JsonResult GetUserContext()
        {
            try
            {
                if (ContextService.UserContext != null)
                {
                    return Json(ContextService.UserContext, JsonRequestBehavior.AllowGet);
                }
            }
            catch (Exception ex)
            {
                LogService.WriteErrorLog("HomeController.GetUserContext", ex);
            }

            return null;
        }

        [HttpGet]
        public JsonResult GetMyChatRooms()
        {
            try
            {
                var _rooms = ChatRoomService.GetMyActiveChatRoomsByUserId(ContextService.UserId);

                return Json(new { status = "Success", MyRooms = JsonConvert.SerializeObject(_rooms) }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                LogService.WriteErrorLog("HomeController.GetMyChatRooms", ex);
            }

            return Json(new { status = "Failure", responseText = "Error Occurred!" }, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public JsonResult GetActiveUsersList(int Gender)
        {
            try
            {
                var _currentUser = ContextService.UserContext.UserProfile;

                var _users = ChatRoomService.GetActiveUsersList(_currentUser, Gender);

                return Json(new { status = "Success", ActiveUsers = JsonConvert.SerializeObject(_users) }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                LogService.WriteErrorLog("HomeController.GetActiveUsersList", ex);
            }

            return Json(new { status = "Failure", responseText = "Error Occurred!" }, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public JsonResult GetArenaMessages(int Paging)
        {
            try
            {
                var _messages = ChatService.GetChatMessagesByChatRoomId(MatesUpConstants.MatesUpArenaId, Paging);

                return Json(new { status = "Success", Messages = JsonConvert.SerializeObject(_messages) }, JsonRequestBehavior.AllowGet);
            }
            catch(Exception ex)
            {
                LogService.WriteErrorLog("HomeController.GetArenaMessages", ex);
            }

            return Json(new { status = "Failure", responseText = "Error Occurred!" }, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public JsonResult GetNewArenaMessages(long last)
        {
            try
            {
                var _messages = ChatService.GetNewChatMessagesByChatRoomId(MatesUpConstants.MatesUpArenaId, last);

                return Json(new { status = "Success", Messages = JsonConvert.SerializeObject(_messages) }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                LogService.WriteErrorLog("HomeController.GetArenaMessages", ex);
            }

            return Json(new { status = "Failure", responseText = "Error Occurred!" }, JsonRequestBehavior.AllowGet);
        }

        [HttpPost, ValidateInput(false)]
        public JsonResult ArenaMessage(ChatMessageModel Message)
        {
            try
            {
                if (Message != null && Message.Message != null)
                {
                    if (Message.Message.Length > 204800)
                    {
                        return Json(new { status = "Failure", responseText = "Content size Exceeded the Limit!" }, JsonRequestBehavior.AllowGet);
                    }

                    if (ChatRoomService.IsActiveChatRoomUserByChatRoomId(MatesUpConstants.MatesUpArenaId, ContextService.UserId))
                    {
                        var _message = new ChatMasterDTO();
                        _message.UserId = ContextService.UserId;
                        _message.ChatRoomId = MatesUpConstants.MatesUpArenaId;
                        _message.Message = Message.Message;
                        _message.MessageType = 1;
                        _message.SentOn = DateTime.UtcNow;

                        if (ChatService.SaveChatMessage(_message))
                        {
                            return Json(new { status = "Success", responseText = "Message Sent Successfully!" }, JsonRequestBehavior.AllowGet);
                        }
                    }
                    else
                    {
                        return Json(new { status = "Failure", responseText = "You're not allowed to send messages to this Chat Room" });
                    }
                }
            }
            catch (Exception ex)
            {
                LogService.WriteErrorLog("HomeController.ArenaMessage", ex);
            }

            return Json(new { status = "Failure", responseText = "Error Occurred!" }, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public JsonResult ClearArenaMessages()
        {
            try
            {
                if (ChatRoomService.IsChatRoomOwnerByChatRoomId(MatesUpConstants.MatesUpArenaId, ContextService.UserId))
                {
                    if (ChatRoomService.ClearChatRoomMessagesByChatRoomId(MatesUpConstants.MatesUpArenaId))
                    {
                        return Json(new { status = "Success", responseText = "Messages cleared Successfully!" }, JsonRequestBehavior.AllowGet);
                    }
                }
                else
                {
                    return Json(new { status = "Failure", responseText = "User not authorised!" }, JsonRequestBehavior.AllowGet);
                }
            }
            catch (Exception ex)
            {
                LogService.WriteErrorLog("HomeController.ClearArenaMessages", ex);
            }

            return Json(new { status = "Failure", responseText = "Error Occurred!" }, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public JsonResult ClearArenaAnnouncements()
        {
            try
            {
                if (ChatRoomService.IsChatRoomOwnerByChatRoomId(MatesUpConstants.MatesUpArenaId, ContextService.UserId))
                {
                    if (ChatRoomService.ClearChatRoomAnnoucementsByChatRoomId(MatesUpConstants.MatesUpArenaId))
                    {
                        return Json(new { status = "Success", responseText = "Messages cleared Successfully!" }, JsonRequestBehavior.AllowGet);
                    }
                }
                else
                {
                    return Json(new { status = "Failure", responseText = "User not authorised!" }, JsonRequestBehavior.AllowGet);
                }
            }
            catch (Exception ex)
            {
                LogService.WriteErrorLog("HomeController.ClearArenaMessages", ex);
            }

            return Json(new { status = "Failure", responseText = "Error Occurred!" }, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public JsonResult GetArenaUserAccess()
        {
            try
            {
                var _result = ChatRoomService.ChatRoomUserAccessByChatRoomId(MatesUpConstants.MatesUpArenaId, ContextService.UserId);

                return Json(new { status = "Success", UserAccess = _result }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                LogService.WriteErrorLog("HomeController.GetArenaUserAccess", ex);
            }

            return Json(new { status = "Failure", responseText = "Error Occurred!" }, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public JsonResult GetArenaMembers()
        {
            try
            {
                if (ChatRoomService.IsChatRoomOwnerByChatRoomId(MatesUpConstants.MatesUpArenaId, ContextService.UserId)
                        || ChatRoomService.IsActiveChatRoomUserByChatRoomId(MatesUpConstants.MatesUpArenaId, ContextService.UserId))
                {
                    var _result = ChatRoomService.GetChatRoomUsersByChatRoomId(MatesUpConstants.MatesUpArenaId);
                    return Json(new { status = "Success", Members = JsonConvert.SerializeObject(_result) }, JsonRequestBehavior.AllowGet);
                }
            }
            catch (Exception ex)
            {
                LogService.WriteErrorLog("HomeController.GetArenaUserAccess", ex);
            }

            return Json(new { status = "Failure", responseText = "Error Occurred!" }, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public JsonResult GetNotifications()
        {
            try
            {
                var _chats = ChatRoomService.GetMessageNotifications(ContextService.UserId, 5);
                int _newMessagesCount = 0;
                int _chatsCount = 0;

                if (_chats != null && _chats.Any())
                {
                    _newMessagesCount = _chats.Sum(_ => _.NewMessageCount);
                    _chatsCount = _chats.Count();
                }

                var _taggedChats = ChatRoomService.GetMyPrivateChatRooms(ContextService.UserId, 5, null);

                return Json(new { status = "Success", NewMessageCount = _newMessagesCount, ChatsCount = _chatsCount, TaggedChats = _taggedChats }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                LogService.WriteErrorLog("HomeController.GetNotifications", ex);
            }

            return Json(new { status = "Failure", responseText = "Error Occurred!" }, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public JsonResult ClearNotifications()
        {
            try
            {
                if (UserService.UpdateLastNotificationByUserId(ContextService.UserId))
                {
                    return Json(new { status = "Success" }, JsonRequestBehavior.AllowGet);
                }
            }
            catch (Exception ex)
            {
                LogService.WriteErrorLog("HomeController.GetNotifications", ex);
            }

            return Json(new { status = "Failure", responseText = "Error Occurred!" }, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public JsonResult GetArenaAnnouncements(int Paging)
        {
            try
            {
                var _messages = ChatService.GetAnnouncementsByChatRoomId(MatesUpConstants.MatesUpArenaId, Paging);

                return Json(new { status = "Success", Announcements = JsonConvert.SerializeObject(_messages) }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                LogService.WriteErrorLog("HomeController.GetArenaAnnouncements", ex);
            }

            return Json(new { status = "Failure", responseText = "Error Occurred!" }, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public JsonResult GetNewArenaAnnouncements(long last)
        {
            try
            {
                var _messages = ChatService.GetNewAnnoucementsByChatRoomId(MatesUpConstants.MatesUpArenaId, last);

                return Json(new { status = "Success", Announcements = JsonConvert.SerializeObject(_messages) }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                LogService.WriteErrorLog("HomeController.GetNewArenaAnnouncements", ex);
            }

            return Json(new { status = "Failure", responseText = "Error Occurred!" }, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public JsonResult UpdateUserActiveStatus()
        {
            try
            {
                if (UserService.UpdateLastActiveByUserId(ContextService.UserId))
                {
                    return Json(new { status = "Success" }, JsonRequestBehavior.AllowGet);
                }
            }
            catch (Exception ex)
            {
                LogService.WriteErrorLog("HomeController.GetNotifications", ex);
            }

            return Json(new { status = "Failure", responseText = "Error Occurred!" }, JsonRequestBehavior.AllowGet);
        }
    }
}