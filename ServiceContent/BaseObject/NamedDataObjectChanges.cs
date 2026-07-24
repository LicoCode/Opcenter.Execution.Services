namespace Opcenter.Execution.Services.ServiceContent
{
    ///    @Description This CDO holds the changes that are being made to the Object until the user decides to make them permanent.
    ///    @Source Siemens Opcenter Execution
    ///    @author lichong
    public abstract class NamedDataObjectChanges : BaseObject
    {
        public string? Description { get; set; }

        public string? Name { get; set; }

        public string? Notes { get; set; }

    }
}
