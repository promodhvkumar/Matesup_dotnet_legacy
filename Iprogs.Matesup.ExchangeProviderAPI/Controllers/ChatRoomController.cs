using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Iprogs.Matesup.ExchangeProviderAPI.Controllers
{
    public class ChatRoomController : Controller
    {
        // GET: ChatRoom
        public ActionResult Index(string name)
        {
            if (User.Identity.IsAuthenticated)
            {
                UserService.UpdateLastActiveByUserId(ContextService.UserId);
                var _chatRoom = ChatRoomService.GetChatRoomDetailsByName(name);
                if (_chatRoom != null)
                {
                    if (ChatRoomService.IsActiveChatRoomUserByChatRoomId(_chatRoom.Id, ContextService.UserId))
                    {
                        UserService.UserChatRoomEntryAnnouncement(_chatRoom.Id, ContextService.UserId);
                    }
                }
            }
            return View(new List<string>() { name });
        }
    }
}