namespace Opcenter.Execution.Services.ServiceContent
{
    ///    @Description Maint service for Operation.
    ///    @Source Siemens Opcenter Execution
    ///    @author lichong
    public class OperationMaint : NamedDataObjectMaint
    {
        public OperationChanges? ObjectChanges { get; set; }

        public OperationRef? ObjectToChange { get; set; }

    }
}
