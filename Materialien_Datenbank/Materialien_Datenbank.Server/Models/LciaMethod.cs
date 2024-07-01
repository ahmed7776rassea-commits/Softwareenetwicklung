using System;
using System.ComponentModel.DataAnnotations;

namespace NachhaltigkeitMaterialdatenbank.Models
{
    public class LciaMethod
    {
        [Key]
        public string LciaMethodUuidEf31 { get; set; }
        public string LciaMethodName { get; set; }
        public string LciaMethodType { get; set; }
        public string LciaMethodImpactIndicator { get; set; }
        public string LciaMethodImpactCategory { get; set; }
        public string LciaMethodMethodology { get; set; }
        public string LciaMethodDuration { get; set; }
        public string LciaMethodYear { get; set; }
        public string LciaMethodVersion { get; set; }
    }
}
