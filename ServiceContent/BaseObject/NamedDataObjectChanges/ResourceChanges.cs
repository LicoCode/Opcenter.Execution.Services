namespace Opcenter.Execution.Services.ServiceContent
{
    ///    @Description Changes CDO for Resource.
    ///    @Source Siemens Opcenter Execution
    ///    @author lichong
    public class ResourceChanges : NamedDataObjectChanges
    {
        public FactoryRef? Factory { get; set; }

        public ResourceTypeRef? ResourceType { get; set; }

    }
}
