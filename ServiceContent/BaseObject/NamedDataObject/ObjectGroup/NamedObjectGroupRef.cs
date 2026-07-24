namespace Opcenter.Execution.Services.ServiceContent
{
    ///    @Description NamedObjectGroup is used to provide a list of named object.
    ///    @notice This wrapper relies on Siemens Opcenter Execution runtime environment. Do not use without valid Opcenter license.
    ///    @author lichong
    public class NamedObjectGroupRef : ObjectGroupRef
    {
        public NamedObjectGroupRef(string Name) : base(Name){}
    }
}
