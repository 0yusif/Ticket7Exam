using System.ComponentModel.DataAnnotations;

namespace Ticket7.Areas.Admin.ViewModels
{
    public class CreateCollectionVM
    {
        [Required(ErrorMessage ="bos qala bilmez")]
        public IFormFile Photo { get; set; }
        [Required(ErrorMessage = "bos qala bilmez")]
        [MaxLength(30, ErrorMessage = "uzunluq 30dan boyuk ola bilmez")]
        [MinLength(3, ErrorMessage = "uzunluq 3 den kicik ola bilmez")]
        public string Category { get; set; }
        [Required(ErrorMessage = "bos qala bilmez")]
        [MaxLength(30, ErrorMessage = "uzunluq 30dan boyuk ola bilmez")]
        [MinLength(3, ErrorMessage = "uzunluq 3 den kicik ola bilmez")]
        public string Itemcollection { get; set; }
        [Required(ErrorMessage = "bos qala bilmez")]
        [MaxLength(30, ErrorMessage = "uzunluq 30dan boyuk ola bilmez")]
        [MinLength(3, ErrorMessage = "uzunluq 3 den kicik ola bilmez")]
        public string Name { get; set; }
    }
}
