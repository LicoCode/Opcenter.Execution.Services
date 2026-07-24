namespace Opcenter.Execution.Services.ServiceContent
{
    ///    @Description Provides a mechanism to record material defects that do not immediately result in removal or scrap. This transaction should be applicable to both Containers and , separately , to Container Component Items in a Bill of Material
    ///    @Source Siemens Opcenter Execution
    ///    @author lichong
    public abstract class Defect : ContainerTxn
    {
    }
}
