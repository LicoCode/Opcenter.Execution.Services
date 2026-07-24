using Opcenter.Execution.Services.Reflection;
using Opcenter.Execution.Services.ServiceContent;
using System;
using System.Collections.Concurrent;
using System.Reflection;

/// <summary>
/// 为提高反射效率，建立反射信息缓存
/// </summary>
namespace Opcenter.Execution.Services.Reflection
{
    public static class ReflectionCache
    {
        /// <summary>
        /// 缓存service类的属性字段
        /// </summary>
        private static readonly ConcurrentDictionary<Type, PropertyInfo[]> _propertyInfos = new ConcurrentDictionary<Type, PropertyInfo[]>();
        public static PropertyInfo[] GetPropertyInfos(Type type)
        {
            return _propertyInfos.GetOrAdd(type, t => t.GetProperties());
        }

        /// <summary>
        /// 缓存属性字段的类型（NamedObjectData/RevisionedObject/ICollection/Nullable<Enum>/Nullable<Primitive>等）
        /// </summary>
        private static readonly ConcurrentDictionary<Type, ReflectionTypeEnum> _cdoTypes = new ConcurrentDictionary<Type, ReflectionTypeEnum>();
        public static ReflectionTypeEnum GetCDOTypes(Type type)
        {
            return _cdoTypes.GetOrAdd(type, t => ReflectionUtil.GetCDOType(t));
        }
    }

}
