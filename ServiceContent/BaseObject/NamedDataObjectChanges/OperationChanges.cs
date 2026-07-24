namespace Opcenter.Execution.Services.ServiceContent
{
    ///    @Description Changes CDO for Operation.
    ///    @notice This wrapper relies on Siemens Opcenter Execution runtime environment. Do not use without valid Opcenter license.
    ///    @author lichong
    public class OperationChanges : NamedDataObjectChanges
    {
        public ObjectGroupRef? AutoAdjustReason { get; set; }

        public BonusReasonGroupRef? BonusReasons { get; set; }

        public BuyReasonGroupRef? BuyReasons { get; set; }

        public ComponentDefectReasonGroupRef? ComponentDefectReasons { get; set; }

        public ContainerDefectReasonGroupRef? ContainerDefectReasons { get; set; }

        public LossReasonGroupRef? LossReasons { get; set; }

        public PrintQueueRef? PrintQueue { get; set; }

        public QtyAdjustReasonGroupRef? QtyAdjustReasons { get; set; }

        public ReworkReasonGroupRef? ReworkReasons { get; set; }

        public SellReasonGroupRef? SellReasons { get; set; }

        public ContainerLevelRef? ThruputReportingLevel { get; set; }

        public bool? UseQueue { get; set; }

        public WorkCenterRef? WorkCenter { get; set; }

    }
}
