namespace Opcenter.Execution.Services.ServiceContent
{
    ///    @Description Maint service for Employee.
    ///    @Source Siemens Opcenter Execution
    ///    @author lichong
    public class EmployeeMaint : NamedDataObjectMaint
    {
        public EmployeeChanges? ObjectChanges { get; set; }

        public EmployeeRef? ObjectToChange { get; set; }

    }
}
