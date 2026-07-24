namespace Opcenter.Execution.Services.ServiceContent
{
    ///    @Description The Component Remove transaction provides the ability to indicate any manufacturing situation, where component materials are separated from their WIP product . Scrap, Return to Stock and Component transfers between Containers are examples of why a component might be removed.
    ///    @notice This wrapper relies on Siemens Opcenter Execution runtime environment. Do not use without valid Opcenter license.
    ///    @author lichong
    public class ComponentRemove : ContainerTxn
    {
        public ICollection<RemovalCandidate>? ServiceDetails { get; set; }

    }
}
