namespace Opcenter.Execution.Services.ServiceContent
{
    ///    @Description Resource Type, a Resource categorization.  Resources with the same Resource Type may share the same Resources Status Model.
    ///    @notice This wrapper relies on Siemens Opcenter Execution runtime environment. Do not use without valid Opcenter license.
    ///    @author lichong
    public class ResourceTypeRef : UserCodeRef
    {
        public ResourceTypeRef(string Name) : base(Name){}
    }
}
