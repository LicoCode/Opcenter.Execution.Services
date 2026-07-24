namespace Opcenter.Execution.Services.ServiceContent
{
    ///    @Description Maint service for Spec.
    ///    @Source Siemens Opcenter Execution
    ///    @author lichong
    public class SpecMaint : BusinessProcessSpecMaint
    {
        public SpecChanges? ObjectChanges { get; set; }

        public SpecRef? ObjectToChange { get; set; }

    }
}
