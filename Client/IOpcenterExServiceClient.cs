using Opcenter.Execution.Services.ServiceContent;

namespace Opcenter.Execution.Services.Client
{
    public interface IOpcenterExServiceClient
    {
        string Login(string username, string password);
        string Login(string host, int port, string username, string password);
        /// <summary>
        /// 使用指定 sessionName 登录：已有会话则复用，否则创建。
        /// </summary>
        string Login(string username, string password, string sessionName);
        string Login(string host, int port, string username, string password, string sessionName);
        string Login(string sessionName);
        void Logout(string sessionName);
        void Logout();
        OpcenterExResult Perform(string eventName , Service service);
        OpcenterExResult Submit(Service service);
        OpcenterExResult Delete(Service service);
        OpcenterExResult RequestSelectValuesEx<T>(Service service, string fieldName, out List<T> selectValues, string? perEventName = null);
        OpcenterExResult MoveStd(string container, string? resource = null, string? path = null);
        OpcenterExResult MoveIn(string container, string? resource = null);
        OpcenterExResult Rework(string container, string? reworkReason = null);
        OpcenterExResult PrintContainerLabel(string container, string printQueue, int labelCount, string printLabel, string? printLabelRevision = null);
        OpcenterExResult ContainerAttrMaint(string container, List<AttributeInfo> attributeInfos);
        OpcenterExResult MoveNonStd(string container, string toStep, string toWorkflow, string? toWorkflowRevision = null);
        OpcenterExResult Associate(string container, List<string> childContainers);
        OpcenterExResult DisAssociate(string container, string disAssContainer);
        OpcenterExResult DisAssociate(string container, List<string> childContainers);
        OpcenterExResult Associate(string container, string childContainer);
        OpcenterExResult ChangeQty(string container, double qtyChanged, ChangeTypeEnum changeType, string changeReason, bool? allQty = null);
        OpcenterExResult ContainerMaint(string container, string? mfgorder = null, string? product = null, string? productRevision = null);
        OpcenterExResult ContainerRename(string container, string newName);
        OpcenterExResult Start(string containerName, string level, string owner, string startReason, string workflow, string? workflowRevison = null, string? mfgorder = null, double? qty = null, string? uom = null);
        OpcenterExResult Start(StartInfo startInfo);
        OpcenterExResult Defect(string container, List<DefectInfo> defectInfos);
        OpcenterExResult Close(string container, string? changeStatusReason = null, ContainerStatusEnum? status = null);
        OpcenterExResult Open(string container, string? changeStatusReason = null, bool? includeChildren = null, ContainerStatusEnum? status = null);
        OpcenterExResult ExecuteAny(string? businessRule = null, string? inputData = null, string? script = null, string? serviceName = null);
        OpcenterExResult CreateWorkflow(WorkflowMaintInfo request);
    }
}
