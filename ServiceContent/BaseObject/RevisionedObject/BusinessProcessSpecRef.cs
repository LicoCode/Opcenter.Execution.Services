namespace Opcenter.Execution.Services.ServiceContent
{
    ///    @Description A specification (Spec) describes the processing that takes place at a Step within a Workflow. It references many other Modeling components.
    ///    @notice This wrapper relies on Siemens Opcenter Execution runtime environment. Do not use without valid Opcenter license.
    ///    @author lichong
    public abstract class BusinessProcessSpecRef : RevisionedObject
    {
        public BusinessProcessSpecRef(string Name, string Revision) : base(Name, Revision){}
        public BusinessProcessSpecRef(string Name) : base(Name){}
    }
}
