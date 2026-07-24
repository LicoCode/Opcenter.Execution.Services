namespace Opcenter.Execution.Services.ServiceContent
{
    ///    @Description The Split transaction is used to create a new container from an existing container.  The quantity split is added to the newly created container and subtracted from the existing container, preserving mass balance.  By default, all attributes (other than the quantity fields and the name) of the new container are the same as the attributes of the existing container.
    ///    @notice This wrapper relies on Siemens Opcenter Execution runtime environment. Do not use without valid Opcenter license.
    ///    @author lichong
    public class Split : ContainerTxn
    {
        public bool? AutoNumber { get; set; }

        public bool? CloseWhenEmpty { get; set; }

        public string? ToContainerName { get; set; }

    }
}
