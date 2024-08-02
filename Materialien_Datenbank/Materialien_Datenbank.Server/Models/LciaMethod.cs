using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Newtonsoft.Json;

namespace NachhaltigekitMaterialdatenbank.Models
{
    [Table("lciamethods")]
    public class LciaMethod
    {
        [Key]
        public string LCIAMethod_uuid_EF31 { get; set; }
        public string LCIAMethod_name { get; set; }
        public string LCIAMethod_type { get; set; }
        public string LCIAMethod_impactIndicator { get; set; }
        public string LCIAMethod_impactCategory { get; set; }
        public string LCIAMethod_methodology { get; set; }
        public string LCIAMethod_duration { get; set; }
        public string LCIAMethod_year { get; set; }
        public string LCIAMethod_version { get; set; }

        [JsonIgnore]
        public ICollection<LciaMethodCf> LciaMethodCfs { get; set; }
    }
}
