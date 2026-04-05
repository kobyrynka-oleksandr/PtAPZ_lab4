using PtAPZ_lab4.Application.DTOs;
using System.ComponentModel.DataAnnotations;

public class CreateListingDto
{
    [Required, MaxLength(100)] public string Title { get; set; }
    [Required, MaxLength(2000)] public string Description { get; set; }
    [Required] public string PropertyType { get; set; }
    [Required] public AddressDto Address { get; set; }
    [Required] public decimal Price { get; set; }
    [Required] public decimal Area { get; set; }
    [Required] public int Rooms { get; set; }
    public List<string> Amenities { get; set; }
    [Required] public DateTime AvailableFrom { get; set; }
}