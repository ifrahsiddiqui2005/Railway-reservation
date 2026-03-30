using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Identity;

namespace RailwaySystem.Web.Models
{
    public class ApplicationUser : IdentityUser
    {
        public string? FullName { get; set; }
        public string UserType { get; set; } = "Customer"; // Admin or Customer
    }

    public class Station
    {
        [Key]
        public string StationId { get; set; } = Guid.NewGuid().ToString();
        [Required]
        public string StationCode { get; set; } = string.Empty;
        [Required]
        public string StationName { get; set; } = string.Empty;
        public string? DivisionName { get; set; }
    }

    public class RouteMaster
    {
        [Key]
        public int Id { get; set; }
        [Required]
        public string RouteName { get; set; } = string.Empty;
        public virtual ICollection<TrainSchedule> Schedules { get; set; } = new List<TrainSchedule>();
    }

    public class Train
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int TrainNo { get; set; }
        [Required]
        public string TrainName { get; set; } = string.Empty;
        public bool UpStatus { get; set; }
        public int RouteId { get; set; }
        [ForeignKey("RouteId")]
        public virtual RouteMaster? Route { get; set; }
        
        public int AC1_Coaches { get; set; }
        public int AC2_Coaches { get; set; }
        public int AC3_Coaches { get; set; }
        public int Sleeper_Coaches { get; set; }
        public int General_Coaches { get; set; }
        public int TotalCompartments { get; set; }
    }

    public class TrainSchedule
    {
        [Key]
        public int Id { get; set; }
        public int TrainNo { get; set; }
        [ForeignKey("TrainNo")]
        public virtual Train? Train { get; set; }
        
        public string StationId { get; set; } = string.Empty;
        [ForeignKey("StationId")]
        public virtual Station? Station { get; set; }
        
        public TimeSpan ArrivalTime { get; set; }
        public TimeSpan DepartureTime { get; set; }
        public double Distance { get; set; }
        public int StopOrder { get; set; }
    }

    public class FareRule
    {
        [Key]
        public int Id { get; set; }
        [Required]
        public string ClassType { get; set; } = string.Empty; // AC1, AC2, AC3, Sleeper, General
        public decimal BaseFare { get; set; }
        public decimal PerKmRate { get; set; }
    }

    public class DayMaster
    {
        [Key]
        public int Id { get; set; }
        public int TrainNo { get; set; }
        [ForeignKey("TrainNo")]
        public virtual Train? Train { get; set; }
        public int DayOfWeek { get; set; } // 0-6
    }

    public class Reservation
    {
        [Key]
        [StringLength(10)]
        public string PNR { get; set; } = string.Empty;
        public string UserId { get; set; } = string.Empty;
        [ForeignKey("UserId")]
        public virtual ApplicationUser? User { get; set; }
        
        public int TrainNo { get; set; }
        [ForeignKey("TrainNo")]
        public virtual Train? Train { get; set; }
        
        [DataType(DataType.Date)]
        public DateTime JourneyDate { get; set; }
        
        public string FromStationId { get; set; } = string.Empty;
        public string ToStationId { get; set; } = string.Empty;
        
        public string Class { get; set; } = string.Empty;
        public decimal TotalFare { get; set; }
        public string Status { get; set; } = "Confirmed"; // Confirmed, Cancelled, Waiting
        public DateTime BookingDate { get; set; } = DateTime.Now;
        
        public virtual ICollection<PassengerDetail> Passengers { get; set; } = new List<PassengerDetail>();
    }

    public class PassengerDetail
    {
        [Key]
        public int Id { get; set; }
        public string PNR { get; set; } = string.Empty;
        [ForeignKey("PNR")]
        public virtual Reservation? Reservation { get; set; }
        
        [Required]
        public string Name { get; set; } = string.Empty;
        public int Age { get; set; }
        public string Gender { get; set; } = string.Empty;
        public string? SeatNo { get; set; }
        public string? CoachNo { get; set; }
    }

    public class Cancellation
    {
        [Key]
        public int Id { get; set; }
        public string PNR { get; set; } = string.Empty;
        [ForeignKey("PNR")]
        public virtual Reservation? Reservation { get; set; }
        
        public DateTime CancellationDate { get; set; } = DateTime.Now;
        public decimal RefundAmount { get; set; }
        public decimal CancellationFees { get; set; }
    }
}
