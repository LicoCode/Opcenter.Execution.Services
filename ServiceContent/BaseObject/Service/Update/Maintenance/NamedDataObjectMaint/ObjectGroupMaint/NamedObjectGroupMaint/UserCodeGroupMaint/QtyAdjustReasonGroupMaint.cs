namespace Opcenter.Execution.Services.ServiceContent
{
    ///    @Description Qty adjust reason group maint
    ///    @Source Siemens Opcenter Execution
    ///    @author lichong
    public class QtyAdjustReasonGroupMaint : UserCodeGroupMaint
    {
        public QtyAdjustReasonGroupChanges? ObjectChanges { get; set; }

        public QtyAdjustReasonGroupRef? ObjectToChange { get; set; }

    }
}
