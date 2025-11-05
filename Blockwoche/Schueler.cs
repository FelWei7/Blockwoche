using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Blockwoche
{
    public class Schueler
    {
        [Key]
        public int Id { get; set; }

        public string Name { get; set; } = null!;

        public virtual ICollection<Buch> Buch { get; set; } = null!;

    }
        
}
