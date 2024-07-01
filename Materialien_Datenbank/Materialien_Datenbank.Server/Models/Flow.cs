using System;
using System.ComponentModel.DataAnnotations;

namespace NachhaltigkeitMaterialdatenbank.Models
{
    public class Flow
    {
        [Key]
        public string FLOW_uuid { get; set; }
        public string FLOW_name { get; set; }
        public string FLOW_casnumber { get; set; }
        public string FLOW_ecnumber { get; set; }
        public string FLOW_class0 { get; set; }
        public string FLOW_class1 { get; set; }
        public string FLOW_class2 { get; set; }
        public string FLOW_property { get; set; }
        public string FLOW_propertyUnit { get; set; }
        public string FLOW_version { get; set; }
    }
}
