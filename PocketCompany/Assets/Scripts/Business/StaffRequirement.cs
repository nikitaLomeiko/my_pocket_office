namespace PocketCompany.Business
{
    public readonly struct StaffRequirement
    {
        public StaffRequirement(Specialty specialty, EmployeeLevel minLevel)
        {
            Specialty = specialty;
            MinLevel = minLevel;
        }

        public Specialty Specialty { get; }

        public EmployeeLevel MinLevel { get; }

        public bool IsMetBy(Employee employee)
        {
            return employee.IsSuper || (employee.Specialty == Specialty && employee.Level >= MinLevel);
        }
    }
}
