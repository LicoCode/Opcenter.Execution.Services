namespace Opcenter.Execution.Services.ServiceContent
{
    ///    @Description Maint service for Operation.
    ///    @notice This wrapper relies on Siemens Opcenter Execution runtime environment. Do not use without valid Opcenter license.
    ///    @author lichong
    public class OperationMaint : NamedDataObjectMaint
    {
        public OperationChanges? ObjectChanges { get; set; }

        public OperationRef? ObjectToChange { get; set; }

    }
}
