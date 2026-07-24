namespace Opcenter.Execution.Services.ServiceContent
{
    ///    @Description Definition of the training required before a user is allowed to perform a specific task
    ///    @notice This wrapper relies on Siemens Opcenter Execution runtime environment. Do not use without valid Opcenter license.
    ///    @author lichong
    public class TrainingRequirementMaint : RevisionedObjectMaint
    {
        public TrainingRequirementChanges? ObjectChanges { get; set; }

        public TrainingRequirementRef? ObjectToChange { get; set; }

    }
}
