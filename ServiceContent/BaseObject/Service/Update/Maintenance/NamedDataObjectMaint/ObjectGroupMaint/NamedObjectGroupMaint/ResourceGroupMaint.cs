namespace Opcenter.Execution.Services.ServiceContent
{
    ///    @Description Maint service for ResourceGroup.
    ///    @notice This wrapper relies on Siemens Opcenter Execution runtime environment. Do not use without valid Opcenter license.
    ///    @author lichong
    public class ResourceGroupMaint : NamedObjectGroupMaint
    {
        public ResourceGroupChanges? ObjectChanges { get; set; }

        public ResourceGroupRef? ObjectToChange { get; set; }

    }
}
