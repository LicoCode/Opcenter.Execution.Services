namespace Opcenter.Execution.Services.ServiceContent
{
    ///    @Description Maint service for Enterprise.
    ///    @notice This wrapper relies on Siemens Opcenter Execution runtime environment. Do not use without valid Opcenter license.
    ///    @author lichong
    public class EnterpriseMaint : NamedDataObjectMaint
    {
        public EnterpriseChanges? ObjectChanges { get; set; }

        public EnterpriseRef? ObjectToChange { get; set; }

    }
}
