namespace Opcenter.Execution.Services.ServiceContent
{
    ///    @Description Change the user attributes on a container
    ///    @Source Siemens Opcenter Execution
    ///    @author lichong
    public class ContainerAttrMaint : ContainerTxn
    {
        public ICollection<ContainerAttrDetail>? ServiceDetails { get; set; }

    }
}
