namespace Opcenter.Execution.Services.ServiceContent
{
    ///    @Description Records the actual shop floor material issues. These may differ from the defined requirements ... substitute items may be used, greater or lessor quantities may be used. Actuals are correlated back to BOM requirements using the BillLineItem field.
    ///    @notice This wrapper relies on Siemens Opcenter Execution runtime environment. Do not use without valid Opcenter license.
    ///    @author lichong
    public abstract class IssueActuals : ServiceDetails
    {
        public string? Comments { get; set; }

        public string? EnteredQtyIssued { get; set; }

        public ProductRef? Product { get; set; }

        public double? QtyIssued { get; set; }

    }
}
