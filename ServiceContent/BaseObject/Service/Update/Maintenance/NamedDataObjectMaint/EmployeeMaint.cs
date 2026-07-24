namespace Opcenter.Execution.Services.ServiceContent
{
    ///    @Description Maint service for Employee.
    ///    @notice This wrapper relies on Siemens Opcenter Execution runtime environment. Do not use without valid Opcenter license.
    ///    @author lichong
    public class EmployeeMaint : NamedDataObjectMaint
    {
        public EmployeeChanges? ObjectChanges { get; set; }

        public EmployeeRef? ObjectToChange { get; set; }

    }
}
