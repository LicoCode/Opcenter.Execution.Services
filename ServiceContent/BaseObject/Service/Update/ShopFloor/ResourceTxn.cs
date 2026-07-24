namespace Opcenter.Execution.Services.ServiceContent
{
    ///    @Description Services that update the status of resources. Resource transactions always write out history information.
    ///    @notice This wrapper relies on Siemens Opcenter Execution runtime environment. Do not use without valid Opcenter license.
    ///    @author lichong
    public abstract class ResourceTxn : ShopFloor
    {
        public ResourceRef? Resource { get; set; }

    }
}
