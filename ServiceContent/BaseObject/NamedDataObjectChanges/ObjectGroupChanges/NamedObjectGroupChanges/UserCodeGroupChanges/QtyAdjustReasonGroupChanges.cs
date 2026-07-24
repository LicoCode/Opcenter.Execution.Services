namespace Opcenter.Execution.Services.ServiceContent
{
    ///    @Description Qty adjust reason group changes
    ///    @notice This wrapper relies on Siemens Opcenter Execution runtime environment. Do not use without valid Opcenter license.
    ///    @author lichong
    public class QtyAdjustReasonGroupChanges : UserCodeGroupChanges
    {
        public ICollection<QtyAdjustReasonRef>? Entries { get; set; }

        public ICollection<QtyAdjustReasonGroupRef>? Groups { get; set; }

    }
}
