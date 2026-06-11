using System.ComponentModel.DataAnnotations;
using Ticket7.Models.Base;

namespace Ticket7.Models
{
    public class Collection : BaseEntity
    {
        [Required(ErrorMessage = "bos qala bilmez")]
        [MaxLength(30, ErrorMessage = "uzunluq 30dan boyuk ola bilmez")]
        [MinLength(3, ErrorMessage = "uzunluq 3 den kicik ola bilmez")]
        public string Name { get; set; }



        [Required(ErrorMessage = "bos qala bilmez")]
        [MaxLength(30, ErrorMessage = "uzunluq 30dan boyuk ola bilmez")]
        [MinLength(3, ErrorMessage = "uzunluq 3 den kicik ola bilmez")]
        public string Itemcollection { get; set; }



        [Required(ErrorMessage = "bos qala bilmez")]
        [MaxLength(30, ErrorMessage = "uzunluq 30dan boyuk ola bilmez")]
        [MinLength(3, ErrorMessage = "uzunluq 3 den kicik ola bilmez")]
        public string Category { get; set; }



        [Required(ErrorMessage = "bos qala bilmez")]
        public string Image { get; set; }
    }
}
