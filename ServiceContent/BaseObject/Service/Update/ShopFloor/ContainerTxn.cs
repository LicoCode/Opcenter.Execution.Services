namespace Opcenter.Execution.Services.ServiceContent
{
    ///    @Description Services that update or create containers.  Container updates always write out history information.
    ///    @Source Siemens Opcenter Execution
    ///    @author lichong
    public abstract class ContainerTxn : ShopFloor
    {
        public ContainerRef? Container { get; set; }

    }
}
