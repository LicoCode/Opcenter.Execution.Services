using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Opcenter.Execution.Services.Config;
using Opcenter.Execution.Services.Client;

namespace Opcenter.Execution.Services.Extensions
{
    /// <summary>
    /// Opcenter 服务配置选项
    /// </summary>
    public class OpcenterExServiceOptions
    {
        /// <summary>
        /// 主机地址
        /// </summary>
        public string Host { get; set; } = string.Empty;
        
        /// <summary>
        /// 端口号
        /// </summary>
        public int Port { get; set; }
        
        /// <summary>
        /// 默认用户名
        /// </summary>
        public string DefaultUser { get; set; } = string.Empty;
        
        /// <summary>
        /// 默认密码
        /// </summary>
        public string DefaultPassword { get; set; } = string.Empty;
        
        /// <summary>
        /// 日志工厂
        /// </summary>
        public ILoggerFactory? LoggerFactory { get; set; }
    }

    public static class OpcenterExServiceExtensions
    {
        /// <summary>
        /// 使用默认 DI 注入 OpcenterEx 服务
        /// </summary>
        public static IServiceCollection AddOpcenterExService(
            this IServiceCollection services,
            Action<OpcenterExServiceOptions>? configureOptions = null)
        {
            var options = new OpcenterExServiceOptions();
            configureOptions?.Invoke(options);

            // 注册配置
            services.AddSingleton<OpcenterExConfiguration>(provider =>
            {
                return new OpcenterExConfiguration
                {
                    Host = options.Host,
                    Port = options.Port,
                    DefaultUser = options.DefaultUser,
                    DefaultPassword = options.DefaultPassword // nosecret: 配置属性映射，非明文密钥字面量
                };
            });

            // 注册客户端（接口与具体类共享同一 Scoped 实例）
            services.AddScoped<OpcenterExServiceClient>(provider =>
            {
                var config = provider.GetRequiredService<OpcenterExConfiguration>();
                if (options.LoggerFactory != null)
                {
                    var loggerFactory = options.LoggerFactory;
                    var logger = loggerFactory.CreateLogger<OpcenterExServiceClient>();
                    return new OpcenterExServiceClient(config, logger);
                }

                var diLogger = provider.GetService<ILogger<OpcenterExServiceClient>>();
                return diLogger != null
                    ? new OpcenterExServiceClient(config, diLogger)
                    : new OpcenterExServiceClient(config);
            });
            services.AddScoped<IOpcenterExServiceClient>(provider =>
                provider.GetRequiredService<OpcenterExServiceClient>());

            return services;
        }

    }
}