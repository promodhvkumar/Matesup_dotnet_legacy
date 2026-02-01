using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

using Iprogs.Matesup.Models;

using System.Runtime.Serialization;

namespace Iprogs.Matesup.ExchangeProviderAPI.Models
{
    [Serializable]
    [DataContract]
    public class UserContext
    {
        //[DataMember]
        //public string DisplayName { get; set; }
        [DataMember]
        public long UserId { get; set; }
        //[DataMember]
        //public bool IsAdmin { get; set; }
        //[DataMember]
        //public bool IsModerator { get; set; }
        //[DataMember]
        //public bool IsActiveUser { get; set; }
        //[DataMember]
        //public UserProfileMasterDTO UserProfile { get; set; }
        [DataMember]
        public UserModalModel UserProfile { get; set; }
    }
}