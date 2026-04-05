using System.ComponentModel.DataAnnotations;

namespace PtAPZ_lab4.Application.DTOs
{
    public class ReviewListingDto
    {
        [Required]
        public string Action { get; set; } // "approve" або "reject"

        public string? Note { get; set; }
        public string? RejectionReason { get; set; }
    }
}