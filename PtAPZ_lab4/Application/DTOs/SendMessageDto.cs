using System.ComponentModel.DataAnnotations;

namespace PtAPZ_lab4.Application.DTOs
{
    public class SendMessageDto
    {
        [Required] public string RecipientId { get; set; }
        [Required] public string ListingId { get; set; }
        [Required, MaxLength(1000)] public string Text { get; set; }
    }
}
