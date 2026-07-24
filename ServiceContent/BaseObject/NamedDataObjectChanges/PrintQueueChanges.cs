namespace Opcenter.Execution.Services.ServiceContent
{
    ///    @Description A list of print queues in the system.
    ///    @notice This wrapper relies on Siemens Opcenter Execution runtime environment. Do not use without valid Opcenter license.
    ///    @author lichong
    public class PrintQueueChanges : NamedDataObjectChanges
    {
        public EncodingTypeEnum? EncodingType { get; set; }

        public bool? OutputToFile { get; set; }

        public string? PrintFile { get; set; }

        public string? PrintQueue { get; set; }

    }
}
