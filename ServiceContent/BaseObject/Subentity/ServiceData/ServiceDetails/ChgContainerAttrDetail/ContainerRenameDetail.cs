namespace Opcenter.Execution.Services.ServiceContent
{
    ///    @Description Rename container
    ///    @notice This wrapper relies on Siemens Opcenter Execution runtime environment. Do not use without valid Opcenter license.
    ///    @author lichong
    public class ContainerRenameDetail : ChgContainerAttrDetail
    {
        public string? NewName { get; set; }

    }
}
