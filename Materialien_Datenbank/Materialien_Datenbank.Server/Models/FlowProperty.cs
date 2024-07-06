using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace NachhaltigekitMaterialdatenbank.Models
{
    [Table("flowproperties")]
    public class FlowProperty
    {
        [Key]
        public string UUID { get; set; }
        public string classification_cache { get; set; }
        public string defaultUnit_cache { get; set; }
        public string defaultUnitGroup_cache { get; set; }
        public string name_cache { get; set; }

        [ForeignKey("defaultUnitGroup_cache")]
        public UnitGroup UnitGroup { get; set; }
    }
}
