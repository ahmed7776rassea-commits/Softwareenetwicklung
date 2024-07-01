using System.ComponentModel.DataAnnotations;

namespace Materialien_Datenbank.Server.Model
{
    public class Flows
    {
        [Key]
        public string FLOW_uuid { get; set; }

        public string FLOW_name { get; set; }

        public string LCIAMehod_uuid_EF31 { get; set; }


        public string LCIAMethod_name { get; set; }
        
        public string CF_EF31 { get; set; }

        public string LCIAMethod_location { get; set; }

        public string FLOW_Class0 { get; set; }

        public string FLOW_Class1 { get; set; }

        public string FLOW_Class2 { get; set; }

        public string LCIAMethod_derivation { get; set; }

        public string LCIAMethod_direction { get; set; }
        public ICollection<Lciamethod_cf> LciamethodCfs { get; set; }
    }
}
