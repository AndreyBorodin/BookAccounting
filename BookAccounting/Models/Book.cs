using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace BookAccounting
{
    [MetadataType(typeof(BookMetadata))]
    public partial class Book { }

    public class BookMetadata
    {
        [Required]
        [Display(Name = "Название")]
        [MaxLength(50)]
        public string Title { get; set; }
        [Required]
        [MaxLength(50)]
        [Display(Name = "Автор (ФИО)")]
        public string Author { get; set; }
        [Required]
        [Display(Name = "Жанр")]
        [MaxLength(50)]
        public string Genre { get; set; }
        [Required]
        [MaxLength(17)]
        public string ISBN { get; set; }
    }
}