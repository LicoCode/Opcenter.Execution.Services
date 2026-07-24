namespace Opcenter.Execution.Services.ServiceContent
{
    ///    @Description TrainingRequirement Group
    ///    @notice This wrapper relies on Siemens Opcenter Execution runtime environment. Do not use without valid Opcenter license.
    ///    @author lichong
    public class TrainingReqGroupChanges : RevisionedObjectGroupChanges
    {
        public ICollection<TrainingRequirementRef>? Entries { get; set; }

        public ICollection<TrainingReqGroupRef>? Groups { get; set; }

    }
}
