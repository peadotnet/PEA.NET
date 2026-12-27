using System.Reflection;

namespace Pea.Tests.TestInfrastructure
{
    internal static class PropertyReading
    {
        private const BindingFlags AnyInstanceMember = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;

        internal static object? Read(object target, string propertyName)
        {
            var property = target.GetType().GetProperty(propertyName, AnyInstanceMember)!;
            return property.GetValue(target, AnyInstanceMember | BindingFlags.DoNotWrapExceptions, null, null, null);
        }
    }
}
