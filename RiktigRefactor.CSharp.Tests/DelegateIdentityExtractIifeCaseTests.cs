using RiktigRefactor.CSharp.Tests.Infrastructure;

namespace RiktigRefactor.CSharp.Tests;

/// <summary>
/// With allowDelegateIdentityChanges, Extract Non-capturing Lambda / IIFE makes the changes that only the reference identity of a delegate, or of its `Target`, can see.
/// Each input asserts that `==`, `Equals` and unsubscribing give the same answers, which they do after extracting too.
/// </summary>
public class DelegateIdentityExtractIifeCaseTests
{
    // A static constructor makes a new delegate each time, and the lambda keeps one, but they are equal either way.
    [Fact]
    [Spec("C# spec §15.12 Static constructors")]
    [Spec("C# spec §12.15.9 Delegate equality operators")]
    public Task DelegateInStaticConstructor()
        => ExtractIifeCase.InDirectory("delegate-identity/delegate-in-static-constructor")
            .AllowingDelegateIdentityChanges()
            .ExpectDelegateIdentityWarningAt("Program.cs:13")
            .RunAsync();

    // The lambda's variable moves to an object of its own, but two delegates made from it in one call still share it.
    [Fact]
    [Spec("C# spec §12.22.6.2 Captured outer variables")]
    [Spec("C# spec §12.15.9 Delegate equality operators")]
    public Task ClosureSharedWithCodeOutside()
        => ExtractIifeCase.InDirectory("delegate-identity/closure-shared-with-code-outside")
            .AllowingDelegateIdentityChanges()
            .ExpectDelegateIdentityWarningAt("Program.cs:10")
            .RunAsync();

    // The lambda would capture `@this` instead of `this`, so its delegates would no longer be equal: that is more than identity, and the option does not allow it.
    [Fact]
    [Spec("C# spec §12.15.9 Delegate equality operators")]
    public Task DelegateThatCapturesThisIsStillRefused()
        => ExtractIifeCase.InDirectory("refuse/delegate-that-captures-this")
            .AllowingDelegateIdentityChanges()
            .ExpectRefusal("captured-variable")
            .RunAsync();
}
