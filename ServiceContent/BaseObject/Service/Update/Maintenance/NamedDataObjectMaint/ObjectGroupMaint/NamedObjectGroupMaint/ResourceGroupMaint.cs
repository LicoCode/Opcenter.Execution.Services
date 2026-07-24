namespace Opcenter.Execution.Services.ServiceContent
{
    ///    @Description Maint service for ResourceGroup.
    ///    @Source Siemens Opcenter Execution
    ///    @author lichong
    public class ResourceGroupMaint : NamedObjectGroupMaint
    {
        public ResourceGroupChanges? ObjectChanges { get; set; }

        public ResourceGroupRef? ObjectToChange { get; set; }

    }
}
