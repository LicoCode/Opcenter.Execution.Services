namespace Opcenter.Execution.Services.ServiceContent
{
    ///    @Description A bill of material defines the material needed to produce a specific product
    ///    @Source Siemens Opcenter Execution
    ///    @author lichong
    public class BOMMaint : BillMaint
    {
        public BOMChanges? ObjectChanges { get; set; }

        public BOMRef? ObjectToChange { get; set; }

    }
}
