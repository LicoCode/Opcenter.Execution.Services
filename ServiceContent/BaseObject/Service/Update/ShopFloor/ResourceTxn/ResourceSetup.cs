namespace Opcenter.Execution.Services.ServiceContent
{
    ///    @Description Resource setup service.
    ///    @notice This wrapper relies on Siemens Opcenter Execution runtime environment. Do not use without valid Opcenter license.
    ///    @author lichong
    public class ResourceSetup : ResourceTxn
    {
        public ResourceStatusCodeRef? ResourceStatusCode { get; set; }

        public ResourceStatusReasonRef? ResourceStatusReason { get; set; }

    }
}
