namespace WildGrowth.Core.Mediator.Abstractions;

/// <summary>
///     Marker interface for <see cref="Wolverine.Middleware"/> components that execute around message handlers.
/// </summary>
/// <remarks>
///     <para>
///         <b>Lifecycle Methods (case-sensitive):</b>
///         <list type="bullet">
///             <item>Before handlers: <c>Before</c>, <c>BeforeAsync</c>, <c>Load</c>, <c>LoadAsync</c>, <c>Validate</c>, <c>ValidateAsync</c></item>
///             <item>After handlers: <c>After</c>, <c>AfterAsync</c>, <c>PostProcess</c>, <c>PostProcessAsync</c></item>
///             <item>Finally blocks: <c>Finally</c>, <c>FinallyAsync</c></item>
///         </list>
///     <para>
///     </para>
///         <b>Execution Order:</b> Before → Handler(s) → After → Finally (in try/finally blocks).
///         Return values from Before methods can be injected into handlers and later methods.
///         Return <c>HandlerContinuation.Stop</c> from Before methods to halt processing.
///     </para>
///     <para>
///         Can be static classes for performance or instance classes with constructor injection.
///     </para>
///     <para>
///         For more information, see the <see href="https://wolverinefx.net/guide/handlers/middleware.html#middleware">Wolverine documentation</see>.
///     </para>
/// </remarks>
public interface IMiddleware;
