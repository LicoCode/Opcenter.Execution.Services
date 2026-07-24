namespace Opcenter.Execution.Services.ServiceContent
{
    ///    @Description Maint service for Enterprise.
    ///    @Source Siemens Opcenter Execution
    ///    @author lichong
    public class EnterpriseMaint : NamedDataObjectMaint
    {
        public EnterpriseChanges? ObjectChanges { get; set; }

        public EnterpriseRef? ObjectToChange { get; set; }

    }
}
