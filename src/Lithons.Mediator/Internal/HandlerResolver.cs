using Lithons.Mediator.Exceptions;

namespace Lithons.Mediator.Internal;

internal static class HandlerResolver
{
    public static object ResolveSingle(IServiceProvider serviceProvider, Type handlerType, Type messageType)
    {

        var handler = serviceProvider.GetService(handlerType);
        return handler ?? throw new HandlerNotFoundException(messageType);
    }
}
