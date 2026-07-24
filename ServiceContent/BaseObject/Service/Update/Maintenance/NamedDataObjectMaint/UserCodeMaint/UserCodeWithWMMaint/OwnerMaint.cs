namespace Opcenter.Execution.Services.ServiceContent
{
    ///    @Description Maint service for Owner.
    ///    @Source Siemens Opcenter Execution
    ///    @author lichong
    public class OwnerMaint : UserCodeWithWMMaint
    {
        public OwnerChanges? ObjectChanges { get; set; }

        public OwnerRef? ObjectToChange { get; set; }

    }
}
