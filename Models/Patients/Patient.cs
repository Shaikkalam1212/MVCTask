using System;


namespace MicrocareMVC.Models.Patients;
public class Patient
{
    public int Id { get; set; }

    public string PatientName { get; set; } 
    public string? Payer { get; set; }
    public string? Gender { get; set; }
    public string? MaritalStatus { get; set; }

    public string? IdentifierType { get; set; }
    public string? DocumentId { get; set; }

    public string? PolicyHolderName { get; set; }
    public string? PolicyNo { get; set; }

    public DateTime? BirthDate { get; set; }

    public string? Occupation { get; set; }
    public string? ClassName { get; set; }
    public string? MobileNo { get; set; }

    public decimal? Deductibles { get; set; }

    public bool NewBorn { get; set; }

    public bool IsTransfer { get; set; } = false; // default false

    public bool Referral { get; set; }

    public DateTime Date { get; set; }

    public string? Status { get; set; }
}
