namespace Opcenter.Execution.Services.ServiceContent
{
    ///    @Description UserCodeGroup represents a group of user code.
    ///    @notice This wrapper relies on Siemens Opcenter Execution runtime environment. Do not use without valid Opcenter license.
    ///    @author lichong
    public class UserCodeGroupRef : NamedObjectGroupRef
    {
        public UserCodeGroupRef(string Name) : base(Name){}
    }
}
