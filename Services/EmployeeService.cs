namespace aspnetcore.Services
{
    public class EmployeeService : IEmployeeService
    {
        private readonly Guid _serviceid;
        public EmployeeService() {
            _serviceid = Guid.NewGuid();
            Console.WriteLine($"EmployeeService Created:{_serviceid}");

        }
        public Guid GetServiceId()
        {
            return _serviceid;
        }
        public string GetEmployeeName()
        {
            return "Mani - Senior Tech Lead";
        }
    }
}
