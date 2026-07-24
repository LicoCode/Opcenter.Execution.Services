namespace Opcenter.Execution.Services.ServiceContent
{
    ///    @Description Definition of the training required before a user is allowed to perform a specific task
    ///    @notice This wrapper relies on Siemens Opcenter Execution runtime environment. Do not use without valid Opcenter license.
    ///    @author lichong
    public class TrainingRequirementRef : RevisionedObject
    {
        public TrainingRequirementRef(string Name, string Revision) : base(Name, Revision){}
        public TrainingRequirementRef(string Name) : base(Name){}
    }
}
