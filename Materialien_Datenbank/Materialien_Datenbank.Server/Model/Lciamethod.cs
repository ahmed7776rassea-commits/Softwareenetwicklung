using System.ComponentModel.DataAnnotations;

namespace Materialien_Datenbank.Server.Model
{
    public class LciaMethod
    {
        [Key]
        public string LCIAMethod_uuid_Ef31 { get; set; }
        public string LCIAMethod_name { get; set; }
        public string LCIAMethod_type { get; set; }
        public string LCIAMethod_impactIndicator { get; set; }
        public string LCIAMethod_impactCategory { get; set; }
        public string LCIAMethod_methodology { get; set; }
        public string LCIAMethod_duration { get; set; }
        public string LCIAMethod_year { get; set; }
        public string LCIAMethod_version { get; set; }

        public ICollection<Lciamethod_cf> LciamethodCfs { get; set; }
    }
}
