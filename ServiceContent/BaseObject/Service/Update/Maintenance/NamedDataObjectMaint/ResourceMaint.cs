namespace Opcenter.Execution.Services.ServiceContent
{
    ///    @Description Maint service for Resource.
    ///    @notice This wrapper relies on Siemens Opcenter Execution runtime environment. Do not use without valid Opcenter license.
    ///    @author lichong
    public class ResourceMaint : NamedDataObjectMaint
    {
        public ResourceChanges? ObjectChanges { get; set; }

        public ResourceRef? ObjectToChange { get; set; }

    }
}
