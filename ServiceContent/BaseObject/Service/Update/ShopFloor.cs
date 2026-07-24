namespace Opcenter.Execution.Services.ServiceContent
{
    ///    @Description Services that update either of the two primary shop floor tracking entities (containers and resources).
    ///    @notice This wrapper relies on Siemens Opcenter Execution runtime environment. Do not use without valid Opcenter license.
    ///    @author lichong
    public abstract class ShopFloor : Update
    {
        public PrintQueueRef? PrintQueue { get; set; }

    }
}
