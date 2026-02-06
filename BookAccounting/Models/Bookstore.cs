using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace BookAccounting.Models
{
    [MetadataType(typeof(BookstoreMetadata))]
    public partial class Bookstore { }

    public class BookstoreMetadata
    {
        [Required]
        [Display(Name = "Количество")]
        [Range(1, int.MaxValue, ErrorMessage = "Количество должно быть положительным числом")]
        public Nullable<int> Quantity { get; set; }
    }
}