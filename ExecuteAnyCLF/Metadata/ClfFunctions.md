# ExecuteAny / BusinessRule CLF 函数速查

供写 `ExecuteAnyCLF/Scripts/*.clf` 时查阅。用法摘自现场 `BusinessRuleHandlers`（约 160+ 条 Script）与 Json UserFunctions 元数据。

## 约定

- **赋值目标在右**：`setfieldex(源, 目标);`
- **UserFunctions / OCX**：首参 `ClassName` 用空占位走默认 → `JsonGetString(, json, "path")`；勿用 `null` / `""` / 省略。
- **脚本加载**：`ScriptLoader.Load("Name")` 或 `Load("Name.clf")` → 嵌入资源 `ExecuteAnyCLF/Scripts/*.clf`。

---

## ExecuteAny 字段（元数据）

父 CDO：`Update`。描述：`Execute any clf with json param`。  
来源：`InSite_200_export_all_v2.xml` → `CDODefinition Name="ExecuteAny"`。  
全部字段 `CreateOnInitialize=False`：Script 里需 `CreateCDO("Xxx", …, Xxx)` 再填字段、`ExecuteService`。

### 数据 / 规则字段

| 字段 | FieldDef | 说明 |
|------|----------|------|
| `InputData` | String / `String1000` | 入参（JSON 字符串，注意长度上限） |
| `OutputData` | String / `String1000` | 出参（客户端需 `requestField("OutputData")`） |
| `Script` | String / `String4000` | CLF 脚本 |
| `ServiceName` | String / `[String]` | 服务名 |
| `ExecuteBusinessRule` | Object → `BusinessRule` | 要执行的业务规则 |

### 内置 Service 字段（Object，类型名=字段名）

| 字段 | 说明 |
|------|------|
| `Start` | 开批 / 创建 Container |
| `MoveIn` | 入站（仅 Operation 启用 Use Queue 时需要） |
| `MoveStd` | 标准过站（要求存在 Path） |
| `MoveNonStd` | 非标过站（不要求 Path） |
| `Rework` | 返工 |
| `Split` | 拆批 |
| `Combine` | 合批 |
| `Associate` | 关联父子 Container |
| `Disassociate` | 解除关联 |
| `Hold` / `Holds` | 冻结（单/多 Container） |
| `Release` / `Releases` | 解冻（单/多） |
| `ChangeQty` | 改数量 |
| `Close` / `Closes` | 关闭（单/多） |
| `Open` / `Opens` | 打开（单/多） |
| `ContainerAttrMaint` | 改用户属性 |
| `ContainerDefect` | Container 缺陷 |
| `ComponentIssue` | 发料 |
| `ComponentRemove` | 拆料 |
| `ComponentReplace` | 换料 |
| `ComponentDefect` | 组件缺陷 |
| `PrintContainerLabel` | 打印标签 |
| `ReprintContainerLabel` | 重打标签 |

用法：

```clf
CreateCDO("MoveStd", false, false, MoveStd);
setfieldex(CLF::con, MoveStd.Container);
ExecuteService(MoveStd);
```

`Start` 现场常用：`CreateCDO("Start", true, true, Start);`（或 `CLF::Start`）。  
若运行时报 `field 'Xxx' is not found`，说明 App Server 未加载该元数据，可先导入 Workspace 200 导出包，或临时改用 `CLF::Xxx`。

---

## 一、Json UserFunctions（OCX `CustomFunction.*`）

GUID：`EA1BEC9E-833F-4227-8130-9AA0B68E611B`

### Get

| 调用 | 默认 ClassName | 返回 |
|------|----------------|------|
| `JsonGetString(, json, path)` | `CustomFunction.JsonGetString` | String |
| `JsonGetInt(, json, path)` | `CustomFunction.JsonGetInt` | Integer |
| `JsonGetLong(, json, path)` | `CustomFunction.JsonGetLong` | Integer |
| `JsonGetDouble(, json, path)` | `CustomFunction.JsonGetDouble` | Float |
| `JsonGetDecimal(, json, path)` | `CustomFunction.JsonGetDecimal` | Fixed |
| `JsonGetBool(, json, path)` | `CustomFunction.JsonGetBool` | Boolean |
| `JsonGetDateTime(, json, path)` | `CustomFunction.JsonGetDateTime` | TimeStamp |
| `JsonGetArray(, json, path)` | `CustomFunction.JsonGetArray` | String 列表 |

### Set / Remove（返回新 JSON 字符串）

| 调用 | 默认 ClassName | value 类型 |
|------|----------------|------------|
| `JsonSetString(, json, path, value)` | `CustomFunction.JsonSetString` | String |
| `JsonSetInt(, json, path, value)` | `CustomFunction.JsonSetInt` | Integer |
| `JsonSetLong(, json, path, value)` | `CustomFunction.JsonSetLong` | Integer |
| `JsonSetDouble(, json, path, value)` | `CustomFunction.JsonSetDouble` | Float |
| `JsonSetDecimal(, json, path, value)` | `CustomFunction.JsonSetDecimal` | Fixed |
| `JsonSetBool(, json, path, value)` | `CustomFunction.JsonSetBool` | Boolean |
| `JsonSetJson(, json, path, value)` | `CustomFunction.JsonSetJson` | JSON 字符串 |
| `JsonRemove(, json, path)` | `CustomFunction.JsonRemove` | — |

无 `JsonSetFloat`；浮点写入用 `JsonSetDouble`。

### ExecuteAny + Json 示例（用内置 `MoveStd` 字段）

```clf
CLF::container = JsonGetString(, InputData, "container");
CreateCDO("MoveStd", false, false, MoveStd);
CLF::con = GetNamedObject(CLF::container, "Container");
setfieldex(CLF::con, MoveStd.Container);
ExecuteService(MoveStd);
CLF::out = JsonSetDouble(, InputData, "qty", CLF::con.Qty);
setfieldex(CLF::out, OutputData);
```

---

## 二、对象 / 服务（Handlers 高频）

| 函数 | 典型用法 | 说明 |
|------|----------|------|
| `setfieldex(src, dest)` | `setfieldex(Container, CLF::x)` | 赋值（出现最多） |
| `GetNamedObject(name, type)` | `GetNamedObject("xxx","UserLabel")` | 按名取 NamedObject |
| `GetNamedObject(name, type)` | `GetNamedObject(lot,"Container")` | 按名取 Container 等 |
| `GetRevisionedObject(name, rev, type)` | 取修订对象（如标签定义） | |
| `GetUserAttribute(obj, attrName)` | `GetUserAttribute(c,"Furnace").AttributeValue` | 读用户属性；可出参第三参 |
| `GetUserAttribute(obj, attrName, outAttr)` | 出参拿到 Attribute CDO | |
| `CreateCDO(type, ?, ?, outCdo)` | `CreateCDO("MoveStd",false,false,MoveStd)` | 初始化 CDO；ExecuteAny 上优先落到**内置 Service 字段** |
| `ExecuteService(cdo)` | `ExecuteService(MoveStd)` | 执行服务（内置字段或 `CLF::` 临时 CDO） |
| `DeleteCDO(cdo)` | 删除临时 CDO | |
| `FieldCreateCDO(field)` | 在字段上 CreateCDO | |
| `GetCurrentService()` | 当前服务上下文 | |
| `ResolveContainerObjRef(name,, field, bool)` | 按名解析 Container 引用 | |
| `ResolveNamedObjRef(name, field, bool)` | 解析 NamedObject 引用 | |
| `IsOfObjectType(obj, typeName, bool)` | 类型判断 | |
| `Call(obj, method, ...)` | 调对象方法 | |

---

## 三、查询

| 函数 | 典型用法 |
|------|----------|
| `InitQueryParameters(params, name, value)` | 初始化查询参数 |
| `InitQueryParametersEx(name, value, params)` | 追加/扩展参数 |
| `ExecuteUserQuery(queryName, params, start, max, changeCount, resultSet)` | 用户查询 |
| `ExecuteQueryEX(queryName, ..., resultSet)` | 执行查询 |
| `ConvertResultsetToListOrScalar(rs, col, ?, dataType, out, ?)` | 结果集转列表/标量 |
| `FilterResultSet(rs, col, value, ..., out)` | 过滤结果集 |
| `StringFromObject(obj)` | 对象转字符串（常作过滤值） |

`DataType` 常用：`Transaction::__Const.DataType.Integer` / `.Decimal` 等。

---

## 四、列表

| 函数 | 说明 |
|------|------|
| `GetListCount(list, outCount)` | 列表长度 |
| `ForEach(item, list) { ... }` | 遍历（也见 `foreach`） |
| `CreateListItem(parent, fieldName, itemType, outItem)` | 追加子项（Handlers 亦见 `CreateListITem` 拼写） |
| `AddListItem(list, item)` | 添加项 |
| `DeleteListItem(list, item,)` | 删除项 |
| `ClearList(parent, field)` / `RemoveAllListItems(parent, field)` | 清空 |
| `InitList(fieldOrType, ..., list, ...)` | 初始化列表 |
| `MergeLists(a,b,... )` | 合并列表 |
| `FilterList(list, ..., out)` | 过滤列表 |
| `SortList(list, ..., bool, ...)` | 排序 |
| `findListItem(list, ..., key, ...)` | 查找 |
| `FindDuplicatesInList(list, field, ..., bool)` | 查重 |

---

## 五、字符串 / 数值 / 日期

| 函数 | 说明 |
|------|------|
| `String(x)` / `Integer(x)` / `Float(x)` / `Decimal(x)` / `Timestamp(x)` | 类型转换 |
| `StrSplit(str, sep, outList)` | 分割 |
| `StrLength(str)` | 长度 |
| `StrSubstring(str, start, len)` | 子串 |
| `StrToUpper(str)` | 大写 |
| `StrPadLeft(str, width, pad, out)` | 左填充 |
| `LocalToGMT(local, outGmt)` / `GMTToLocal(gmt)` | 时区 |
| `SetSystemDateGMT()` | 当前 GMT |
| `DateDiff(t1, t2, unit, out)` | 日期差（unit 如 `"second"`） |
| `EvalParamIndirect(expr, service, bool)` | 间接求值（限值等） |
| `ConvertIntAlphaNumeric(class, str, ..., out)` | 数字字母转换（`Camstar.CustomProc.CustomProcGetAlphaNumeric`） |

---

## 六、校验 / 抛错

| 函数 | 说明 |
|------|------|
| `throw(labelId)` / `throw(labelId, "Name", arg)` | 抛业务错误（常配 UserLabel） |
| `ValidateNotEqual(a, b, labelId, ...)` | 不等则抛错 |
| `LabelId::CIOResponseHandlerProc` | 通用响应类 Label |

常见模式：

```clf
CLF::UserLabel = GetNamedObject("Some_U0001", "UserLabel");
throw(CLF::UserLabel.LabelId, "Name", CLF::msg);
```

---

## 七、上下文（Handlers 常用，ExecuteAny 中慎用）

| 符号 | 含义 |
|------|------|
| `Transaction::__CurrentService` | 当前事务服务（字段如 `.Container`、`.ServiceDetails`） |
| `Transaction::__Const.DataType.*` | 数据类型常量 |
| `ObjectToChange` / `ObjectChanges` | Maint 类规则中的变更对象 |
| `CLF::*` | 脚本局部变量 |
| `LabelId::*` | 标签 ID |

ExecuteAny 独立 Script：用 `InputData` / `OutputData` + **内置 Service 字段**（`MoveStd`、`Start`、`Split`…）+ `ExecuteService`；一般没有 `__CurrentService`。

---

## 八、写新 clf 时的推荐骨架

```clf
// 1) 从 InputData 取参
CLF::name = JsonGetString(, InputData, "container");

// 2) 使用 ExecuteAny 内置 Service 字段（勿再套一层 CLF::MoveStd）
CreateCDO("MoveStd", false, false, MoveStd);
CLF::con = GetNamedObject(CLF::name, "Container");
setfieldex(CLF::con, MoveStd.Container);

// 3) 执行内置服务
ExecuteService(MoveStd);

// 4) 写回 OutputData
CLF::out = JsonSetDouble(, InputData, "qty", CLF::con.Qty);
setfieldex(CLF::out, OutputData);
```
