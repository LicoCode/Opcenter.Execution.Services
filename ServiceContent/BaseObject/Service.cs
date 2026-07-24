namespace Opcenter.Execution.Services.ServiceContent
{
    ///    @Description A service is a task that a user asks InSite to perform.  Services are the primary objects that a client application works with.
    ///    @notice This wrapper relies on Siemens Opcenter Execution runtime environment. Do not use without valid Opcenter license.
    ///    @author lichong
    public abstract class Service : BaseObject
    {
        public EmployeeRef? Employee { get; set; }

        public EmployeeRef? User { get; set; }

    }
}
