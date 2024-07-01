using System.ComponentModel.DataAnnotations;

namespace Materialien_Datenbank.Server.Model
{
    public class UnitGroup
    {
        [Key]
        public string UUID { get; set; }
        public string Classification_cache { get; set; }
        public string Name_cache { get; set; }
        public string ReferenceUnit_cache { get; set; }

        //public ICollection<FlowProperty> FlowProperties { get; set; }
    }
}
