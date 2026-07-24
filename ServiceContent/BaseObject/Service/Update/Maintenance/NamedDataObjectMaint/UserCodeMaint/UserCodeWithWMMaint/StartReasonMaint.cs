namespace Opcenter.Execution.Services.ServiceContent
{
    ///    @Description Maint service for StartReason.
    ///    @Source Siemens Opcenter Execution
    ///    @author lichong
    public class StartReasonMaint : UserCodeWithWMMaint
    {
        public StartReasonChanges? ObjectChanges { get; set; }

        public StartReasonRef? ObjectToChange { get; set; }

    }
}
