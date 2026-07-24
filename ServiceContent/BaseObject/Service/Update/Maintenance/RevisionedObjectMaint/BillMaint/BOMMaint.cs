namespace Opcenter.Execution.Services.ServiceContent
{
    ///    @Description A bill of material defines the material needed to produce a specific product
    ///    @notice This wrapper relies on Siemens Opcenter Execution runtime environment. Do not use without valid Opcenter license.
    ///    @author lichong
    public class BOMMaint : BillMaint
    {
        public BOMChanges? ObjectChanges { get; set; }

        public BOMRef? ObjectToChange { get; set; }

    }
}
