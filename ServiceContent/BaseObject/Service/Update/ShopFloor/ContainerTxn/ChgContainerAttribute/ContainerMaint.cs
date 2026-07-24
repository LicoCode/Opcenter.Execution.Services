namespace Opcenter.Execution.Services.ServiceContent
{
    ///    @Description Provides a service that allows changing the value of all container, container detail and current status attributes allowed to be updated.
    ///    @Source Siemens Opcenter Execution
    ///    @author lichong
    public class ContainerMaint : ChgContainerAttribute
    {
        public ContainerMaintDetail? ServiceDetail { get; set; }

    }
}
