namespace Opcenter.Execution.Services.ServiceContent
{
    ///    @Description ChangeQty is used to update the quantity of a container or of a multi-level cotainer structure.  
    ///    @notice This wrapper relies on Siemens Opcenter Execution runtime environment. Do not use without valid Opcenter license.
    ///    @author lichong
    public class ChangeQty : ContainerTxn
    {
        public ICollection<ChangeQtyDetails>? ServiceDetails { get; set; }

    }
}
