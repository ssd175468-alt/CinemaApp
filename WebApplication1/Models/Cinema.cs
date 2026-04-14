using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CinemaApp.Models
{
    [Table("cinema")]
    public class Cinema
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("id")]
        public int Id { get; set; }

        [Required(ErrorMessage = "Название кинотеатра обязательно")]
        [StringLength(100, ErrorMessage = "Название не может быть длиннее 100 символов")]
        [Column("name")]
        [Display(Name = "Название кинотеатра")]
        public string? Name { get; set; }

        [Required(ErrorMessage = "Прибыль обязательна")]
        [Range(0, 9999999999.99, ErrorMessage = "Прибыль должна быть положительным числом")]
        [Column("profit")]
        [Display(Name = "Прибыль (в рублях)")]
        [DisplayFormat(DataFormatString = "{0:F2}", ApplyFormatInEditMode = true)]
        public double Profit { get; set; }  // ← ИЗМЕНЕНО С float НА double
    }
}