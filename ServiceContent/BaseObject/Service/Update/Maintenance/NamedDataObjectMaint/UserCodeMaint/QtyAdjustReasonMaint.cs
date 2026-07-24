namespace Opcenter.Execution.Services.ServiceContent
{
    ///    @Description Maint service for QtyAdjustReason.
    ///    @notice This wrapper relies on Siemens Opcenter Execution runtime environment. Do not use without valid Opcenter license.
    ///    @author lichong
    public class QtyAdjustReasonMaint : UserCodeMaint
    {
        public QtyAdjustReasonChanges? ObjectChanges { get; set; }

        public QtyAdjustReasonRef? ObjectToChange { get; set; }

    }
}
