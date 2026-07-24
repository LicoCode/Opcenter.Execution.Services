namespace Opcenter.Execution.Services.ServiceContent
{
    ///    @Description To create a new Revisionable Object Maintenance,  define a new maint type under this tree.  Then override the required fields.
    ///    @notice This wrapper relies on Siemens Opcenter Execution runtime environment. Do not use without valid Opcenter license.
    ///    @author lichong
    public abstract class RevisionedObjectMaint : Maintenance
    {
        public string? SyncRevision { get; set; }

    }
}
