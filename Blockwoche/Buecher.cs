using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Blockwoche
{
    public class Buch
    {
        [Key]
        public int Id { get; set; }

        public string Name { get; set; } = null!;

        public virtual ICollection<Schueler> Schueler { get; set; } = null!;

        public virtual ICollection<Lehrer> Lehrer { get; set; } = null!;


    }
}
