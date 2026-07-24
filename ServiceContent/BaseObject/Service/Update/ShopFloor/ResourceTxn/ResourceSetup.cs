namespace Opcenter.Execution.Services.ServiceContent
{
    ///    @Description Resource setup service.
    ///    @Source Siemens Opcenter Execution
    ///    @author lichong
    public class ResourceSetup : ResourceTxn
    {
        public ResourceStatusCodeRef? ResourceStatusCode { get; set; }

        public ResourceStatusReasonRef? ResourceStatusReason { get; set; }

    }
}
