using System;
using System.Collections.Generic;

namespace lab3Graduates.Models
{
    public class Graduate
    {
        public string FullName { get; set; }
        public string Faculty { get; set; }
        public string Department { get; set; }
        public string Specialty { get; set; }
        public int EnrollmentYear { get; set; }
        public int GraduationYear { get; set; }
        public List<string> CareerMovements { get; set; } = new List<string>();

        public string LastCareerMovement
        {
            get
            {
                if (CareerMovements == null || CareerMovements.Count == 0)
                    return "—";

                return CareerMovements[CareerMovements.Count - 1];
            }
        }
        public Graduate() { }

        public Graduate(string fullName, string faculty, string department,
                        string specialty, int enrollmentYear, int graduationYear,
                        List<string> careerMovements)
        {
            FullName = fullName;
            Faculty = faculty;
            Department = department;
            Specialty = specialty;
            EnrollmentYear = enrollmentYear;
            GraduationYear = graduationYear;
            CareerMovements = careerMovements ?? new List<string>();

        }

        public override string ToString()
        {
            return $"{FullName} ({Specialty}, {Faculty})";
        }
    }
}
