using System.ComponentModel.DataAnnotations;
using IeradumuParvaldnieks.Domain.Enums;

namespace IeradumuParvaldnieks.Web.Models
{
    public class IeradumaLabosanasModelis
    {
        public Guid Id { get; set; }

        [Required(ErrorMessage = "Ievadi ieraduma nosaukumu.")]
        [StringLength(100, ErrorMessage = "Nosaukums nedrīkst pārsniegt 100 rakstzīmes.")]
        public string Nosaukums { get; set; } = "";

        public string? Apraksts { get; set; }

        public AtkartojumaBiezums Biezums { get; set; }
    }
}
