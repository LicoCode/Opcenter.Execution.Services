namespace Opcenter.Execution.Services.ServiceContent
{
    ///    @Description ChangeQty is used to update the quantity of a container or of a multi-level cotainer structure.  
    ///    @Source Siemens Opcenter Execution
    ///    @author lichong
    public class ChangeQty : ContainerTxn
    {
        public ICollection<ChangeQtyDetails>? ServiceDetails { get; set; }

    }
}
