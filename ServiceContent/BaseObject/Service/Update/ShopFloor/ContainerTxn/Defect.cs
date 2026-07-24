namespace Opcenter.Execution.Services.ServiceContent
{
    ///    @Description Provides a mechanism to record material defects that do not immediately result in removal or scrap. This transaction should be applicable to both Containers and , separately , to Container Component Items in a Bill of Material
    ///    @notice This wrapper relies on Siemens Opcenter Execution runtime environment. Do not use without valid Opcenter license.
    ///    @author lichong
    public abstract class Defect : ContainerTxn
    {
    }
}
