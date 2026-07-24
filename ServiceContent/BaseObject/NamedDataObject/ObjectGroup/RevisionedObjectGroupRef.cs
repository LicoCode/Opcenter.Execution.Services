namespace Opcenter.Execution.Services.ServiceContent
{
    ///    @Description RevisionedObjectGroup is used to provide a list of revisioned object.
    ///    @notice This wrapper relies on Siemens Opcenter Execution runtime environment. Do not use without valid Opcenter license.
    ///    @author lichong
    public abstract class RevisionedObjectGroupRef : ObjectGroupRef
    {
        public RevisionedObjectGroupRef(string Name) : base(Name){}
    }
}
