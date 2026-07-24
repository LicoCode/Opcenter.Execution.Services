namespace Opcenter.Execution.Services.ServiceContent
{
    ///    @Description ERP Production Order status.  Can include values like "Released", "Completed", "In Process", "Closed", "Cancelled"
    ///    @notice This wrapper relies on Siemens Opcenter Execution runtime environment. Do not use without valid Opcenter license.
    ///    @author lichong
    public class OrderStatusRef : UserCodeRef
    {
        public OrderStatusRef(string Name) : base(Name){}
    }
}
