namespace Opcenter.Execution.Services.ServiceContent
{
    ///    @Description This CDO holds the changes that are being made to the Object until the user decides to make them permanent.
    ///    @notice This wrapper relies on Siemens Opcenter Execution runtime environment. Do not use without valid Opcenter license.
    ///    @author lichong
    public abstract class NamedDataObjectChanges : BaseObject
    {
        public string? Description { get; set; }

        public string? Name { get; set; }

        public string? Notes { get; set; }

    }
}
