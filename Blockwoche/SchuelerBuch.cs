using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Blockwoche
{
    public class SchuelerBuch
    {
        [Key]
        public int Id { get; set; }
        [ForeignKey("Schueler")]
        public int SchuelerId { get; set; }
  
        [ForeignKey("Buch")]
        public int BuchId { get; set; }


        public virtual Schueler Schueler { get; set; } = null!;

        public virtual Buch Buch { get; set; } = null!


    }  
}
