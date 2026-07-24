namespace Opcenter.Execution.Services.ServiceContent
{
    ///    @Description Maint service for HoldReason.
    ///    @Source Siemens Opcenter Execution
    ///    @author lichong
    public class HoldReasonMaint : UserCodeWithWMMaint
    {
        public HoldReasonChanges? ObjectChanges { get; set; }

        public HoldReasonRef? ObjectToChange { get; set; }

    }
}
