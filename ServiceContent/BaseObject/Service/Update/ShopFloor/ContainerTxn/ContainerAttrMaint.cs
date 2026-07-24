namespace Opcenter.Execution.Services.ServiceContent
{
    ///    @Description Change the user attributes on a container
    ///    @notice This wrapper relies on Siemens Opcenter Execution runtime environment. Do not use without valid Opcenter license.
    ///    @author lichong
    public class ContainerAttrMaint : ContainerTxn
    {
        public ICollection<ContainerAttrDetail>? ServiceDetails { get; set; }

    }
}
