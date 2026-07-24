namespace Opcenter.Execution.Services.ServiceContent
{
    ///    @Description Maint service for Customer.
    ///    @notice This wrapper relies on Siemens Opcenter Execution runtime environment. Do not use without valid Opcenter license.
    ///    @author lichong
    public class CustomerMaint : NamedDataObjectMaint
    {
        public CustomerChanges? ObjectChanges { get; set; }

        public CustomerRef? ObjectToChange { get; set; }

    }
}
