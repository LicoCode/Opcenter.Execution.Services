namespace Opcenter.Execution.Services.ServiceContent
{
    ///    @Description Start is used to create a container or a multi-level container structure.
    ///    @notice This wrapper relies on Siemens Opcenter Execution runtime environment. Do not use without valid Opcenter license.
    ///    @author lichong
    public class Start : ContainerTxn
    {
        public CurrentStatusStartDetails? CurrentStatusDetails { get; set; }

        public StartDetails? Details { get; set; }

    }
}
