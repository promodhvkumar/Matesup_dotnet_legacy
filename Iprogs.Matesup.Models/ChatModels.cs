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
    public class ChatMasterDTO
    {
        [DataMember]
        public long Id { get; set; }
        [DataMember]
        public long UserId { get; set; }
        [DataMember]
        public long ChatRoomId { get; set; }
        [DataMember]
        public string Message { get; set; }
        [DataMember]
        public System.DateTime SentOn { get; set; }
        [DataMember]
        public int MessageType { get; set; }
        [DataMember]
        public Nullable<long> ReplyTo { get; set; }
        [DataMember]
        public virtual UserProfileMasterDTO UserProfileMaster { get; set; }
    }

    [Serializable]
    [DataContract]
    public class ChatMasterAttachmentsDTO
    {
        [DataMember]
        public long Id { get; set; }
        [DataMember]
        public string AttachmentName { get; set; }
        [DataMember]
        public string FileName { get; set; }
        [DataMember]
        public string FileExtn { get; set; }
        [DataMember]
        public byte[] Attachment { get; set; }
        [DataMember]
        public long ChatId { get; set; }
        [DataMember]
        public System.DateTime CreatedOn { get; set; }
        [DataMember]
        public bool IsActive { get; set; }
    }
}
