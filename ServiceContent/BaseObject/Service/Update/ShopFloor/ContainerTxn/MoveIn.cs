namespace Opcenter.Execution.Services.ServiceContent
{
    ///    @Description The Move In service changes the container status from "In Queue" to In Process."  Specifically, it sets the "InProcess" attribute of the container to "True".  The Move In service is only required when the "Use Queue" option is set to "True" for the operation.
    ///    @notice This wrapper relies on Siemens Opcenter Execution runtime environment. Do not use without valid Opcenter license.
    ///    @author lichong
    public class MoveIn : ContainerTxn
    {
        public ResourceRef? Resource { get; set; }

    }
}
