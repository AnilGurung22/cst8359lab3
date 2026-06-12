using System.ComponentModel.DataAnnotations;

namespace Lab3_WorkshopRsvp.Models
{
    public class Rsvp
    {
        [Required]
        [Display(Name = "Full Name")]
        public string FullName { get; set; }

        [Display(Name = "Needs Accommodation")]
        public bool NeedsAccommodation { get; set; }

        [Required]
        [Display(Name = "Workshop Title")]
        public string WorkshopTitle { get; set; }
    }
}