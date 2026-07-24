namespace Opcenter.Execution.Services.ServiceContent
{
    ///    @Description Maint service for ContainerLevel.
    ///    @notice This wrapper relies on Siemens Opcenter Execution runtime environment. Do not use without valid Opcenter license.
    ///    @author lichong
    public class ContainerLevelMaint : NamedDataObjectMaint
    {
        public ContainerLevelChanges? ObjectChanges { get; set; }

        public ContainerLevelRef? ObjectToChange { get; set; }

    }
}
