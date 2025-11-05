using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Blockwoche
{
    public class Lehrer
    {
        [Key]
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public virtual ICollection<Buch> Buecher { get; set; } = null!;

    }
}
