namespace Opcenter.Execution.Services.ServiceContent
{
    ///    @Description Maint service for QtyAdjustReason.
    ///    @Source Siemens Opcenter Execution
    ///    @author lichong
    public class QtyAdjustReasonMaint : UserCodeMaint
    {
        public QtyAdjustReasonChanges? ObjectChanges { get; set; }

        public QtyAdjustReasonRef? ObjectToChange { get; set; }

    }
}
