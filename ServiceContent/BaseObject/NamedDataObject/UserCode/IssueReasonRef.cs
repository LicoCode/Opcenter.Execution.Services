namespace Opcenter.Execution.Services.ServiceContent
{
    ///    @Description A list of reason codes that describe the purpose of a component issue.
    ///    @notice This wrapper relies on Siemens Opcenter Execution runtime environment. Do not use without valid Opcenter license.
    ///    @author lichong
    public class IssueReasonRef : UserCodeRef
    {
        public IssueReasonRef(string Name) : base(Name){}
    }
}
