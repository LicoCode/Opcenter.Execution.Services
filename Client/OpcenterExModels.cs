using Opcenter.Execution.Services.ServiceContent;

namespace Opcenter.Execution.Services.Client
{
    public class StartInfo
    {
        public string? ContainerName { get; set; }
        public string? WorkflowRevison { get; set; }
        public string? WorkflowName { get; set; }
        public bool? AutoNumber { get; set; }
        public double? Qty { get; set; }
        public string? ProductName { get; set; }
        public string? ProductRevision { get; set; }
        public string? UOM { get; set; }
        public string? MfgOrder { get; set; }
        public string? Level { get; set; }
        public string? Owner { get; set; }
        public string? StartReason { get; set; }
        public string? Factory { get; set; }
    }

    public class DefectInfo
    {
        public string? Comment { get; set; }
        public ContainerRef? Container { get; set; }
        public int? DefectCount { get; set; }
        public string? DefectReason { get; set; }
    }

    public class ComponentSetupInfo
    {
        public ControlEnum ControlType { get; set; }
        public string? FromContainer { get; set; }

        public enum ControlEnum
        {
            Serialized = 1,
            Bulk = 2,
            LotAndStockPoint = 3,
            StockPointOnly = 4,
            NoTracking = 5,
            CommentOnly = 6,
        }
    }

    public enum ChangeTypeEnum
    {
        Loss = 1,
        Adjust,
        Buy,
        Sell,
        Bonus
    }

    public class AttributeInfo
    {
        public string? AttributeValue { get; set; }
        public string? Name { get; set; }
        public DataTypeEnum DataType { get; set; }
        public bool? IsExpression { get; set; }

        public enum DataTypeEnum
        {
            Object = 5,
            Boolean = 7,
            Decimal = 9,
            Fixed = 3,
            Float = 2,
            Integer = 1,
            String = 4,
            Timestamp = 6,
        }
    }

    public class IssueInfo
    {
        public string? FromContainer { get; set; }
        public string? ProductName { get; set; }
        public string? ProductRevision { get; set; }
        public double? QtyIssued { get; set; }
    }

    /// <summary>
    /// 新建 WorkflowMaint 请求参数（对应 Camstar WorkflowMaint New + 两阶段 inputData）。
    /// </summary>
    public class WorkflowMaintInfo
    {
        public string WorkflowName { get; set; } = null!;
        public string WorkflowRevision { get; set; } = "1";
        public string? Description { get; set; }
        public string? Notes { get; set; }
        public string? FirstStepName { get; set; }
        public List<WorkflowStepInfo> Steps { get; set; } = [];
    }

    public class WorkflowStepInfo
    {
        public string Name { get; set; } = null!;
        public string SpecName { get; set; } = null!;
        public string? SpecRevision { get; set; }
        public string? Description { get; set; }
        public bool IsLastStep { get; set; }
        public int? XLocation { get; set; }
        public int? YLocation { get; set; }
        public List<WorkflowMovePathInfo>? Paths { get; set; }
        public List<WorkflowReworkPathInfo>? ReworkPaths { get; set; }
    }

    /// <summary>
    /// 标准路径；<see cref="Name"/> 通常与目标 Step 名称相同。
    /// </summary>
    public class WorkflowMovePathInfo
    {
        public string Name { get; set; } = null!;
        public string ToStepName { get; set; } = null!;
    }

    public class WorkflowReworkPathInfo
    {
        public string Name { get; set; } = null!;
        public string ToStepName { get; set; } = null!;
    }
}
