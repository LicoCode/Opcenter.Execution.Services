namespace Opcenter.Execution.Services.ServiceContent
{
    ///    @Description Each Container has an associated Start Code. Start Codes are available for selection criteria on WIP Status Inquiries and for transaction reporting (based on the transaction history).
    ///    @notice This wrapper relies on Siemens Opcenter Execution runtime environment. Do not use without valid Opcenter license.
    ///    @author lichong
    public class StartReasonRef : UserCodeWithWMRef
    {
        public StartReasonRef(string Name) : base(Name){}
    }
}
