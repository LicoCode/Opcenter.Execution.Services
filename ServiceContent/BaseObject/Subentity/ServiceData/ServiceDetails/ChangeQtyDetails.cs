namespace Opcenter.Execution.Services.ServiceContent
{
    ///    @Description ChangeQtyDetails are the individual items a user inputs to specifically explain why the quantity is being changed.
    ///    @notice This wrapper relies on Siemens Opcenter Execution runtime environment. Do not use without valid Opcenter license.
    ///    @author lichong
    public abstract class ChangeQtyDetails : ServiceDetails
    {
        public double? Qty { get; set; }

        public UserCodeRef? ReasonCode { get; set; }

        public bool? RecordAllQty { get; set; }

    }
}
