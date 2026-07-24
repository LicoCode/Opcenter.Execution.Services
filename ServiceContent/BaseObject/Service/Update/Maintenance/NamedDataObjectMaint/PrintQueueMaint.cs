namespace Opcenter.Execution.Services.ServiceContent
{
    ///    @Description A list of print queues in the system.
    ///    @notice This wrapper relies on Siemens Opcenter Execution runtime environment. Do not use without valid Opcenter license.
    ///    @author lichong
    public class PrintQueueMaint : NamedDataObjectMaint
    {
        public PrintQueueChanges? ObjectChanges { get; set; }

        public PrintQueueRef? ObjectToChange { get; set; }

    }
}
