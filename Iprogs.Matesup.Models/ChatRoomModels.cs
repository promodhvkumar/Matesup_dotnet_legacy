using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.Runtime.Serialization;

namespace Iprogs.Matesup.Models
{
    [Serializable]
    [DataContract]
    public class ChatRoomMasterDTO
    {
        [DataMember]
        public long Id { get; set; }
        [DataMember]
        public string ChatRoomName { get; set; }
        [DataMember]
        public int ChatRoomType { get; set; }
        [DataMember]
        public int ChatRoomPrivacy { get; set; }
        [DataMember]
        public long CreatedBy { get; set; }
        [DataMember]
        public long RoomOwnerId { get; set; }
        [DataMember]
        public System.DateTime CreatedOn { get; set; }
        [DataMember]
        public bool IsActive { get; set; }
        [DataMember]
        public System.DateTime LastMessageOn { get; set; }
        [DataMember]
        public string Description { get; set; }
        [DataMember]
        public string PasswordHash { get; set; }
        [DataMember]
        public Nullable<System.DateTime> PasswordChangedOn { get; set; }
        [DataMember]
        public virtual LookupChatRoomTypeDTO LookupChatRoomType { get; set; }
        [DataMember]
        public virtual LookupChatRoomPrivacyDTO LookupChatRoomPrivacy { get; set; }
        [DataMember]
        public virtual UserProfileMasterDTO UserProfileMaster { get; set; }
        [DataMember]
        public virtual UserProfileMasterDTO UserProfileMaster1 { get; set; }
        [DataMember]
        public virtual ICollection<ChatRoomUserMappingDTO> ChatRoomUserMapping { get; set; }
        [DataMember]
        public virtual ICollection<ChatMasterDTO> ChatMaster { get; set; }
        [DataMember]
        public virtual ICollection<ChatRoomBlockedUsersDTO> ChatRoomBlockedUsers { get; set; }
        [DataMember]
        public virtual ICollection<MegaPhoneMasterDTO> MegaPhoneMaster { get; set; }
        [DataMember]
        public virtual ICollection<MegaPhoneMasterDTO> MegaPhoneMaster1 { get; set; }
    }

    [Serializable]
    [DataContract]
    public class ChatRoomUserMappingDTO
    {
        [DataMember]
        public long Id { get; set; }
        [DataMember]
        public long ChatRoomId { get; set; }
        [DataMember]
        public long UserId { get; set; }
        [DataMember]
        public Nullable<System.DateTime> LastSeen { get; set; }

        [DataMember]
        public virtual ChatRoomMasterDTO ChatRoomMaster { get; set; }
        [DataMember]
        public virtual UserProfileMasterDTO UserProfileMaster { get; set; }
    }

    [Serializable]
    [DataContract]
    public class ChatRoomBlockedUsersDTO
    {
        [DataMember]
        public long Id { get; set; }
        [DataMember]
        public long ChatRoomId { get; set; }
        [DataMember]
        public long BlockedUserId { get; set; }
        [DataMember]
        public long BlockedBy { get; set; }
        [DataMember]
        public System.DateTime BlockedOn { get; set; }

        [DataMember]
        public virtual UserProfileMasterDTO UserProfileMaster { get; set; }
        [DataMember]
        public virtual UserProfileMasterDTO UserProfileMaster1 { get; set; }
        [DataMember]
        public virtual ChatRoomMasterDTO ChatRoomMaster { get; set; }
    }

    [Serializable]
    [DataContract]
    public partial class MegaPhoneMasterDTO
    {
        [DataMember]
        public long Id { get; set; }
        [DataMember]
        public long ChatRoomId { get; set; }
        [DataMember]
        public long UserId { get; set; }
        [DataMember]
        public string Announcement { get; set; }
        [DataMember]
        public System.DateTime SentOn { get; set; }
        [DataMember]
        public Nullable<long> NewChatRoomId { get; set; }
        [DataMember]
        public virtual ChatRoomMasterDTO ChatRoomMaster { get; set; }
        [DataMember]
        public virtual ChatRoomMasterDTO ChatRoomMaster1 { get; set; }
        [DataMember]
        public virtual UserProfileMasterDTO UserProfileMaster { get; set; }
    }
}