using Camstar.XMLClient.API;
using Opcenter.Execution.Services.Config;
using Opcenter.Execution.Services.Reflection;
using Opcenter.Execution.Services.ServiceContent;
using System.Collections;
using System.Collections.Concurrent;
using System.Globalization;
using System.Net.Sockets;
using System.Reflection;
using Opcenter.Execution.Services.Exceptions;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Logging;

namespace Opcenter.Execution.Services.Client
{
    /// <summary>
    /// OpcenterEx服务调用客户端
    /// </summary>
    public partial class OpcenterExServiceClient : IOpcenterExServiceClient, IDisposable
    {
        private static readonly csiClient _csiClient = new ();
        private static readonly TimeSpan ActiveProbeTimeout = TimeSpan.FromSeconds(3);
        private ILogger<OpcenterExServiceClient> _logger;

        /// <summary>
        /// 按 sessionName 互斥：同 session 串行，不同 session 可并发（含跨客户端实例）。
        /// </summary>
        private static readonly ConcurrentDictionary<string, object> SessionGates =
            new(StringComparer.Ordinal);

        private static object GetSessionGate(string name) =>
            SessionGates.GetOrAdd(name, static _ => new object());

        private static T ExecuteWithNamedSessionGate<T>(string name, Func<T> action)
        {
            lock (GetSessionGate(name))
            {
                return action();
            }
        }

        /// <summary>
        /// 已绑定会话上的操作：按当前 sessionName 互斥。
        /// </summary>
        private T ExecuteWithBoundSession<T>(Func<T> action)
        {
            EnsureSession();
            var name = sessionName;
            return ExecuteWithNamedSessionGate(name, () =>
            {
                EnsureSession();
                if (!string.Equals(sessionName, name, StringComparison.Ordinal))
                    throw new OpcenterExServiceException("Session binding changed while waiting for session gate.");
                return action();
            });
        }

        /// <summary>
        /// OpcenterEx连接
        /// </summary>
        private csiConnection _connection = null!;
        /// <summary>
        /// OpcenterEx连接session
        /// </summary>
        private csiSession _session = null!;

        public OpcenterExConfiguration Config { get; set; }

        public ILogger<OpcenterExServiceClient>? Logger
        {
            get => _logger;
            set => _logger = value ?? NullLogger<OpcenterExServiceClient>.Instance;
        }

        public OpcenterExServiceClient(OpcenterExConfiguration config, ILogger<OpcenterExServiceClient>? logger = null)
        {
            Config = config;
            _logger = logger ?? NullLogger<OpcenterExServiceClient>.Instance;
        }

        // 保留无参构造函数以保持向后兼容性
        public OpcenterExServiceClient()
        {
            Config = new OpcenterExConfiguration();
            _logger = NullLogger<OpcenterExServiceClient>.Instance;
        }

        private string sessionName = null!;

        private static csiConnection GetOrCreateConnection(string host, int port)
        {
            var connection = _csiClient.findConnection(host, port);
            if (connection != null)
                return connection;
            try
            {
                return _csiClient.createConnection(host, port);
            }
            catch (csiClientException)
            {
                connection = _csiClient.findConnection(host, port);
                if (connection == null)
                    throw;
                return connection;
            }
        }

        private void EnsureSession()
        {
            if (_session == null)
                throw new OpcenterExServiceException("Session not initialized. Call Login first.");
        }

        public string Login()
        {
            return Login(Config.DefaultUser, Config.DefaultPassword);
        }

        /// <summary>
        /// 检查 Camstar App Server 网络是否可达（TCP 探测，不消耗 session license）。
        /// </summary>
        public bool isActive()
        {
            if (string.IsNullOrWhiteSpace(Config?.Host) || Config.Port <= 0)
                return false;

            try
            {
                using var client = new TcpClient();
                var connectTask = client.ConnectAsync(Config.Host, Config.Port);
                if (!connectTask.Wait(ActiveProbeTimeout))
                    return false;

                return client.Connected;
            }
            catch (Exception ex)
            {
                LogConnectivityCheckFailed(ex, Config.Host, Config.Port);
                return false;
            }
        }

        public void Logout()
        {
            if (string.IsNullOrEmpty(sessionName))
                throw new OpcenterExServiceException("Session not initialized. Call Login first.");

            var name = sessionName;
            ExecuteWithNamedSessionGate(name, () =>
            {
                LogoutUnlocked(name);
                return true;
            });
        }

        /// <summary>
        /// 先绑定指定会话再登出，适用于 Scoped 客户端内存中尚无会话、仅持有 sessionName 的场景。
        /// </summary>
        public void Logout(string sessionName)
        {
            if (string.IsNullOrWhiteSpace(sessionName))
                throw new OpcenterExServiceException("Session not initialized. Call Login first.");

            ExecuteWithNamedSessionGate(sessionName, () =>
            {
                BindSessionUnlocked(Config.Host, Config.Port, sessionName);
                LogoutUnlocked(sessionName);
                return true;
            });
        }

        private void LogoutUnlocked(string name)
        {
            EnsureSession();
            _connection.removeSession(name);
            _session = null!;
            this.sessionName = null!;
        }

        public string Login(string sessionName)
        {
            return ExecuteWithNamedSessionGate(sessionName, () =>
            {
                BindSessionUnlocked(Config.Host, Config.Port, sessionName);
                return this.sessionName;
            });
        }

        public string Login(string host, int port, string sessionName)
        {
            return ExecuteWithNamedSessionGate(sessionName, () =>
            {
                BindSessionUnlocked(host, port, sessionName);
                return this.sessionName;
            });
        }

        public string Login(string username, string password)
        {
            return CreateSession(Config.Host, Config.Port, username, password, Guid.NewGuid().ToString());
        }

        public string Login(string host, int port, string username, string password)
        {
            return CreateSession(host, port, username, password, Guid.NewGuid().ToString());
        }

        /// <summary>
        /// 使用指定 sessionName 登录：csiClient 缓存中已有则复用，否则创建。
        /// </summary>
        public string Login(string username, string password, string sessionName)
        {
            return LoginOrReuse(Config.Host, Config.Port, username, password, sessionName);
        }

        public string Login(string host, int port, string username, string password, string sessionName)
        {
            return LoginOrReuse(host, port, username, password, sessionName);
        }

        private string CreateSession(string host, int port, string username, string password, string newSessionName)
        {
            return ExecuteWithNamedSessionGate(newSessionName, () =>
            {
                try
                {
                    LogConnecting(host, port);
                    _connection = GetOrCreateConnection(host, port);
                    LogConnected();
                    LogCreatingSession(username, newSessionName);
                    _session = _connection.createSession(username, password, newSessionName);
                    sessionName = newSessionName;
                    LogCreatedSession();
                    return sessionName;
                }
                catch (Exception ex)
                {
                    LogFailedToInitializeConnection(ex);
                    throw;
                }
            });
        }

        private string LoginOrReuse(string host, int port, string username, string password, string desiredSessionName)
        {
            if (string.IsNullOrWhiteSpace(desiredSessionName))
                throw new ArgumentException("sessionName is required.", nameof(desiredSessionName));

            return ExecuteWithNamedSessionGate(desiredSessionName, () =>
            {
                try
                {
                    if (_session != null && string.Equals(sessionName, desiredSessionName, StringComparison.Ordinal))
                    {
                        LogReusingBoundSession(desiredSessionName);
                        return sessionName;
                    }

                    LogConnecting(host, port);
                    _connection = GetOrCreateConnection(host, port);

                    var existing = _connection.findSession(desiredSessionName);
                    if (existing != null)
                    {
                        _session = existing;
                        sessionName = desiredSessionName;
                        LogReusingExistingSession(desiredSessionName);
                        return sessionName;
                    }

                    LogCreatingSession(username, desiredSessionName);
                    _session = _connection.createSession(username, password, desiredSessionName);
                    sessionName = desiredSessionName;
                    LogCreatedSession();
                    return sessionName;
                }
                catch (Exception ex)
                {
                    LogFailedToInitializeConnection(ex);
                    throw;
                }
            });
        }

        /// <summary>
        /// 将本实例绑定到 csiClient 中已存在的会话（不 removeSession）。
        /// </summary>
        private void BindSessionUnlocked(string host, int port, string name)
        {
            try
            {
                if (_session != null && string.Equals(sessionName, name, StringComparison.Ordinal))
                    return;

                _connection = GetOrCreateConnection(host, port);
                _session = _connection.findSession(name);
                if (_session == null)
                    throw new OpcenterExServiceException("session not found");

                sessionName = name;
            }
            catch (Exception ex)
            {
                LogFailedToInitializeSession(ex);
                throw;
            }
        }

        /// <summary>
        /// 统一处理异常
        /// </summary>
        /// <param name="service">服务对象</param>
        /// <param name="ex">异常对象</param>
        /// <returns>失败结果</returns>
        private OpcenterExResult HandleException(Service service, Exception ex)
        {
            Type type = service.GetType();
            var serviceName = type.Name;
            LogServiceExecutionFailed(ex, serviceName);
            return OpcenterExResult.Fail($"{serviceName}: {ex.Message}");
        }

        /// <summary>
        /// 统一处理异常
        /// </summary>
        /// <param name="message">错误消息</param>
        /// <param name="ex">异常对象</param>
        /// <returns>失败结果</returns>
        private OpcenterExResult HandleException(string message, Exception ex)
        {
            LogHandleException(ex, message);
            return OpcenterExResult.Fail($"{message}: {ex.Message}");
        }

        /// <summary>
        /// 提交
        /// </summary>
        /// <param name="service"></param>
        /// <returns></returns>
        public OpcenterExResult Perform(string eventName , Service service)
        {
            return ExecuteWithBoundSession(() =>
            {
                try
                {
                    Type type = service.GetType();
                    var serviceName = type.Name;
                    var documentName = serviceName + "Doc";
                    _session.removeDocument(documentName);
                    var _document = _session.createDocument(documentName);
                    var _service = _document.createService(serviceName);
                    if (ReflectionCache.GetCDOTypes(type) == ReflectionTypeEnum.RevisionedObjectMaint)
                    {
                        var preInputData = _service.inputData();
                        preInputData.dataField("SyncName").setValue((service as RevisionedObjectMaint)?.SyncName);
                        preInputData.dataField("SyncRevision").setValue((service as RevisionedObjectMaint)?.SyncRevision);
                        _service.perform("Sync");
                    }
                    if (ReflectionCache.GetCDOTypes(type) == ReflectionTypeEnum.NamedDataObjectMaint)
                    {
                        var preInputData = _service.inputData();
                        preInputData.dataField("SyncName").setValue((service as NamedDataObjectMaint)?.SyncName);
                        _service.perform("Sync");
                    }
                    var _inputData = _service.inputData();             
                    GenerateInputData(_inputData, service);
                    _service.perform(eventName);
                    var requestData = _service.requestData();
                    requestData.requestField("CompletionMsg");
                    var document = _document.submit();
                    if (document.checkErrors())
                    {
                        var errorMessage = document.exceptionData().getDescription();
                        LogServiceExecutionFailedErrorMessage(errorMessage);
                        return OpcenterExResult.Fail(errorMessage);
                    }
                    else
                    {
                        var completionMsg = (csiDataField)document.getService().responseData().getResponseFieldByName("CompletionMsg");
                        var message = completionMsg.getValue();
                        LogServiceExecutedSuccessfully(message);
                        return OpcenterExResult.Success(message);
                    }
                }
                catch (Exception ex)
                {
                    Type type = service.GetType();
                    var serviceName = type.Name;
                    LogServiceExecutionFailed(ex, serviceName);
                    return HandleException(service, ex);
                }
            });
        }

        /// <summary>
        /// 删除
        /// </summary>
        /// <param name="service"></param>
        /// <returns></returns>
        public OpcenterExResult Delete(Service service)
        {
            return ExecuteWithBoundSession(() =>
            {
                Type type = service.GetType();
                var serviceName = type.Name;
                LogDeleteStart(serviceName);

                try
                {
                    var documentName = serviceName + "Doc";
                    _session.removeDocument(documentName);
                    var _document = _session.createDocument(documentName);
                    var _service = _document.createService(serviceName);

                    var objectToChange = type.GetProperty("ObjectToChange")?.GetValue(service);
                    if (objectToChange == null)
                        return OpcenterExResult.Fail("ObjectToChange is required for Delete.");

                    var inputData = _service.inputData();
                    switch (ReflectionCache.GetCDOTypes(objectToChange.GetType()))
                    {
                        case ReflectionTypeEnum.NamedDataObject:
                            inputData.namedObjectField("ObjectToChange").setRef(((NamedDataObject)objectToChange).Name);
                            break;
                        case ReflectionTypeEnum.RevisionedObject:
                            var revisioned = (RevisionedObject)objectToChange;
                            inputData.revisionedObjectField("ObjectToChange").setRef(
                                revisioned.Name,
                                revisioned.Revision,
                                revisioned.Revision == null);
                            break;
                        default:
                            return OpcenterExResult.Fail($"ObjectToChange type {objectToChange.GetType().Name} is not supported.");
                    }

                    _service.perform("Delete");
                    _service.setExecute();
                    var requestData = _service.requestData();
                    requestData.requestField("CompletionMsg");
                    var document = _document.submit();

                    if (document.checkErrors())
                    {
                        var errorMessage = document.exceptionData().getDescription();
                        LogDeleteFailed(serviceName, errorMessage);
                        return OpcenterExResult.Fail(errorMessage);
                    }

                    var completionMsg = (csiDataField)document.getService().responseData().getResponseFieldByName("CompletionMsg");
                    var message = completionMsg.getValue();
                    LogDeleteSucceeded(serviceName, message);
                    return OpcenterExResult.Success(message);
                }
                catch (Exception ex)
                {
                    return HandleException(service, ex);
                }
            });
        }

        /// <summary>
        /// 提交
        /// </summary>
        /// <param name="service"></param>
        /// <returns></returns>
        public virtual OpcenterExResult Submit(Service service)
        {
            return ExecuteWithBoundSession(() =>
            {
                Type type = service.GetType();
                var serviceName = type.Name;
                LogSubmitStart(serviceName);
                
                try
                {
                    var documentName = serviceName + "Doc";
                    _session.removeDocument(documentName);
                    var _document = _session.createDocument(documentName);
                    var _service = _document.createService(serviceName);
                    LogCreatedDocumentAndService(serviceName);
                    
                    if (ReflectionCache.GetCDOTypes(type) == ReflectionTypeEnum.RevisionedObjectMaint)
                    {
                        var preInputData = _service.inputData();
                        preInputData.dataField("SyncName").setValue((service as RevisionedObjectMaint)?.SyncName);
                        preInputData.dataField("SyncRevision").setValue((service as RevisionedObjectMaint)?.SyncRevision);
                        _service.perform("Sync");
                        LogExecutingRevisionedObjectMaintSync(serviceName);
                    }
                    if (ReflectionCache.GetCDOTypes(type) == ReflectionTypeEnum.NamedDataObjectMaint)
                    {
                        var preInputData = _service.inputData();
                        preInputData.dataField("SyncName").setValue((service as NamedDataObjectMaint)?.SyncName);
                        _service.perform("Sync");
                        LogExecutingNamedDataObjectMaintSync(serviceName);
                    }
                    var _inputData = _service.inputData();
                    GenerateInputData(_inputData, service);
                    LogBuildingInputData(serviceName);
                    
                    _service.setExecute();
                    var requestData = _service.requestData();
                    requestData.requestField("CompletionMsg");
                    if (service is ExecuteAny)
                        requestData.requestField("OutputData");
                    
                    LogSubmittingService(serviceName);
                    var document = _document.submit();
                    
                    if (document.checkErrors())
                    {
                        var errorMessage = document.exceptionData().getDescription();
                        LogServiceExecutionFailedWithService(serviceName, errorMessage);
                        return OpcenterExResult.Fail(errorMessage);
                    }
                    else
                    {
                        var responseData = document.getService().responseData();
                        var completionMsg = (csiDataField)responseData.getResponseFieldByName("CompletionMsg");
                        var message = completionMsg.getValue();
                        LogServiceExecutionSucceeded(serviceName, message);
                        if (service is ExecuteAny)
                        {
                            var outputDataField = (csiDataField)responseData.getResponseFieldByName("OutputData");
                            var outputData = outputDataField?.getValue();
                            return OpcenterExResult.Success(message, outputData);
                        }
                        return OpcenterExResult.Success(message);
                    }
                }
                catch (Exception ex)
                {
                    return HandleException(service, ex);
                }
            });
        }



        /// <summary>
        /// 获取下拉值
        /// </summary>
        /// <param name="service"></param>
        /// <returns></returns>
        public OpcenterExResult RequestSelectValuesEx<T>(Service service, string fieldName, out List<T> selectValues, string? perEventName = null)
        {
            List<T> values = null!;
            var result = ExecuteWithBoundSession(() =>
            {
                Type type = service.GetType();
                var serviceName = type.Name;
                LogRequestSelectionValuesStart(serviceName, fieldName);
                
                try
                {
                    var documentName = serviceName + "Doc";
                    _session.removeDocument(documentName);
                    var _document = _session.createDocument(documentName);
                    var _service = _document.createService(serviceName);
                    
                    LogCreatedDocumentAndService(serviceName);
                    
                    if (ReflectionCache.GetCDOTypes(type) == ReflectionTypeEnum.RevisionedObjectMaint)
                    {
                        var preInputData = _service.inputData();
                        preInputData.dataField("SyncName").setValue((service as RevisionedObjectMaint)?.SyncName);
                        preInputData.dataField("SyncRevision").setValue((service as RevisionedObjectMaint)?.SyncRevision);
                        _service.perform("Sync");
                        LogExecutingRevisionedObjectMaintSync(serviceName);
                    }
                    if (ReflectionCache.GetCDOTypes(type) == ReflectionTypeEnum.NamedDataObjectMaint)
                    {
                        var preInputData = _service.inputData();
                        preInputData.dataField("SyncName").setValue((service as NamedDataObjectMaint)?.SyncName);
                        _service.perform("Sync");
                        LogExecutingNamedDataObjectMaintSync(serviceName);
                    }
                    var _inputData = _service.inputData();
                    if (perEventName != null)
                    {
                        _service.perform(perEventName);
                        LogExecutingEvent(perEventName, serviceName);
                    }
                    GenerateInputData(_inputData, service);
                    LogBuildingInputData(serviceName);
                    
                    var requestData = _service.requestData();
                    requestData.requestField("CompletionMsg");
                    var requestField = requestData.requestField(fieldName);
                    requestField.requestSelectionValuesEx();
                    
                    LogSubmittingRequestSelectionValues(serviceName, fieldName);
                    var document = _document.submit();
                    
                    if (document.checkErrors())
                    {
                        values = new List<T>();
                        var errorMessage = document.exceptionData().getDescription();
                        LogRequestSelectionValuesFailed(serviceName, fieldName, errorMessage);
                        return OpcenterExResult.Fail(errorMessage);
                    }
                    else
                    {
                        var selectionValuesEx = document.getService().responseData().getResponseFieldByName(fieldName).getSelectionValuesEx();
                        values = GetSelectionValuesEx<T>(selectionValuesEx);
                        var completionMsg = (csiDataField)document.getService().responseData().getResponseFieldByName("CompletionMsg");
                        var message = completionMsg.getValue();
                        LogRequestSelectionValuesSucceeded(serviceName, fieldName);
                        return OpcenterExResult.Success(message);
                    }
                }
                catch (Exception ex)
                {
                    LogRequestSelectionValuesFailedException(ex, serviceName, fieldName);
                    values = new List<T>();
                    return HandleException($"Error in RequestSelectValuesEx for service: {serviceName}, field: {fieldName}", ex);
                }
            });

            selectValues = values;
            return result;
        }

        private static List<T> GetSelectionValuesEx<T>(csiSelectionValuesEx selectionValuesEx)
        {
            var selectValues = new List<T>();

            var recordSet = selectionValuesEx.getRecordset();
            if (recordSet.getRecordCount() > 0)
            {
                int i = 0;
                var t = typeof(T);
                var constructor = t.GetConstructor(Array.Empty<Type>())
                    ?? throw new InvalidOperationException(t.Name + " has no parameterless constructor");
                var properties = ReflectionCache.GetPropertyInfos(t);
                while (i < recordSet.getRecordCount())
                {
                    var value = constructor.Invoke(Array.Empty<object>());
                    selectValues.Add((T)value);
                    recordSet.moveNext();
                    var fields = recordSet.getFields();
                    foreach (var item in fields)
                    {
                        if (item is not csiRecordsetField recordField)
                            continue;

                        var fieldName = recordField.getName();
                        var property = Array.Find(properties, p => p.Name == fieldName);
                        if (property == null || !property.CanWrite)
                            continue;

                        var fieldValue = recordField.getValue();
                        property.SetValue(value, Convert.ChangeType(fieldValue, property.PropertyType, CultureInfo.InvariantCulture));
                    }
                    i++;
                }
            }

            return selectValues;
        }

        /// <summary>
        /// 通过 <see cref="ReflectionCache"/> 反射填充 InputData。
        /// 属性为 null 表示不修改该字段；
        /// <see cref="BaseObject.ClearDataFields"/> 中的名称会调用 setEmptyValue 清空。
        /// </summary>
        private static void GenerateInputData(csiObject inputData, object data)
        {
            Type type = data.GetType();
            foreach (var propertyInfo in ReflectionCache.GetPropertyInfos(type))
            {
                if (propertyInfo.Name == nameof(BaseObject.ClearDataFields))
                    continue;

                var propertyValue = propertyInfo.GetValue(data);
                if (propertyValue == null)
                    continue;

                var propertyName = propertyInfo.Name;
                var propertyType = propertyInfo.PropertyType;
                ReflectionTypeEnum reflectionEnum = ReflectionCache.GetCDOTypes(propertyType);
                switch (reflectionEnum)
                {
                    case ReflectionTypeEnum.String:
                        inputData.dataField(propertyName).setValue(propertyValue.ToString());
                        break;
                    case ReflectionTypeEnum.DateTime:
                        var dateTime = (DateTime)propertyValue;
                        inputData.dataField(propertyName).setValue(dateTime.ToString("yyyy-MM-ddTHH:mm:ss.fff", CultureInfo.InvariantCulture));
                        break;
                    case ReflectionTypeEnum.Container:
                        var container = (ContainerRef)propertyValue;
                        inputData.containerField(propertyName).setRef(container.Name, null);
                        break;
                    case ReflectionTypeEnum.NamedDataObject:
                        var namedDataObject = (NamedDataObject)propertyValue;
                        inputData.namedObjectField(propertyName).setRef(namedDataObject.Name);
                        break;
                    case ReflectionTypeEnum.RevisionedObject:
                        var revisioned = propertyValue as RevisionedObject;
                        inputData.revisionedObjectField(propertyName).setRef(
                            revisioned?.Name,
                            revisioned?.Revision,
                            revisioned?.Revision == null ? true : false);
                        break;
                    case ReflectionTypeEnum.NamedSubentity:
                        var namedSubentity = (NamedSubentity)propertyValue;
                        var namedSubentityField = inputData.namedSubentityField(propertyName);
                        namedSubentityField.setName(namedSubentity.Name);
                        if (namedSubentity.ParentId != null)
                        {
                            namedSubentityField.setParentId(namedSubentity.ParentId);
                        }
                        break;
                    case ReflectionTypeEnum.Subentity:
                        GenerateInputData(inputData.subentityField(propertyName), (Subentity)propertyValue);
                        break;
                    case ReflectionTypeEnum.ObjectChanges:
                        GenerateInputData(inputData.subentityField(propertyName), propertyValue);
                        break;
                    case ReflectionTypeEnum.PrimitiveValue:
                        inputData.dataField(propertyName).setValue(propertyValue.ToString());
                        break;
                    case ReflectionTypeEnum.EnumValue:
                        if (propertyName == "ExecuteAction") break;
                        inputData.dataField(propertyName).setValue(Convert.ToInt32((Enum)propertyValue, CultureInfo.InvariantCulture).ToString(CultureInfo.InvariantCulture));
                        break;
                    case ReflectionTypeEnum.SubentityCollection:
                        var collection = propertyValue as ICollection;
                        if (collection == null) continue;
                        var subList = inputData.subentityList(propertyName);
                        foreach (var item in collection)
                        {
                            var sub = subList.appendItem();
                            sub.setObjectType(item.GetType().Name);
                            GenerateInputData(sub, item);
                        }
                        break;
                    case ReflectionTypeEnum.NamedSubentityChangesCollection:
                        collection = propertyValue as ICollection;
                        if (collection == null) continue;
                        var namedSubList = inputData.namedSubentityList(propertyName);
                        foreach (var item in collection)
                        {
                            var changes = item as NamedSubentityChanges;
                            if (changes == null) continue;
                            switch (changes.ExecuteAction)
                            {
                                case ExecuteActionEnum.Add:
                                    {
                                        var added = namedSubList.appendItem(changes.Name);
                                        added.setObjectType(changes.GetType().Name);
                                        GenerateInputData(added, changes);
                                        break;
                                    }
                                case ExecuteActionEnum.Delete:
                                    namedSubList.deleteItemByName(changes.Name);
                                    break;
                                case ExecuteActionEnum.Change:
                                    {
                                        var changed = namedSubList.changeItemByName(changes.Name);
                                        changed.setObjectType(changes.GetType().Name);
                                        GenerateInputData(changed, changes);
                                        break;
                                    }
                                default:
                                    throw new ArgumentException("ItemChangeType " + changes.ExecuteAction + " is not support");
                            }
                        }
                        break;
                    case ReflectionTypeEnum.ContainerCollection:
                        collection = propertyValue as ICollection;
                        if (collection == null) continue;
                        var containerList = inputData.containerList(propertyName);
                        foreach (var item in collection)
                        {
                            containerList.appendItem((item as ContainerRef)?.Name, null);
                        }
                        break;
                    case ReflectionTypeEnum.NamedDataObjectCollection:
                        collection = propertyValue as ICollection;
                        if (collection == null) continue;
                        var namedList = inputData.namedObjectList(propertyName);
                        foreach (var item in collection)
                        {
                            namedList.appendItem((item as NamedDataObject)?.Name);
                        }
                        break;
                    case ReflectionTypeEnum.RevisionedObjectCollection:
                        collection = propertyValue as ICollection;
                        if (collection == null) continue;
                        var revisionedList = inputData.revisionedObjectList(propertyName);
                        foreach (var item in collection)
                        {
                            var revision = item as RevisionedObject;
                            revisionedList.appendItem(revision?.Name, revision?.Revision, revision?.Revision == null ? true : false);
                        }
                        break;
                    default: throw new ArgumentException("ReflectionType " + propertyType.Name + " is not support");
                }
            }

            ApplyClearDataFields(inputData, data);
        }

        /// <summary>
        /// 对 <see cref="BaseObject.ClearDataFields"/> 中的 dataField 调用 setEmptyValue 清空。
        /// </summary>
        private static void ApplyClearDataFields(csiObject inputData, object data)
        {
            if (data is not BaseObject { ClearDataFields: { Count: > 0 } clearFields })
            {
                return;
            }

            foreach (var fieldName in clearFields)
            {
                if (string.IsNullOrWhiteSpace(fieldName))
                {
                    continue;
                }

                inputData.dataField(fieldName.Trim()).setEmptyValue();
            }
        }

        /// <summary>
        /// Move过站
        /// </summary>
        /// <param name="container"></param>
        /// <param name="resource"></param>
        /// <param name="path"></param>
        /// <returns></returns>
        public OpcenterExResult MoveStd(string container, string? resource = null, string? path = null) {
            var move = new MoveStd();
            move.Container = new ContainerRef(container);
            if (!string.IsNullOrEmpty(resource)) {
                move.Resource = new ResourceRef(resource);
            }
            if (!string.IsNullOrEmpty(path)) {
                move.Path = new MovePathRef(path);
            }
            return Submit(move);
        }
        /// <summary>
        /// 移动入站
        /// </summary>
        /// <param name="container">容器名称</param>
        /// <param name="resource">资源名称</param>
        /// <returns>返回结果</returns>
        public OpcenterExResult MoveIn(string container, string? resource = null)
        {
            var moveIn = new MoveIn { Container = new ContainerRef(container) };
            if (!string.IsNullOrEmpty(resource)) {
                moveIn.Resource = new ResourceRef(resource);
            }
            return Submit(moveIn);
        }

        /// <summary>
        /// 返工
        /// </summary>
        /// <param name="container">容器名称</param>
        /// <param name="reworkReason">返工原因</param>
        /// <returns>返回结果</returns>
        public OpcenterExResult Rework(string container, string? reworkReason = null)
        {
            var rework = new Rework();
            rework.Container = new ContainerRef(container);
            if (!string.IsNullOrEmpty(reworkReason)) {
                rework.ReworkReason = new ReworkReasonRef(reworkReason);
            }
            return Submit(rework);
        }


        /// <summary>
        /// 打印容器标签
        /// </summary>
        /// <param name="container">容器名称</param>
        /// <param name="printQueue">打印队列</param>
        /// <param name="labelCount">标签数量</param>
        /// <param name="printLabel">打印标签</param>
        /// <param name="printLabelRevision">打印标签版本</param>
        /// <returns>返回结果</returns>
        public OpcenterExResult PrintContainerLabel(string container, string printQueue, int labelCount, string printLabel, string? printLabelRevision = null) {
            var printContainerLabel = new PrintContainerLabel();
            printContainerLabel.Container = new ContainerRef(container);
            printContainerLabel.PrinterLabelDefinition = string.IsNullOrEmpty(printLabelRevision)
                ? new PrinterLabelDefinitionRef(printLabel)
                : new PrinterLabelDefinitionRef(printLabel, printLabelRevision);
            printContainerLabel.PrintQueue = new PrintQueueRef(printQueue);
            printContainerLabel.LabelCount = labelCount;
            return Submit(printContainerLabel);
        }
        /// <summary>
        /// 容器属性维护
        /// </summary>
        /// <param name="container">容器名称</param>
        /// <param name="attributeInfos">属性信息</param>
        /// <returns>返回结果</returns>
        public OpcenterExResult ContainerAttrMaint(string container, List<AttributeInfo> attributeInfos) {
            var containerAttrMaint = new ContainerAttrMaint();
            containerAttrMaint.Container = new ContainerRef(container);
            containerAttrMaint.ServiceDetails = new List<ContainerAttrDetail>();
            foreach (var item in attributeInfos)
            {
                ContainerAttrDetail containerAttrDetail = new ContainerAttrDetail();
                containerAttrDetail.AttributeValue = item.AttributeValue;
                containerAttrDetail.Name = item.Name;
                containerAttrDetail.DataType = (TrivialTypeEnum)item.DataType;
                containerAttrDetail.IsExpression = item.IsExpression;
                containerAttrMaint.ServiceDetails.Add(containerAttrDetail);
            }
            return Submit(containerAttrMaint);
        }
        /// <summary>
        /// 移动非标准过站
        /// </summary>
        /// <param name="container">容器名称</param>
        /// <param name="toStep">目标步骤</param>
        /// <param name="toWorkflow">目标工作流</param>
        /// <param name="toWorkflowRevision">目标工作流版本</param>
        /// <returns>返回结果</returns>
        public OpcenterExResult MoveNonStd(string container, string toStep, string toWorkflow, string? toWorkflowRevision = null) {
            var moveNonStd = new MoveNonStd();
            moveNonStd.Container = new ContainerRef(container);
            moveNonStd.ToStep = new SpecStepRef(toStep);
            moveNonStd.ToWorkflow = string.IsNullOrEmpty(toWorkflowRevision)
                ? new WorkflowRef(toWorkflow)
                : new WorkflowRef(toWorkflow, toWorkflowRevision);
            return Submit(moveNonStd);
        }
        /// <summary>
        /// 关联
        /// </summary>
        /// <param name="container">容器名称</param>
        /// <param name="childContainers">子容器列表</param>
        /// <returns>返回结果</returns>
        public OpcenterExResult Associate(string container, List<string> childContainers) {
            var associate = new Associate();
            associate.Container = new ContainerRef(container);
            associate.ChildContainers = new List<ContainerRef>();
            childContainers.ForEach(item => associate.ChildContainers?.Add(new ContainerRef(item)));
            return Submit(associate);
        }
        /// <summary>
        /// 解除关联
        /// </summary>
        /// <param name="container">容器名称</param>
        /// <param name="disAssContainer">解除关联容器名称</param>
        /// <returns>返回结果</returns>
        public OpcenterExResult DisAssociate(string container, string disAssContainer)
        {
            return DisAssociate(container, new List<string> { disAssContainer });
        }
        /// <summary>
        /// 解除关联
        /// </summary>
        /// <param name="container">容器名称</param>
        /// <param name="childContainers">子容器列表</param>
        /// <returns>返回结果</returns>
        public OpcenterExResult DisAssociate(string container, List<string> childContainers)
        {
            var disAssociate = new Disassociate();
            disAssociate.Container = new ContainerRef(container);
            disAssociate.ChildContainers = new List<ContainerRef>();
            childContainers.ForEach(item => disAssociate.ChildContainers?.Add(new ContainerRef(item)));
            return Submit(disAssociate);
        }
        /// <summary>
        /// 关联
        /// </summary>
        /// <param name="container">容器名称</param>
        /// <param name="childContainer">子容器名称</param>
        /// <returns>返回结果</returns>
        public OpcenterExResult Associate(string container, string childContainer)
        {
            return Associate(container, new List<string> { childContainer });
        }

        public OpcenterExResult ChangeQty(string container, double qtyChanged, ChangeTypeEnum changeType, string changeReason, bool? allQty = null) {
            var changeQty = new ChangeQty();
            changeQty.Container = new ContainerRef(container);
            changeQty.ServiceDetails = new List<ChangeQtyDetails>();
            ChangeQtyDetails changeDetails;
            switch (changeType) {
                case ChangeTypeEnum.Loss:
                    changeDetails = new LossDetails();
                    changeDetails.ReasonCode = new LossReasonRef(changeReason);
                    changeDetails.RecordAllQty = allQty;
                    changeDetails.Qty = qtyChanged;
                    changeQty.ServiceDetails.Add(changeDetails);
                    break;
                case ChangeTypeEnum.Adjust:
                    changeDetails = new AdjustDetails();
                    changeDetails.ReasonCode = new QtyAdjustReasonRef(changeReason);
                    changeDetails.RecordAllQty = allQty;
                    changeDetails.Qty = qtyChanged;
                    changeQty.ServiceDetails.Add(changeDetails);
                    break;
                case ChangeTypeEnum.Bonus:
                    changeDetails = new BonusDetails();
                    changeDetails.Qty = qtyChanged;
                    changeDetails.ReasonCode = new BonusReasonRef(changeReason);
                    changeDetails.RecordAllQty = allQty;
                    changeQty.ServiceDetails.Add(changeDetails);
                    break;
                case ChangeTypeEnum.Buy:
                    changeDetails = new BuyDetails();
                    changeDetails.Qty = qtyChanged;
                    changeDetails.ReasonCode = new BuyReasonRef(changeReason);
                    changeDetails.RecordAllQty = allQty;
                    changeQty.ServiceDetails.Add(changeDetails);
                    break;
                case ChangeTypeEnum.Sell:
                    changeDetails = new SellDetails();
                    changeDetails.Qty = qtyChanged;
                    changeDetails.ReasonCode = new SellReasonRef(changeReason);
                    changeDetails.RecordAllQty = allQty;
                    changeQty.ServiceDetails.Add(changeDetails);
                    break;
                default: break;
            }
            return Submit(changeQty);
        }

        /// <summary>
        /// 容器维护
        /// </summary>
        /// <param name="container">容器名称</param>
        /// <param name="mfgorder">生产订单</param>
        /// <param name="product">产品</param>
        /// <param name="productRevision">产品版本</param>
        /// <returns>返回结果</returns>
        public OpcenterExResult ContainerMaint(string container, string? mfgorder = null, string? product = null, string? productRevision = null) {
            var containerMaint = new ContainerMaint();
            var containerRef = new ContainerRef(container);
            containerMaint.Container = containerRef;
            containerMaint.ServiceDetail = new ContainerMaintDetail();
            if (mfgorder != null) {
                containerMaint.ServiceDetail.MfgOrder = new MfgOrderRef(mfgorder);
            }
            if (product != null)
            {
                containerMaint.ServiceDetail.Product = string.IsNullOrEmpty(productRevision)
                    ? new ProductRef(product)
                    : new ProductRef(product, productRevision);
            }
            return Submit(containerMaint);
        }
        /// <summary>
        /// 容器重命名
        /// </summary>
        /// <param name="container">容器名称</param>
        /// <param name="newName">新名称</param>
        /// <returns>返回结果</returns>
        public OpcenterExResult ContainerRename(string container, string newName)
        {
            var containerRename = new ContainerRename();
            var containerRef = new ContainerRef(container);
            containerRename.Container = containerRef;
            containerRename.ServiceDetail = new ContainerRenameDetail();
            containerRename.ServiceDetail.NewName = newName;
            return Submit(containerRename);
        }

        public OpcenterExResult Start(string containerName, string level, string owner, string startReason, string workflow, string? workflowRevison = null,string? mfgorder = null, double? qty = null,string? uom = null) {
            var startInfo = new StartInfo() { ContainerName = containerName, Level = level, Owner = owner, StartReason = startReason, WorkflowName = workflow, WorkflowRevison = workflowRevison,MfgOrder = mfgorder , Qty = qty ,UOM = uom}; 
            return Start(startInfo);
        }
        /// <summary>
        /// 启动容器
        /// </summary>
        /// <param name="startInfo">启动信息</param>
        /// <returns>返回结果</returns>
        public OpcenterExResult Start(StartInfo startInfo)
        {
            var start = new Start();
            if (startInfo.Factory != null) {
                start.Factory = new FactoryRef(startInfo.Factory);
            }
            start.CurrentStatusDetails = new CurrentStatusStartDetails();
            if (startInfo.WorkflowName != null) {
                start.CurrentStatusDetails.Workflow = string.IsNullOrEmpty(startInfo.WorkflowRevison)
                    ? new WorkflowRef(startInfo.WorkflowName)
                    : new WorkflowRef(startInfo.WorkflowName, startInfo.WorkflowRevison);
            }
            start.Details = new StartDetails();
            start.Details.ContainerName = startInfo.ContainerName;
            start.Details.AutoNumber = startInfo.AutoNumber;
            start.Details.Qty = startInfo.Qty;
            if (startInfo.UOM != null) {
                start.Details.UOM = new UOMRef(startInfo.UOM);
            }
            if (startInfo.ProductName != null) {
                start.Details.Product = string.IsNullOrEmpty(startInfo.ProductRevision)
                    ? new ProductRef(startInfo.ProductName)
                    : new ProductRef(startInfo.ProductName, startInfo.ProductRevision);
            }
            if (startInfo.MfgOrder != null)
            {
                start.Details.MfgOrder = new MfgOrderRef(startInfo.MfgOrder);
            }
            if (startInfo.Level != null)
            {
                start.Details.Level = new ContainerLevelRef(startInfo.Level);
            }
            if (startInfo.Owner != null)
            {
                start.Details.Owner = new OwnerRef(startInfo.Owner);
            }
            if (startInfo.StartReason != null)
            {
                start.Details.StartReason = new StartReasonRef(startInfo.StartReason);
            }
            return Submit(start);
        }
        /// <summary>
        /// 缺陷
        /// </summary>
        /// <param name="container">容器名称</param>
        /// <param name="defectInfos">缺陷信息</param>
        /// <returns>返回结果</returns>
        public OpcenterExResult Defect(string container, List<DefectInfo> defectInfos) {
            var defect = new ContainerDefect();
            defect.Container = new ContainerRef(container);
            defect.ServiceDetails = new List<ContainerDefectDetail>();
            defectInfos.ForEach(item => { 
                defect.ServiceDetails.Add(
                    new ContainerDefectDetail { 
                        Comment = item.Comment,
                        Container = item.Container,
                        DefectCount = item.DefectCount,
                        ReasonCode = new ContainerDefectReasonRef(item.DefectReason ?? string.Empty)
                    }
                ); 
            });
            return Submit(defect);
        }

        /// <summary>
        /// 关闭容器（将状态从 Active 设为 Closed）。
        /// </summary>
        /// <param name="container">容器名称</param>
        /// <param name="changeStatusReason">状态变更原因（可选）</param>
        /// <param name="status">目标状态（可选，默认由 Camstar 设为 Closed）</param>
        public OpcenterExResult Close(string container, string? changeStatusReason = null, ContainerStatusEnum? status = null)
        {
            var close = new Close
            {
                Container = new ContainerRef(container),
                Status = status
            };
            if (!string.IsNullOrEmpty(changeStatusReason))
            {
                close.ChangeStatusReason = new ChangeStatusReasonRef(changeStatusReason);
            }
            return Submit(close);
        }

        /// <summary>
        /// 打开容器（将状态从 Closed 设为 Active）。
        /// </summary>
        /// <param name="container">容器名称</param>
        /// <param name="changeStatusReason">状态变更原因（可选）</param>
        /// <param name="includeChildren">是否包含子容器（可选）</param>
        /// <param name="status">目标状态（可选，默认由 Camstar 设为 Active）</param>
        public OpcenterExResult Open(string container, string? changeStatusReason = null, bool? includeChildren = null, ContainerStatusEnum? status = null)
        {
            var open = new Open
            {
                Container = new ContainerRef(container),
                IncludeChildren = includeChildren,
                Status = status
            };
            if (!string.IsNullOrEmpty(changeStatusReason))
            {
                open.ChangeStatusReason = new ChangeStatusReasonRef(changeStatusReason);
            }
            return Submit(open);
        }

        /// <summary>
        /// 执行业务规则（ExecuteAny）。成功时 <see cref="OpcenterExResult.Data"/> 为 OutputData。
        /// </summary>
        /// <param name="businessRule">业务规则名称（可选；与 script 二选一或同时提供）</param>
        /// <param name="inputData">输入数据（可选）</param>
        /// <param name="script">脚本（可选）</param>
        /// <param name="serviceName">服务名称（可选）</param>
        /// <returns>返回结果；Data 为 OutputData 字符串</returns>
        public OpcenterExResult ExecuteAny(string? businessRule = null, string? inputData = null, string? script = null, string? serviceName = null)
        {
            var executeAny = new ExecuteAny
            {
                InputData = inputData,
                Script = script,
                ServiceName = serviceName
            };
            if (!string.IsNullOrEmpty(businessRule))
                executeAny.ExecuteBusinessRule = new BusinessRuleRef(businessRule);
            return Submit(executeAny);
        }

        /// <summary>
        /// 新建工艺路线（WorkflowMaint），按 Camstar 两阶段 inputData 提交。
        /// </summary>
        public virtual OpcenterExResult CreateWorkflow(WorkflowMaintInfo request)
        {
            return ExecuteWithBoundSession(() =>
            {
                const string serviceName = "WorkflowMaint";
                var workflowName = request.WorkflowName;
                var workflowRevision = request.WorkflowRevision;
                LogWorkflowMaintCreateStart(workflowName, workflowRevision);

                try
                {
                    var documentName = serviceName + "Doc";
                    _session.removeDocument(documentName);
                    var document = _session.createDocument(documentName);
                    var service = document.createService(serviceName);

                    void BindWorkflowParent(csiNamedSubentity field, string stepName)
                    {
                        field.setName(stepName);
                        var parent = field.parentInfo();
                        parent.setObjectType("WorkflowChanges");
                        parent.setRevisionedObjectRef(request.WorkflowName, request.WorkflowRevision, false);
                    }

                    service.perform("New");

                    // 阶段 1：Add Steps
                    var createChanges = service.inputData().subentityField("ObjectChanges");
                    createChanges.dataField("Name").setValue(request.WorkflowName);
                    createChanges.dataField("Revision").setValue(request.WorkflowRevision);
                    if (!string.IsNullOrWhiteSpace(request.Description))
                        createChanges.dataField("Description").setValue(request.Description);
                    if (!string.IsNullOrWhiteSpace(request.Notes))
                        createChanges.dataField("Notes").setValue(request.Notes);

                    var createSteps = createChanges.namedSubentityList("Steps");
                    foreach (var step in request.Steps)
                    {
                        var stepItem = createSteps.appendItem(step.Name);
                        stepItem.setObjectType("SpecStepChanges");
                        stepItem.dataField("Name").setValue(step.Name);
                        if (!string.IsNullOrWhiteSpace(step.Description))
                            stepItem.dataField("Description").setValue(step.Description);
                        stepItem.revisionedObjectField("Spec").setRef(step.SpecName, step.SpecRevision ?? string.Empty, true);
                        if (step.XLocation.HasValue)
                            stepItem.dataField("XLocation").setValue(step.XLocation.Value.ToString(CultureInfo.InvariantCulture));
                        if (step.YLocation.HasValue)
                            stepItem.dataField("YLocation").setValue(step.YLocation.Value.ToString(CultureInfo.InvariantCulture));
                    }

                    // 阶段 2：FirstStep + Change Steps（Paths / ReworkPaths）
                    var updateChanges = service.inputData().subentityField("ObjectChanges");

                    BindWorkflowParent(updateChanges.namedSubentityField("FirstStep"), request.FirstStepName ?? request.Steps[0].Name);

                    var updateSteps = updateChanges.namedSubentityList("Steps");
                    foreach (var step in request.Steps)
                    {
                        var stepItem = updateSteps.changeItemByName(step.Name);
                        stepItem.setObjectType("SpecStepChanges");
                        stepItem.dataField("IsLastStep").setValue(step.IsLastStep ? "True" : "False");
                        stepItem.dataField("Name").setValue(step.Name);
                        if (!string.IsNullOrWhiteSpace(step.Description))
                            stepItem.dataField("Description").setValue(step.Description);
                        stepItem.revisionedObjectField("Spec").setRef(step.SpecName, step.SpecRevision ?? string.Empty, true);
                        if (step.XLocation.HasValue)
                            stepItem.dataField("XLocation").setValue(step.XLocation.Value.ToString(CultureInfo.InvariantCulture));
                        if (step.YLocation.HasValue)
                            stepItem.dataField("YLocation").setValue(step.YLocation.Value.ToString(CultureInfo.InvariantCulture));

                        if (step.Paths is { Count: > 0 })
                        {
                            var paths = stepItem.namedSubentityList("Paths");
                            foreach (var path in step.Paths)
                            {
                                var pathItem = paths.appendItem(path.Name);
                                pathItem.setObjectType("MovePathChanges");
                                pathItem.dataField("Name").setValue(path.Name);
                                BindWorkflowParent(pathItem.namedSubentityField("ToStep"), path.ToStepName);
                            }
                        }

                        if (step.ReworkPaths is { Count: > 0 })
                        {
                            var reworkPaths = stepItem.namedSubentityList("ReworkPaths");
                            foreach (var path in step.ReworkPaths)
                            {
                                var pathItem = reworkPaths.appendItem(path.Name);
                                pathItem.setObjectType("ReworkPathChanges");
                                pathItem.dataField("Name").setValue(path.Name);
                                BindWorkflowParent(pathItem.namedSubentityField("ToStep"), path.ToStepName);
                            }
                        }
                    }

                    service.setExecute();
                    service.requestData().requestField("CompletionMsg");

                    LogSubmittingWorkflowMaint(workflowName);
                    var respDocument = document.submit();

                    if (respDocument.checkErrors())
                    {
                        var errorMessage = respDocument.exceptionData().getDescription();
                        LogWorkflowMaintFailed(workflowName, errorMessage);
                        return OpcenterExResult.Fail(errorMessage);
                    }

                    var completionMsg = (csiDataField)respDocument.getService()
                        .responseData()
                        .getResponseFieldByName("CompletionMsg");
                    var message = completionMsg.getValue();
                    LogWorkflowMaintSucceeded(workflowName, message);
                    return OpcenterExResult.Success(message);
                }
                catch (Exception ex)
                {
                    return HandleException($"Error in CreateWorkflow for workflow: {request.WorkflowName}", ex);
                }
            });
        }


        /// <summary>
        /// 释放资源
        /// </summary>
        public void Dispose()
        {
            GC.SuppressFinalize(this);
        }
    }


}
