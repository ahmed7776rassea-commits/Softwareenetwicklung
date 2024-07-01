using System.ComponentModel.DataAnnotations;

namespace Materialien_Datenbank.Server.Model
{
    public class FlowsOther
    {
        [Key]
        public string Flowuuid { get; set; }
        public string Flow_name { get; set; }
        public string Flow_casnumber { get; set; }
        public string Flow_ecnumber { get; set; }
        public string Flow_class0 { get; set; }
        public string Flow_class1 { get; set; }
        public string Flow_class2 { get; set; }
        public string Flow_property { get; set; }
        public string Flow_propertyUnit { get; set; }
        public string Flow_version { get; set; }
    }
}
