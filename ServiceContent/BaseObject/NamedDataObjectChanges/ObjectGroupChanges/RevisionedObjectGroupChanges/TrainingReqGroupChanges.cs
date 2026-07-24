namespace Opcenter.Execution.Services.ServiceContent
{
    ///    @Description TrainingRequirement Group
    ///    @Source Siemens Opcenter Execution
    ///    @author lichong
    public class TrainingReqGroupChanges : RevisionedObjectGroupChanges
    {
        public ICollection<TrainingRequirementRef>? Entries { get; set; }

        public ICollection<TrainingReqGroupRef>? Groups { get; set; }

    }
}
