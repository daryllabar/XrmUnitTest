using System;
using System.Collections.Generic;

#if NET
namespace DataverseUnitTest
#else
namespace DLaB.Xrm.Test
#endif
{
    /// <summary>
    /// A Fake that implements IServiceProvider
    /// </summary>
    public class FakeServiceProvider : IServiceProvider, ICloneable, IServiceFaked<IServiceProvider>, IFakeService
    {
        private Dictionary<Type, object> ServicesByType { get; set; }
        /// <summary>
        /// Fallback service if the current ServiceProvider doesn't define a requested type.
        /// </summary>
        public IServiceProvider? DefaultProvider { get; set; }
        /// <summary>
        /// Used during cloning to skip cloning the types in the HashSet
        /// </summary>
        public HashSet<Type> TypesToSkipCloning { get; set; }

        /// <summary>
        /// Gets all services registered in this service provider.
        /// </summary>
        public IEnumerable<object> Services => ServicesByType.Values;
        
        /// <summary>
        /// Gets all service types registered in this service provider.
        /// </summary>
        public IEnumerable<Type> Types => ServicesByType.Keys;

        /// <summary>
        /// Initializes a new instance of the <see cref="FakeServiceProvider"/> class.
        /// </summary>
        public FakeServiceProvider()
        {
            ServicesByType = new Dictionary<Type, object>();
            TypesToSkipCloning = new HashSet<Type>();
        }

        /// <summary>
        /// Gets the service.
        /// </summary>
        /// <param name="serviceType">Type of the service.</param>
        /// <returns></returns>
        /// <exception cref="System.Exception">No Service Found For Type:  + serviceType.FullName</exception>
        public object? GetService(Type serviceType)
        {
            return ServicesByType.TryGetValue(serviceType, out var service)
                ? service
                : DefaultProvider?.GetService(serviceType);
        }

        /// <summary>
        /// Adds the object as the service to be returned when GetService is called.
        /// </summary>
        /// <param name="serviceType">Type of the service.</param>
        /// <param name="service">The service.</param>
        public void AddService(Type serviceType, object service)
        {
            ServicesByType[serviceType] = service;
        }

        /// <summary>
        /// Adds the object as the service to be returned when GetService is called.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="service">The service.</param>
        public void AddService<T>(T service) where T : notnull
        {
            ServicesByType[typeof(T)] = service;
        }

        #region Clone

        /// <summary>
        /// Clones this instance.
        /// </summary>
        /// <returns></returns>
        public FakeServiceProvider Clone()
        {
            var clone = (FakeServiceProvider)MemberwiseClone();
            clone.ServicesByType = new Dictionary<Type, object>();
            var clonesByOriginal = new Dictionary<object, object>(ReferenceComparer.Instance);
            foreach (var value in ServicesByType)
            {
                if (value.Value is ICloneable cloneableService && !TypesToSkipCloning.Contains(value.Key))
                {
                    if (!clonesByOriginal.TryGetValue(value.Value, out var cloned))
                    {
                        cloned = cloneableService.Clone();
                        clonesByOriginal[value.Value] = cloned;
                    }
                    clone.ServicesByType[value.Key] = cloned;
                }
                else
                {
                    clone.ServicesByType[value.Key] = value.Value;
                }
            }

            return clone;
        }

        object ICloneable.Clone()
        {
            return Clone();
        }

        private sealed class ReferenceComparer : IEqualityComparer<object>
        {
            public static readonly ReferenceComparer Instance = new ReferenceComparer();

            public new bool Equals(object? x, object? y) => ReferenceEquals(x, y);

            public int GetHashCode(object obj) => System.Runtime.CompilerServices.RuntimeHelpers.GetHashCode(obj);
        }

        #endregion Clone
    }
}
