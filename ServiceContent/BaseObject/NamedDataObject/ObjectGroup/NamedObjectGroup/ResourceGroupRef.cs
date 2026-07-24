namespace Opcenter.Execution.Services.ServiceContent
{
    ///    @Description A Named Object Group that represents a group of Resources.
    ///    @notice This wrapper relies on Siemens Opcenter Execution runtime environment. Do not use without valid Opcenter license.
    ///    @author lichong
    public class ResourceGroupRef : NamedObjectGroupRef
    {
        public ResourceGroupRef(string Name) : base(Name){}
    }
}
