namespace Opcenter.Execution.Services.ServiceContent
{
    ///    @Description Maint service for Owner.
    ///    @notice This wrapper relies on Siemens Opcenter Execution runtime environment. Do not use without valid Opcenter license.
    ///    @author lichong
    public class OwnerMaint : UserCodeWithWMMaint
    {
        public OwnerChanges? ObjectChanges { get; set; }

        public OwnerRef? ObjectToChange { get; set; }

    }
}
