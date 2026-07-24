namespace Opcenter.Execution.Services.ServiceContent
{
    ///    @Description Maint service for UOM.
    ///    @notice This wrapper relies on Siemens Opcenter Execution runtime environment. Do not use without valid Opcenter license.
    ///    @author lichong
    public class UOMMaint : UserCodeWithWMMaint
    {
        public UOMChanges? ObjectChanges { get; set; }

        public UOMRef? ObjectToChange { get; set; }

    }
}
