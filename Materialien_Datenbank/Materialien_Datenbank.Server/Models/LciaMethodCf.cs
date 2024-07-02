using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace NachhaltigekitMaterialdatenbank.Models
{
    public class LciaMethodCf
    {
        public string FLOW_uuid { get; set; }
        public string FLOW_name { get; set; }
        public string LCIAMethod_uuid_EF31 { get; set; }
        public string LCIAMethod_name { get; set; }
        public float? CF_EF31 { get; set; }
        public string LCIAMethod_location { get; set; }
        public string FLOW_class0 { get; set; }
        public string FLOW_class1 { get; set; }
        public string FLOW_class2 { get; set; }
        public string LCIAMethod_derivation { get; set; }
        public string LCIAMethod_direction { get; set; }

        [ForeignKey("FLOW_uuid")]
        public Flow Flow { get; set; }
        [ForeignKey("LCIAMethod_uuid_EF31")]
        public LciaMethod LciaMethod { get; set; }
    }
}
