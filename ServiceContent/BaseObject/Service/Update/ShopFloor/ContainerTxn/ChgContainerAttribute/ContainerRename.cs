namespace Opcenter.Execution.Services.ServiceContent
{
    ///    @Description Rename container
    ///    @notice This wrapper relies on Siemens Opcenter Execution runtime environment. Do not use without valid Opcenter license.
    ///    @author lichong
    public class ContainerRename : ChgContainerAttribute
    {
        public ContainerRenameDetail? ServiceDetail { get; set; }

    }
}
