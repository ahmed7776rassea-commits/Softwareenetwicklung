using System.ComponentModel.DataAnnotations;

namespace Materialien_Datenbank.Server.Model
{
    public class Materiallien
    {
        [Key]
        public required string Name { get; set; }
    }
}
