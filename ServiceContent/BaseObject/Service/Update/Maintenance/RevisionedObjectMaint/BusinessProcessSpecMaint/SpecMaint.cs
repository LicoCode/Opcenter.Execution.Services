namespace Opcenter.Execution.Services.ServiceContent
{
    ///    @Description Maint service for Spec.
    ///    @notice This wrapper relies on Siemens Opcenter Execution runtime environment. Do not use without valid Opcenter license.
    ///    @author lichong
    public class SpecMaint : BusinessProcessSpecMaint
    {
        public SpecChanges? ObjectChanges { get; set; }

        public SpecRef? ObjectToChange { get; set; }

    }
}
