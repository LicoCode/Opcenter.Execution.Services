namespace Opcenter.Execution.Services.ServiceContent
{
    ///    @Description Maint service for LossReason.
    ///    @Source Siemens Opcenter Execution
    ///    @author lichong
    public class LossReasonMaint : UserCodeMaint
    {
        public LossReasonChanges? ObjectChanges { get; set; }

        public LossReasonRef? ObjectToChange { get; set; }

    }
}
