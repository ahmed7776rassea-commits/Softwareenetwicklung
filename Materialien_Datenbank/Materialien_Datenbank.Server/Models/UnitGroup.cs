using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace NachhaltigekitMaterialdatenbank.Models
{
    [Table("unitgroups")]
    public class UnitGroup
    {
        public string UUID { get; set; }
        public string classification_cache { get; set; }
        public string name_cache { get; set; }
        public string referenceUnit_cache { get; set; }
        public ICollection<FlowProperty> FlowProperties { get; set; }
    }
}
