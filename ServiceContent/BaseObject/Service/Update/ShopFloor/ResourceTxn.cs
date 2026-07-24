namespace Opcenter.Execution.Services.ServiceContent
{
    ///    @Description Services that update the status of resources. Resource transactions always write out history information.
    ///    @Source Siemens Opcenter Execution
    ///    @author lichong
    public abstract class ResourceTxn : ShopFloor
    {
        public ResourceRef? Resource { get; set; }

    }
}
