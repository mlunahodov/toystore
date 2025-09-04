using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ToyStore.Models
{
    [Table("TDS_TB_Brinquedos")]
    public class Brinquedo
    {
        [Key]
        [Column("Id_brinquedo")]
        public int Id_brinquedo { get; set; }

        [Required]
        [MaxLength(150)]
        [Column("Nome_brinquedo")]
        public string Nome_brinquedo { get; set; } = null!;

        [Required]
        [MaxLength(100)]
        [Column("Tipo_brinquedo")]
        public string Tipo_brinquedo { get; set; } = null!;

        [Required]
        [MaxLength(50)]
        [Column("Classificacao")]
        public string Classificacao { get; set; } = null!;

        [Required]
        [MaxLength(50)]
        [Column("Tamanho")]
        public string Tamanho { get; set; } = null!;

        [Required]
        [Column("Preco", TypeName = "decimal(10,2)")]
        public decimal Preco { get; set; }
    }
}
