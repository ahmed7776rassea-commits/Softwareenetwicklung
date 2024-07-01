using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace NachhaltigkeitMaterialdatenbank.Models
{
    public class FlowProperty
    {
        [Key]
        public string UUID { get; set; }
        public string ClassificationCache { get; set; }
        public string DefaultUnitCache { get; set; }
        public string DefaultUnitGroupCache { get; set; }
        public string NameCache { get; set; }

        [ForeignKey("DefaultUnitGroupCache")]
        public UnitGroup DefaultUnitGroup { get; set; }
    }
}
