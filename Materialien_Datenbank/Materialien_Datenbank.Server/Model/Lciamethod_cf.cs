using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Materialien_Datenbank.Server.Model
{
    public class Lciamethod_cf
    {
        
        public string Flow_uuid { get; set; }
        [ForeignKey("Flow_uuid")]
        public Flows Flow { get; set; }
        public string Flow_name { get; set; }
        public string Lciamethod_uuid_EF31 { get; set; }
        [ForeignKey("Lciamethod_uuid_EF31")]
        public LciaMethod LciaMethod { get; set; }
        public string LciaMethod_name { get; set; }
        public float? CF_EF31 { get; set; }
        public string LciaMethod_location { get; set; }
        public string Flow_class0 { get; set; }
        public string Flow_class1 { get; set; }
        public string Flow_class2 { get; set; }
        public string LciaMethod_derivation { get; set; }
        public string LciaMethod_direction { get; set; }

        //[ForeignKey("FlowUuid")]
        //public Flows Flow { get; set; }

        //[ForeignKey("LciaMethodUuidEf31")]
        //public LciaMethod LciaMethod { get; set; }

    }
}
