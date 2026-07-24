namespace Opcenter.Execution.Services.ServiceContent
{
    ///    @Description Resource Type, a Resource categorization.  Resources with the same Resource Type may share the same Resources Status Model.
    ///    @Source Siemens Opcenter Execution
    ///    @author lichong
    public class ResourceTypeMaint : UserCodeMaint
    {
        public ResourceTypeChanges? ObjectChanges { get; set; }

        public ResourceTypeRef? ObjectToChange { get; set; }

    }
}
