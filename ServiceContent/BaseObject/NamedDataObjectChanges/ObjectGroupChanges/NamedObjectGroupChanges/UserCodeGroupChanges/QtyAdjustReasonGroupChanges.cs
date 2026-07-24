namespace Opcenter.Execution.Services.ServiceContent
{
    ///    @Description Qty adjust reason group changes
    ///    @Source Siemens Opcenter Execution
    ///    @author lichong
    public class QtyAdjustReasonGroupChanges : UserCodeGroupChanges
    {
        public ICollection<QtyAdjustReasonRef>? Entries { get; set; }

        public ICollection<QtyAdjustReasonGroupRef>? Groups { get; set; }

    }
}
