using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace BookAccounting
{
    [MetadataType(typeof(StoreMetadata))]
    public partial class Store { }
    public partial class StoreMetadata
    {

        [Required]
        [Display(Name = "Название")]
        [MaxLength(50)]
        public string Name { get; set; }
        [Required]
        [Display(Name = "Адрес")]
        [MaxLength(100)]
        public string Address { get; set; }

    }
}
