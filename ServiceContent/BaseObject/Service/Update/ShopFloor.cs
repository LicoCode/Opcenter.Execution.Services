namespace Opcenter.Execution.Services.ServiceContent
{
    ///    @Description Services that update either of the two primary shop floor tracking entities (containers and resources).
    ///    @Source Siemens Opcenter Execution
    ///    @author lichong
    public abstract class ShopFloor : Update
    {
        public PrintQueueRef? PrintQueue { get; set; }

    }
}
