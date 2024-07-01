using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace NachhaltigkeitMaterialdatenbank.Models
{
    public class UnitGroup
    {
        [Key]
        public string UUID { get; set; }
        public string ClassificationCache { get; set; }
        public string NameCache { get; set; }
        public string ReferenceUnitCache { get; set; }

        public ICollection<FlowProperty> FlowProperties { get; set; }
    }
}
