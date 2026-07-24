namespace Opcenter.Execution.Services.ServiceContent
{
    ///    @Description Maint service for Customer.
    ///    @Source Siemens Opcenter Execution
    ///    @author lichong
    public class CustomerMaint : NamedDataObjectMaint
    {
        public CustomerChanges? ObjectChanges { get; set; }

        public CustomerRef? ObjectToChange { get; set; }

    }
}
