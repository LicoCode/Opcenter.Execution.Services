namespace Opcenter.Execution.Services.ServiceContent
{
    ///    @Description Maint service for Resource.
    ///    @Source Siemens Opcenter Execution
    ///    @author lichong
    public class ResourceMaint : NamedDataObjectMaint
    {
        public ResourceChanges? ObjectChanges { get; set; }

        public ResourceRef? ObjectToChange { get; set; }

    }
}
