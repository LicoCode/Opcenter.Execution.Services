namespace Opcenter.Execution.Services.ServiceContent
{
    ///    @Description Maintain Issue Reasons
    ///    @notice This wrapper relies on Siemens Opcenter Execution runtime environment. Do not use without valid Opcenter license.
    ///    @author lichong
    public class IssueReasonMaint : UserCodeMaint
    {
        public IssueReasonChanges? ObjectChanges { get; set; }

        public IssueReasonRef? ObjectToChange { get; set; }

    }
}
