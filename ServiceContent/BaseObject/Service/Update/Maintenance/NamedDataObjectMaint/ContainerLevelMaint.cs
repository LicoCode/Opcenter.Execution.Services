namespace Opcenter.Execution.Services.ServiceContent
{
    ///    @Description Maint service for ContainerLevel.
    ///    @Source Siemens Opcenter Execution
    ///    @author lichong
    public class ContainerLevelMaint : NamedDataObjectMaint
    {
        public ContainerLevelChanges? ObjectChanges { get; set; }

        public ContainerLevelRef? ObjectToChange { get; set; }

    }
}
