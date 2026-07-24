namespace Opcenter.Execution.Services.ServiceContent
{
    ///    @Description Resource Family is used to differentiate between types of Resources such as Testers and Handlers.
    ///    @Source Siemens Opcenter Execution
    ///    @author lichong
    public class ResourceFamilyMaint : NamedDataObjectMaint
    {
        public ResourceFamilyChanges? ObjectChanges { get; set; }

        public ResourceFamilyRef? ObjectToChange { get; set; }

    }
}
