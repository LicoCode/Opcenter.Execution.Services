namespace Opcenter.Execution.Services.ServiceContent
{
    ///    @Description Attributes that are common to all CDOs that include revision control (for instances). There are two CDO Definitions for each; a Base Entity and a Revision Entity.
    ///    @notice This wrapper relies on Siemens Opcenter Execution runtime environment. Do not use without valid Opcenter license.
    ///    @author lichong
    public abstract class RevisionedObject : BaseObject
    {
        public string? Name { get; set; }

        public string? Revision { get; set; }

        public RevisionedObject(string Name, string Revision){ this.Name = Name; this.Revision = Revision; }
        public RevisionedObject(string Name){ this.Name = Name; }
    }
}
