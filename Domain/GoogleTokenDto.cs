using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace Domain
{
    public sealed class GoogleTokenInfo
    {
        [JsonProperty("aud")]
        public string Audience { get; set; }
        [JsonProperty("email")]
        public string Email { get; set; }
        [JsonProperty("email_verified")]
        public string EmailVerifiedRaw { get; set; }
        [JsonIgnore]
        public bool IsEmailVerified => string.Equals(EmailVerifiedRaw, "true", StringComparison.OrdinalIgnoreCase);
    }
}