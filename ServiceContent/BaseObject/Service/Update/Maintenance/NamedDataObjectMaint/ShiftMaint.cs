namespace Opcenter.Execution.Services.ServiceContent
{
    ///    @Description Typically applies to manufacturing companies that have areas staffed for a long enough during a day that workers do not all start and end their day at the same time.  Shift is a mechanism for grouping production information based on management responsibilities for workers that start and leave at a particular time.  For example, the "Day" shift might work from 6am to 6pm, and the "Night" shift would work from 6pm to 6am. 
    ///    @notice This wrapper relies on Siemens Opcenter Execution runtime environment. Do not use without valid Opcenter license.
    ///    @author lichong
    public class ShiftMaint : NamedDataObjectMaint
    {
        public ShiftChanges? ObjectChanges { get; set; }

        public ShiftRef? ObjectToChange { get; set; }

    }
}
