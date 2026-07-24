namespace Opcenter.Execution.Services.ServiceContent
{
    ///    @Description The Associate transaction is used to create the connection between a parent container and its child container(s).  This allows the user to perform subsequent Move-type transactions on the newly associated parent.
    ///    @notice This wrapper relies on Siemens Opcenter Execution runtime environment. Do not use without valid Opcenter license.
    ///    @author lichong
    public class Associate : ContainerTxn
    {
        public ICollection<ContainerRef>? ChildContainers { get; set; }

    }
}
