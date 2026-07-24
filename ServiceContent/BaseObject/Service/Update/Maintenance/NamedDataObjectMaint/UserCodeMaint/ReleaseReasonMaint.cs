namespace Opcenter.Execution.Services.ServiceContent
{
    ///    @Description ReleaseReason
    ///    @Source Siemens Opcenter Execution
    ///    @author lichong
    public class ReleaseReasonMaint : UserCodeMaint
    {
        public ReleaseReasonChanges? ObjectChanges { get; set; }

        public ReleaseReasonRef? ObjectToChange { get; set; }

    }
}
