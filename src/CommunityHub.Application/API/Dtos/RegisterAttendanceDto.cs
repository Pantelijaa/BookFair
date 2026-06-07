using System;
using System.Collections.Generic;
using System.Text;

// Prijava/otkazivanje prisustva (2.8)
public class RegisterAttendanceDto
{
    public long AssemblyId { get; set; }
    public long UserId { get; set; }       // stanar
    public long BuildingId { get; set; }   // koja zgrada (za proveru članstva)
    public bool IsAttending { get; set; }  // true = prijava, false = otkaz
}
