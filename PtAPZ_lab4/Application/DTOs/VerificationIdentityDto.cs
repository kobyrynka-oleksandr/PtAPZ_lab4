using System.ComponentModel.DataAnnotations;

namespace PtAPZ_lab4.Application.DTOs
{
    public class VerificationIdentityDto
    {
        [Required] public string DocumentType { get; set; }
        [Required] public string DocumentNumber { get; set; }
        [Required] public string FrontPhotoUrl { get; set; }
        public string BackPhotoUrl { get; set; }
        [Required] public string SelfieUrl { get; set; }
    }
}
