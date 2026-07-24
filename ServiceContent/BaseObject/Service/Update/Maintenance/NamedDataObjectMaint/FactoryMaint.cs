namespace Opcenter.Execution.Services.ServiceContent
{
    ///    @Description Maint service for Factory.
    ///    @notice This wrapper relies on Siemens Opcenter Execution runtime environment. Do not use without valid Opcenter license.
    ///    @author lichong
    public class FactoryMaint : NamedDataObjectMaint
    {
        public FactoryChanges? ObjectChanges { get; set; }

        public FactoryRef? ObjectToChange { get; set; }

    }
}
