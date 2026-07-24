namespace Opcenter.Execution.Services.ServiceContent
{
    ///    @Description Describes the number of Rejects allowed for a specific AQL level for a given Sample Size.  Each instance of this object represents an Acceptable Quality Level (AQL) value that is assigned to a Sample Plan (i.e. 0.25, 1.5, 4.0, etc.).
    ///    @notice This wrapper relies on Siemens Opcenter Execution runtime environment. Do not use without valid Opcenter license.
    ///    @author lichong
    public class AQLLevelMaint : NamedDataObjectMaint
    {
        public AQLLevelChanges? ObjectChanges { get; set; }

        public AQLLevelRef? ObjectToChange { get; set; }

    }
}
