namespace Opcenter.Execution.Services.ServiceContent
{
    ///    @Description Reason codes for replacing container
    ///    @Source Siemens Opcenter Execution
    ///    @author lichong
    public class ReplaceReasonMaint : UserCodeMaint
    {
        public ReplaceReasonChanges? ObjectChanges { get; set; }

        public ReplaceReasonRef? ObjectToChange { get; set; }

    }
}
