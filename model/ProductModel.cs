using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore.Metadata.Internal;

namespace SemanticKernelApp
{
    public class ProductModel

    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int id {get;set;}


        [Required]
        public string name {get;set;} = string.Empty;

        [Required]
        public string category {get;set;} = string.Empty;

        [Required]
        [Column(TypeName = "decimal(12,2)")]
        public double price {get;set;}

        [Required]
        public int stock {get;set;}
    }
}