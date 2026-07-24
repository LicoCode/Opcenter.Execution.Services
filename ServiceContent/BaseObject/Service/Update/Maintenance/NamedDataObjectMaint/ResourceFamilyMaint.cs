namespace Opcenter.Execution.Services.ServiceContent
{
    ///    @Description Resource Family is used to differentiate between types of Resources such as Testers and Handlers.
    ///    @notice This wrapper relies on Siemens Opcenter Execution runtime environment. Do not use without valid Opcenter license.
    ///    @author lichong
    public class ResourceFamilyMaint : NamedDataObjectMaint
    {
        public ResourceFamilyChanges? ObjectChanges { get; set; }

        public ResourceFamilyRef? ObjectToChange { get; set; }

    }
}
