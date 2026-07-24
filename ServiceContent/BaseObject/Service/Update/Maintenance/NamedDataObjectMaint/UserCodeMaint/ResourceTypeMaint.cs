namespace Opcenter.Execution.Services.ServiceContent
{
    ///    @Description Resource Type, a Resource categorization.  Resources with the same Resource Type may share the same Resources Status Model.
    ///    @notice This wrapper relies on Siemens Opcenter Execution runtime environment. Do not use without valid Opcenter license.
    ///    @author lichong
    public class ResourceTypeMaint : UserCodeMaint
    {
        public ResourceTypeChanges? ObjectChanges { get; set; }

        public ResourceTypeRef? ObjectToChange { get; set; }

    }
}
