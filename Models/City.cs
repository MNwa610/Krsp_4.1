using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace TouristGuide.Models;

public class City
{
    public int Id { get; set; }

    [Required]
    public string Name { get; set; } = "";

    public string Region { get; set; } = "";
    public int Population { get; set; }
    public string History { get; set; } = "";
    public string CoatOfArmsUrl { get; set; } = "";
    public string ImageUrl { get; set; } = "";

    public List<Attraction> Attractions { get; set; } = new();
}