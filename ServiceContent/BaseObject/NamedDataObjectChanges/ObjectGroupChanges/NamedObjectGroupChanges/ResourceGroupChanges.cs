namespace Opcenter.Execution.Services.ServiceContent
{
    ///    @Description Changes CDO for ResourceGroup.
    ///    @notice This wrapper relies on Siemens Opcenter Execution runtime environment. Do not use without valid Opcenter license.
    ///    @author lichong
    public class ResourceGroupChanges : NamedObjectGroupChanges
    {
        public ICollection<ResourceRef>? Entries { get; set; }

        public ICollection<ResourceGroupRef>? Groups { get; set; }

    }
}
