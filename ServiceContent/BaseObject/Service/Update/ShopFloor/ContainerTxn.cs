namespace Opcenter.Execution.Services.ServiceContent
{
    ///    @Description Services that update or create containers.  Container updates always write out history information.
    ///    @notice This wrapper relies on Siemens Opcenter Execution runtime environment. Do not use without valid Opcenter license.
    ///    @author lichong
    public abstract class ContainerTxn : ShopFloor
    {
        public ContainerRef? Container { get; set; }

    }
}
