namespace Opcenter.Execution.Services.ServiceContent
{
    ///    @Description Maint service for Factory.
    ///    @Source Siemens Opcenter Execution
    ///    @author lichong
    public class FactoryMaint : NamedDataObjectMaint
    {
        public FactoryChanges? ObjectChanges { get; set; }

        public FactoryRef? ObjectToChange { get; set; }

    }
}
