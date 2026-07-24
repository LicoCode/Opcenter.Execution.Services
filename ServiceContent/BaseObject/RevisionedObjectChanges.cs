namespace Opcenter.Execution.Services.ServiceContent
{
    ///    @Description This CDO holds the changes that are being made to an Object until the user decides to make them permanent.
    ///    @Source Siemens Opcenter Execution
    ///    @author lichong
    public abstract class RevisionedObjectChanges : BaseObject
    {
        public string? Description { get; set; }

        public string? Name { get; set; }

        public string? Notes { get; set; }

        public string? Revision { get; set; }

    }
}
