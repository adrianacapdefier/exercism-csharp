using System.Globalization;

static class Appointment
{
    public static DateTime Schedule(string appointmentDateDescription)=>DateTime.Parse(appointmentDateDescription);

    public static bool HasPassed(DateTime appointmentDate)=>appointmentDate<DateTime.Now;

    public static bool IsAfternoonAppointment(DateTime appointmentDate)=>(appointmentDate.Hour>=12 && appointmentDate.Hour<18);

    public static string Description(DateTime appointmentDate){

        string description=appointmentDate.ToString();
        return $"You have an appointment on {description}.";
    }

    public static DateTime AnniversaryDate()=>new DateTime(2026, 9, 15, 0, 0, 0);
}
