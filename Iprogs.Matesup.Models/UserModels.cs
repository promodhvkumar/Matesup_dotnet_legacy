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
    public class UserProfileMasterDTO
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
        public Nullable<int> City { get; set; }
        [DataMember]
        public Nullable<int> State { get; set; }
        [DataMember]
        public Nullable<int> Country { get; set; }
        [DataMember]
        public Nullable<int> RelationshipStatus { get; set; }
        [DataMember]
        public Nullable<int> Age { get; set; }
        [DataMember]
        public Nullable<System.DateTime> DOB { get; set; }
        [DataMember]
        public string Description { get; set; }

        [DataMember]
        public virtual LookupCityDTO LookupCity { get; set; }
        [DataMember]
        public virtual LookupCountryDTO LookupCountry { get; set; }
        [DataMember]
        public virtual LookupGenderDTO LookupGender { get; set; }
        //public virtual LookupRelationshipStatusDTO LookupRelationshipStatus { get; set; }
        [DataMember]
        public virtual LookupStateDTO LookupState { get; set; }
    }

    [Serializable]
    [DataContract]
    public class UserPicsDTO
    {
        [DataMember]
        public long UserId { get; set; }
        [DataMember]
        public byte[] ProfilePic { get; set; }
        [DataMember]
        public string ProfilePicName { get; set; }
        [DataMember]
        public byte[] CoverPic { get; set; }
        [DataMember]
        public string CoverPicName { get; set; }
        [DataMember]
        public virtual UserProfileMasterDTO UserProfileMaster { get; set; }
    }
}
