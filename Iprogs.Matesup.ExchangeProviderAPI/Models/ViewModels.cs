using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

using System.Web.Mvc;
using System.Runtime.Serialization;

using Iprogs.Matesup.Models;

namespace Iprogs.Matesup.ExchangeProviderAPI.Models
{
    public class ChatMessageModel
    {
        public long ChatRoomId { get; set; }
        [AllowHtml]
        public string Message { get; set; }
    }

    public class NewChatRoomModel
    {
        public long ChatRoomId { get; set; }
        public string ChatRoomName { get; set; }
        public string Description { get; set; }
        public string Password { get; set; }
        public int ChatRoomPrivacy { get; set; }
        public int ChatRoomType { get; set; }
    }

    public class TextModel
    {
        public string Content { get; set; }
    }

    [Serializable]
    [DataContract]
    public class UserModalModel
    {
        [DataMember]
        public long UserId { get; set; }
        [DataMember]
        public string FirstName { get; set; }
        [DataMember]
        public string LastName { get; set; }
        [DataMember]
        public string NickName { get; set; }
        [DataMember]
        public int Gender { get; set; }
        [DataMember]
        public LookupStateDTO LookupState { get; set; }
        [DataMember]
        public LookupGenderDTO LookupGender { get; set; }
        [DataMember]
        public LookupCountryDTO LookupCountry { get; set; }
        [DataMember]
        public LookupCityDTO LookupCity { get; set; }
        [DataMember]
        public string Description { get; set; }
        [DataMember]
        public bool VerifiedUser { get; set; }
        [DataMember]
        public bool Online { get; set; }
        [DataMember]
        public bool IsBlocked { get; set; }
        [DataMember]
        public bool YouBlocked { get; set; }
        [DataMember]
        public int Followers { get; set; }
        [DataMember]
        public int Following { get; set; }
        [DataMember]
        public bool IsFollowing { get; set; }
        [DataMember]
        public DateTime DOB { get; set; }
    }

    public class RoomModalModel
    {
        public long Id { get; set; }
        public string ChatRoomName { get; set; }
        public long RoomOwnerId { get; set; }
        public string Description { get; set; }
        public bool NeedPassword { get; set; }
        public bool PasswordProtected { get; set; }
        public int ActiveUsers { get; set; }
        public int TotalUsers { get; set; }
        public int RoomPrivacy { get; set; }
        public int RoomType { get; set; }
        public bool IsBlocked { get; set; }
        public bool RoomOwner { get; set; }
        public bool Moderator { get; set; }
        public bool AlreadyMember { get; set; }

        public ChatRoomAccessModel UserAccess { get; set; }
    }

    public class ChatMessagesModel
    {
        public long Id { get; set; }
        public long UserId { get; set; }
        public long ChatRoomId { get; set; }
        public string Message { get; set; }
        public DateTime SentOn { get; set; }
        public bool IsNew { get; set; }
        public virtual UserModalModel UserProfileMaster { get; set; }
    }

    public class AnnouncementsModel
    {
        public long Id { get; set; }
        public long UserId { get; set; }
        public long ChatRoomId { get; set; }
        public string Announcement { get; set; }
        public DateTime SentOn { get; set; }
        public bool IsNew { get; set; }
        public virtual UserModalModel UserProfileMaster { get; set; }
        public virtual RoomModalModel NewRoom { get; set; }
    }

    public class ChatRoomAccessModel
    {
        public long ChatRoomId { get; set; }
        public bool IsAdmin { get; set; }
        public bool IsRoomOwner { get; set; }
        public bool IsModerator { get; set; }
        public bool IsActiveUser { get; set; }
    }

    public class PrivateChatRoomModel
    {
        public long ChatRoomId { get; set; }
        public DateTime? LastMessageOn { get; set; }
        public int NewMessageCount { get; set; }
        public string RoomName { get; set; }
        public bool IsBlocked { get; set; }
        public bool YouBlocked { get; set; }
    }

    public class UserSearchModel
    {
        public string SearchTerm { get; set; }
        public int Gender { get; set; }
        public bool OnlyOnline { get; set; }
        public bool OnlyVerifiedUsers { get; set; }
    }

    public class RoomSearchModel
    {
        public string SearchTerm { get; set; }
        public bool SkipAlreadyOwned { get; set; }
        public bool SkipAlreadyJoined { get; set; }
    }
}