using System;
using System.Collections.Generic;

namespace WorkScheduleApp
{
    public class Employee
    {
        public string Name { get; set; }
        public System.Drawing.Color LightColor { get; set; }
        public System.Drawing.Color DarkColor { get; set; }
        public DateTime StartDate { get; set; }
        public List<DateTime> Vacations { get; set; } = new List<DateTime>();
        public Dictionary<DateTime, Employee> SwapDates { get; set; } = new Dictionary<DateTime, Employee>(); 

        public Employee(string name, System.Drawing.Color Lcolor, System.Drawing.Color Dcolor, DateTime startDate)
        {
            Name = name;
            LightColor = Lcolor;
            DarkColor = Dcolor;
            StartDate = startDate;
        }

        public bool IsWorking(DateTime date)
        {
            if (Vacations.Contains(date.Date))
            {
                return false;
            }
            if (Name == Global.AdminLogin)
            {
                DayOfWeek day = date.DayOfWeek;
                return day >= DayOfWeek.Monday && day <= DayOfWeek.Friday;
            }
            else
            {
                long daysSinceStart = (date.Date - StartDate.Date).Days;
                int cycleLength = 4; 
                int positionInCycle = (int)(daysSinceStart % cycleLength);
                return positionInCycle == 0; 
            }
        }
    }
}