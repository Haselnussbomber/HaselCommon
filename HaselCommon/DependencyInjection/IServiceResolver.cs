namespace HaselCommon.DependencyInjection;

public interface IServiceResolver : IServiceProviderIsService
{
    object? Resolve(Type serviceType);
}
