namespace Opcenter.Execution.Services.ServiceContent
{
    ///    @Description This CDO contains all the fields for a Spec Step and a Subworkflow Step.  This CDO will not be instanciated directly however.  The SpecStepChanges and SubworkflowStepChanges will be used.  The only difference is that the ObjectToChange Field type have been overridden.
    ///    @Source Siemens Opcenter Execution
    ///    @author lichong
    public abstract class StepChanges : NamedSubentityChanges
    {
        public string? Description { get; set; }

        public bool? IsFirstStep { get; set; }

        public bool? IsLastStep { get; set; }

        public string? Notes { get; set; }

        public ICollection<MovePathChanges>? Paths { get; set; }

        public int? Sequence { get; set; }

        public int? XLocation { get; set; }

        public int? YLocation { get; set; }

    }
}
