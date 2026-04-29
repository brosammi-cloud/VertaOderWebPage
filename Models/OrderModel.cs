using System.ComponentModel.DataAnnotations;

namespace VertaOderWebPage.Models
{
    public class OrderModel
    {
        public int Id { get; set; }

        [Required]
        [Display(Name = "Номер заказа")]
        public Guid OrderNumber { get; set; } = Guid.NewGuid();

        [Required]
        [Display(Name = "Город отправителя")]
        public string SenderCity { get; set; } = string.Empty;

        [Required]
        [Display(Name = "Адрес отправителя")]
        public string SenderAddress { get; set; } = string.Empty;

        [Required]
        [Display(Name = "Город получателя")]
        public string ReceiverCity { get; set; } = string.Empty;

        [Required]
        [Display(Name = "Адрес получателя")]
        public string ReceiverAddress { get; set; } = string.Empty;

        [Required]
        [Range(0.1, 100000)]
        [Display(Name = "Вес груза")]
        public double Weight { get; set; }

        [Required]
        [Display(Name = "Дата забора груза")]
        public DateTime PickupDate { get; set; }
    }
}
