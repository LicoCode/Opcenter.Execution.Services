namespace Opcenter.Execution.Services.ServiceContent
{
    ///    @Description ERP Production Order status.  Can include values like "Released", "Completed", "In Process", "Closed", "Cancelled"
    ///    @Source Siemens Opcenter Execution
    ///    @author lichong
    public class OrderStatusMaint : UserCodeMaint
    {
        public OrderStatusChanges? ObjectChanges { get; set; }

        public OrderStatusRef? ObjectToChange { get; set; }

    }
}
