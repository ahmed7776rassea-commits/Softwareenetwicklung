using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace NachhaltigkeitMaterialdatenbank.Models
{
    public class LciaMethodCf
    {
        [Key]
        public string FlowUuid { get; set; }
        public string FlowName { get; set; }
        public string LciaMethodUuidEf31 { get; set; }
        public string LciaMethodName { get; set; }
        public float? CfEf31 { get; set; }
        public string LciaMethodLocation { get; set; }
        public string FlowClass0 { get; set; }
        public string FlowClass1 { get; set; }
        public string FlowClass2 { get; set; }
        public string LciaMethodDerivation { get; set; }
        public string LciaMethodDirection { get; set; }

        [ForeignKey("FlowUuid")]
        public Flow Flow { get; set; }

        [ForeignKey("LciaMethodUuidEf31")]
        public LciaMethod LciaMethod { get; set; }
    }
}
