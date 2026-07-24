namespace Opcenter.Execution.Services.ServiceContent
{
    ///    @Description A list of print queues in the system.
    ///    @Source Siemens Opcenter Execution
    ///    @author lichong
    public class PrintQueueChanges : NamedDataObjectChanges
    {
        public EncodingTypeEnum? EncodingType { get; set; }

        public bool? OutputToFile { get; set; }

        public string? PrintFile { get; set; }

        public string? PrintQueue { get; set; }

    }
}
