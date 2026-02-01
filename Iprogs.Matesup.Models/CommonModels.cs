using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.Runtime.Serialization;
using System.ComponentModel.DataAnnotations;

namespace Iprogs.Matesup.Models
{
    [Serializable]
    [DataContract]
    public class LookupGenderDTO
    {
        [DataMember]
        public int Id { get; set; }
        [DataMember]
        public string Gender { get; set; }
        [DataMember]
        public string GenderIcon { get; set; }
        [DataMember]
        public bool IsActive { get; set; }
    }

    [Serializable]
    [DataContract]
    public class LookupCountryDTO
    {
        [DataMember]
        public int ID { get; set; }
        [DataMember]
        public string Name { get; set; }
        [DataMember]
        public string CountryCode { get; set; }
    }

    [Serializable]
    [DataContract]
    public partial class LookupStateDTO
    {
        [DataMember]
        public int ID { get; set; }
        [DataMember]
        public string Name { get; set; }
        [DataMember]
        public int CountryID { get; set; }
    }

    [Serializable]
    [DataContract]
    public partial class LookupCityDTO
    {
        [DataMember]
        public int ID { get; set; }
        [DataMember]
        public string Name { get; set; }
        [DataMember]
        public int StateID { get; set; }
    }

    [Serializable]
    [DataContract]
    public class LookupChatRoomPrivacyDTO
    {
        [DataMember]
        public int Id { get; set; }
        [DataMember]
        public string ChatRoomPrivacy { get; set; }
        [DataMember]
        public bool IsActive { get; set; }
        [DataMember]
        public string Description { get; set; }
    }

    [Serializable]
    [DataContract]
    public class LookupChatRoomTypeDTO
    {
        [DataMember]
        public int Id { get; set; }
        [DataMember]
        public string ChatRoomType { get; set; }
        [DataMember]
        public bool IsActive { get; set; }
        [DataMember]
        public string Description { get; set; }
        [DataMember]
        public bool NeedPassword { get; set; }
    }
}