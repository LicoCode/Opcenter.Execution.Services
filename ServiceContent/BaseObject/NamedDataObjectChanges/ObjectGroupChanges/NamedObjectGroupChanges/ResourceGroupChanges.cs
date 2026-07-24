namespace Opcenter.Execution.Services.ServiceContent
{
    ///    @Description Changes CDO for ResourceGroup.
    ///    @Source Siemens Opcenter Execution
    ///    @author lichong
    public class ResourceGroupChanges : NamedObjectGroupChanges
    {
        public ICollection<ResourceRef>? Entries { get; set; }

        public ICollection<ResourceGroupRef>? Groups { get; set; }

    }
}
