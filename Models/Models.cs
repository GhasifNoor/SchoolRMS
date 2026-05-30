namespace SchoolRMS.Models
{
    public static class Grades
    {
        public static string GetGrade(double pct)
        {
            if (pct >= 90) return "A+";
            if (pct >= 80) return "A";
            if (pct >= 70) return "B+";
            if (pct >= 60) return "B";
            if (pct >= 50) return "C";
            if (pct >= 40) return "D";
            return "F";
        }

        public static string GetRemarks(double pct)
        {
            if (pct >= 90) return "Outstanding";
            if (pct >= 80) return "Excellent";
            if (pct >= 70) return "Very Good";
            if (pct >= 60) return "Good";
            if (pct >= 50) return "Satisfactory";
            if (pct >= 40) return "Pass";
            return "Fail";
        }

        public static bool IsPassing(double pct) => pct >= 40;
    }

    public static class Session
    {
        public static int    UserId    { get; set; }
        public static string Username  { get; set; }
        public static string Role      { get; set; }
        public static int    StudentId { get; set; }
    }
}
