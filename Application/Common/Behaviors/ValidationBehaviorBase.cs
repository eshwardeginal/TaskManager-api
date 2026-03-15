namespace Application.Common.Behaviors
{
    // Reserved for potential future shared validation behavior base logic.
    // Currently unused; ValidationBehavior<TRequest, TResponse> implements IPipelineBehavior directly.
    public class ValidationBehaviorBase<TRequest, TResponse> where TRequest : notnull
    {
    }
}