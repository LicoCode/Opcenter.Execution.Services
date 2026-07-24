namespace Opcenter.Execution.Services.ServiceContent
{
    ///    @Description Start is used to create a container or a multi-level container structure.
    ///    @Source Siemens Opcenter Execution
    ///    @author lichong
    public class Start : ContainerTxn
    {
        public CurrentStatusStartDetails? CurrentStatusDetails { get; set; }

        public StartDetails? Details { get; set; }

    }
}
