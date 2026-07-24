namespace Opcenter.Execution.Services.ServiceContent
{
    ///    @Description Changes CDO for Resource.
    ///    @notice This wrapper relies on Siemens Opcenter Execution runtime environment. Do not use without valid Opcenter license.
    ///    @author lichong
    public class ResourceChanges : NamedDataObjectChanges
    {
        public FactoryRef? Factory { get; set; }

        public ResourceTypeRef? ResourceType { get; set; }

    }
}
