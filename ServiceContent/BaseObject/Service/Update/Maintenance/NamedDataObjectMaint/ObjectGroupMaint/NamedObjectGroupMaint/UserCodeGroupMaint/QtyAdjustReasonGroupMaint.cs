namespace Opcenter.Execution.Services.ServiceContent
{
    ///    @Description Qty adjust reason group maint
    ///    @notice This wrapper relies on Siemens Opcenter Execution runtime environment. Do not use without valid Opcenter license.
    ///    @author lichong
    public class QtyAdjustReasonGroupMaint : UserCodeGroupMaint
    {
        public QtyAdjustReasonGroupChanges? ObjectChanges { get; set; }

        public QtyAdjustReasonGroupRef? ObjectToChange { get; set; }

    }
}
