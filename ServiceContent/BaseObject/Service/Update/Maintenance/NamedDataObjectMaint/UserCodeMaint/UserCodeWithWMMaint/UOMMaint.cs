namespace Opcenter.Execution.Services.ServiceContent
{
    ///    @Description Maint service for UOM.
    ///    @Source Siemens Opcenter Execution
    ///    @author lichong
    public class UOMMaint : UserCodeWithWMMaint
    {
        public UOMChanges? ObjectChanges { get; set; }

        public UOMRef? ObjectToChange { get; set; }

    }
}
