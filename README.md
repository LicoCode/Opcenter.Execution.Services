# Opcenter.Execution.Services

## 项目简介

Opcenter.Execution.Services 是一个 .NET 库，用于与 Opcenter 系统进行交互，提供了一系列操作方法，如移动容器、返工、组件发放、打印标签、修改容器属性等。

## 项目结构

```
Opcenter.Execution.Services/
├── Client/                # 客户端相关代码
│   ├── IOpcenterExServiceClient.cs  # 客户端接口
│   ├── OpcenterExModels.cs          # 数据模型
│   ├── OpcenterExResult.cs          # 结果类
│   └── OpcenterExServiceClient.cs   # 客户端实现
├── Config/                # 配置相关
│   └── OpcenterExConfiguration.cs   # 配置类
├── Exceptions/            # 异常处理
│   └── OpcenterExServiceException.cs # 服务异常类
├── Extensions/            # 扩展方法
│   └── OpcenterExServiceExtensions.cs # 扩展方法
├── Reflection/            # 反射相关
│   ├── ReflectionCache.cs       # 反射缓存（ConcurrentDictionary）
│   ├── ReflectionTypeEnum.cs    # 反射类型枚举
│   └── ReflectionUtil.cs        # 反射工具类
├── ServiceContent/        # 服务内容
│   ├── BaseObject/        # 基础对象
│   └── BaseObject.cs      # 基础对象类
├── ExecuteAnyCLF/         # ExecuteAny 嵌入式 CLF
│   ├── ScriptLoader.cs    # 按名加载 Scripts/*.clf
│   ├── Scripts/           # 嵌入资源脚本（如 StartAndMove.clf）
│   └── Metadata/          # CLF 函数速查（ClfFunctions.md）
├── Opcenter.Execution.Services.csproj # 项目文件
└── appsettings.json       # 配置文件
```

## 主要功能

- **容器操作**：移动标准容器、移动非标准容器、重命名容器、修改容器属性等
- **组件操作**：自动组件发放
- **标签操作**：打印容器标签
- **关联操作**：关联/解除关联容器
- **数量操作**：修改容器数量
- **资源操作**：资源组件设置
- **缺陷操作**：记录容器缺陷
- **开始操作**：开始容器处理
- **ExecuteAny / CLF**：执行嵌入式脚本或已部署 BusinessRule；成功时 `Data` 为 OutputData

## 依赖项

### NuGet 包
- Microsoft.Extensions.Logging.Abstractions (10.0.5)
- Microsoft.Windows.Compatibility (8.0.0)

### 外部 DLL
- Camstar.Constants
- Camstar.Exceptions
- Camstar.Util
- Camstar.Utility
- InSiteXMLClient

## 如何使用

### 1. 配置

在 `appsettings.json` 中配置 Opcenter 服务连接信息：

```json
{
  "Camstar": {
    "Host": "localhost",
    "Port": 443,
    "DefaultUser": "CamstarAdmin",
    "DefaultPassword": "123456"
  }
}
```

### 2. 注册服务

在 Startup.cs 中注册服务：

```csharp
using Opcenter.Execution.Services.Extensions;

public void ConfigureServices(IServiceCollection services)
{
    var camstarConfig = Configuration.GetSection("Camstar").Get<OpcenterExServiceOptions>();
    services.AddOpcenterExService(options =>
    {
        options.Host = camstarConfig.Host;
        options.Port = camstarConfig.Port;
        options.DefaultUser = camstarConfig.DefaultUser;
        options.DefaultPassword = camstarConfig.DefaultPassword;
    });
}
```

### 3. 使用示例

```csharp
using Opcenter.Execution.Services.Client;
using Opcenter.Execution.Services.ExecuteAnyCLF;

public class YourService
{
    private readonly IOpcenterExServiceClient _opcenterClient;

    public YourService(IOpcenterExServiceClient opcenterClient)
    {
        _opcenterClient = opcenterClient;
    }

    public void MoveContainer(string container, string resource)
    {
        try
        {
            // 先登录获取会话
            var sessionName = _opcenterClient.Login();
            
            // 然后调用具体操作
            var result = _opcenterClient.MoveStd(container, resource);
            if (result.Success)
            {
                // 操作成功
                Console.WriteLine("移动容器成功: " + result.Message);
            }
            else
            {
                // 操作失败
                Console.WriteLine("移动容器失败: " + result.Message);
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("操作异常: " + ex.Message);
        }
    }

    /// <summary>
    /// 通过 ExecuteAny 跑嵌入式 CLF（多步事务 / JSON 入参）。
    /// </summary>
    public void RunStartAndMove(string inputJson)
    {
        var result = _opcenterClient.ExecuteAny(
            inputData: inputJson,
            script: ScriptLoader.Load("StartAndMove"));
        if (result.IsSuccess)
        {
            // result.Data 为 OutputData
            Console.WriteLine(result.Data);
        }
    }
}
```

更完整的参数说明与注意事项见 `构建CamstarAppServer服务调用客户端.md`；CLF 写法见 `ExecuteAnyCLF/Metadata/ClfFunctions.md`。

## 注意事项

1. 确保 Opcenter 服务地址正确配置
2. 确保用户有足够的权限执行相应操作
3. 调用具体操作前必须先调用 Login 方法获取会话
4. 处理操作结果，检查 Success 属性
5. 对于复杂操作，建议使用 try-catch 捕获可能的异常

## 版本要求

- .NET 8.0 或更高版本
- Visual Studio 2022 或更高版本
