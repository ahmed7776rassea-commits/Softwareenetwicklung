using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Materialien_Datenbank.Server.Model
{
    public class FlowProperties
    {
        [Key]
        public string UUID { get; set; }
        public string classification_cache { get; set; }
        public string defaultUnit_cache { get; set; }
        public string defaultUnitGroup_cache { get; set; }
        public string name_cache { get; set; }

        //[ForeignKey("DefaultUnitGroupCache")]
        //public UnitGroup DefaultUnitGroup{get; set;}
        }
}
