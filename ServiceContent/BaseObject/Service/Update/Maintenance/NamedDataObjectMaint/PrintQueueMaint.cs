namespace Opcenter.Execution.Services.ServiceContent
{
    ///    @Description A list of print queues in the system.
    ///    @Source Siemens Opcenter Execution
    ///    @author lichong
    public class PrintQueueMaint : NamedDataObjectMaint
    {
        public PrintQueueChanges? ObjectChanges { get; set; }

        public PrintQueueRef? ObjectToChange { get; set; }

    }
}
