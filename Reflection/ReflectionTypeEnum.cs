namespace Opcenter.Execution.Services.Reflection
{
    // 与 Camstar CDO / 反射映射约定对齐的枚举命名。
#pragma warning disable CA1711, CA1720
    public enum ReflectionTypeEnum
    {
        NamedDataObject,
        RevisionedObject,
        Subentity,
        NamedSubentity,
        SubentityCollection,
        EnumValue,
        PrimitiveValue,
        NamedDataObjectCollection,
        RevisionedObjectCollection,
        Container,
        String,
        ObjectChanges,
        RevisionedObjectMaint,
        NamedDataObjectMaint,
        NamedSubentityChangesCollection,
        DateTime,
        ContainerCollection,
        Other
    }
#pragma warning restore CA1711, CA1720
}
