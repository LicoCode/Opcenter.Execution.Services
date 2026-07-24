using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Opcenter.Execution.Services.Client
{
    /// <summary>
    /// 执行OpcenterEx服务的返回值
    /// </summary>
    public class OpcenterExResult
    {
        public bool IsSuccess { get; set; }
        public string? Message { get; set; }
        public object? Data { get; set; }
        public static OpcenterExResult Success(string message)
        {
            return new OpcenterExResult() { IsSuccess = true, Message = message };
        }
        public static OpcenterExResult Success(string message, object? data)
        {
            return new OpcenterExResult() { IsSuccess = true, Message = message, Data = data };
        }
        public static OpcenterExResult Success(object? data)
        {
            return new OpcenterExResult() { IsSuccess = true, Data = data };
        }
        public static OpcenterExResult Fail(string message)
        {
            return new OpcenterExResult() { IsSuccess = false, Message = message };
        }
    }
}
