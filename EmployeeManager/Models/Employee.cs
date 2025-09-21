using System;

namespace EmployeeManager.Models
{
    public class Employee
    {
        public int Id { get; set; }
        public string FirstName { get; set; }
        public string SecondName { get; set; }
        public string LastName { get; set; }
        public DateTime? EmploymentDate { get; set; }
        public DateTime? TerminationDate { get; set; }
        public int StatusId { get; set; }
        public string StatusName { get; set; }
        public int DepartmentId { get; set; }
        public string DepartmentName { get; set; }
        public int PositionId { get; set; }
        public string PositionName { get; set; }

        public string FullName
        {
            get
            {
                string firstInitial = string.IsNullOrEmpty(FirstName) ? "" : FirstName.Substring(0, 1) + ".";
                string secondInitial = string.IsNullOrEmpty(SecondName) ? "" : " " + SecondName.Substring(0, 1) + ".";
                return $"{LastName} {firstInitial}{secondInitial}".Trim();
            }
        }

        public bool IsTerminated
        {
            get { return TerminationDate.HasValue; }
        }
    }
}
