using System;
using System.ComponentModel.DataAnnotations;

namespace NachhaltigkeitMaterialdatenbank.Models
{
    public class FlowOther
    {
        [Key]
        public string FlowUuid { get; set; }
        public string FlowName { get; set; }
        public string FlowCasNumber { get; set; }
        public string FlowEcNumber { get; set; }
        public string FlowClass0 { get; set; }
        public string FlowClass1 { get; set; }
        public string FlowClass2 { get; set; }
        public string FlowProperty { get; set; }
        public string FlowPropertyUnit { get; set; }
        public string FlowVersion { get; set; }
    }
}
