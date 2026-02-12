using System.ComponentModel.DataAnnotations;

namespace Clinica.Models
{
    public class Pacienti
    {
        [Key]
        public int PacientiId { get; set; }
        public string Nume { get; set; }
        public string Telefon { get; set; }
    }
}
