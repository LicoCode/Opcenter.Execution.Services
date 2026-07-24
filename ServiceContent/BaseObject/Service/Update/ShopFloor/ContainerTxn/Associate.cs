namespace Opcenter.Execution.Services.ServiceContent
{
    ///    @Description The Associate transaction is used to create the connection between a parent container and its child container(s).  This allows the user to perform subsequent Move-type transactions on the newly associated parent.
    ///    @Source Siemens Opcenter Execution
    ///    @author lichong
    public class Associate : ContainerTxn
    {
        public ICollection<ContainerRef>? ChildContainers { get; set; }

    }
}
