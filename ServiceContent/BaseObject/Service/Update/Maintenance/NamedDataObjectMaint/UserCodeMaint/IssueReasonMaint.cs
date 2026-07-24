namespace Opcenter.Execution.Services.ServiceContent
{
    ///    @Description Maintain Issue Reasons
    ///    @Source Siemens Opcenter Execution
    ///    @author lichong
    public class IssueReasonMaint : UserCodeMaint
    {
        public IssueReasonChanges? ObjectChanges { get; set; }

        public IssueReasonRef? ObjectToChange { get; set; }

    }
}
