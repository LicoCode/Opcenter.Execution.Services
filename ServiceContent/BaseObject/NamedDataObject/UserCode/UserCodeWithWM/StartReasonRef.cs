namespace Opcenter.Execution.Services.ServiceContent
{
    ///    @Description Each Container has an associated Start Code. Start Codes are available for selection criteria on WIP Status Inquiries and for transaction reporting (based on the transaction history).
    ///    @Source Siemens Opcenter Execution
    ///    @author lichong
    public class StartReasonRef : UserCodeWithWMRef
    {
        public StartReasonRef(string Name) : base(Name){}
    }
}
