using RiktigRefactor.CSharp.Tests.Infrastructure;

namespace RiktigRefactor.CSharp.Tests;

/// <summary>
/// With allowDelegateIdentityChanges, Extract Method makes the changes that only the reference identity of a delegate, or of its `Target`, can see.
/// Each input asserts that `==`, `Equals` and unsubscribing give the same answers, which they do after extracting too.
/// </summary>
public class DelegateIdentityExtractMethodCaseTests
{
    // A static constructor makes a new delegate each time, and the new method keeps one, but they are equal either way.
    [Fact]
    [Spec("C# spec §15.12 Static constructors")]
    [Spec("C# spec §12.15.9 Delegate equality operators")]
    public Task DelegateInStaticConstructor()
        => ExtractMethodCase.InDirectory("delegate-identity/delegate-in-static-constructor")
            .AllowingDelegateIdentityChanges()
            .ExpectDelegateIdentityWarningAt("Program.cs:13")
            .RunAsync();

    // The lambda's variable moves to an object of its own, but two delegates made from it in one call still share it.
    [Fact]
    [Spec("C# spec §12.22.6.2 Captured outer variables")]
    [Spec("C# spec §12.15.9 Delegate equality operators")]
    public Task ClosureSharedWithTheMethod()
        => ExtractMethodCase.InDirectory("delegate-identity/closure-shared-with-the-method")
            .AllowingDelegateIdentityChanges()
            .ExpectDelegateIdentityWarningAt("Program.cs:10")
            .RunAsync();

    // The conversion in the new method gets another delegate, of the same method, so the two are still equal.
    [Fact]
    [Spec("C# spec §10.8 Method group conversions")]
    [Spec("C# spec §12.15.9 Delegate equality operators")]
    public Task MethodGroupSharedInGenericMethod()
        => ExtractMethodCase.InDirectory("delegate-identity/method-group-shared-in-generic-method")
            .AllowingDelegateIdentityChanges()
            .ExpectDelegateIdentityWarningAt("Program.cs:10")
            .RunAsync();

    // The lambda in the new method has a `Target` of its own, which delegates made from it share.
    [Fact]
    [Spec("C# spec §10.7 Anonymous function conversions")]
    [Spec("C# spec §12.15.9 Delegate equality operators")]
    public Task LambdaSharedInGenericMethod()
        => ExtractMethodCase.InDirectory("delegate-identity/lambda-shared-in-generic-method")
            .AllowingDelegateIdentityChanges()
            .ExpectDelegateIdentityWarningAt("Program.cs:9")
            .RunAsync();

    // The new method keeps the delegate that the generic local function made each time, and it is equal to every one of those.
    [Fact]
    [Spec("C# spec §10.7 Anonymous function conversions")]
    [Spec("C# spec §13.6.4 Local function declarations")]
    [Spec("C# spec §12.15.9 Delegate equality operators")]
    public Task LambdaInGenericLocalFunction()
        => ExtractMethodCase.InDirectory("delegate-identity/lambda-in-generic-local-function")
            .AllowingDelegateIdentityChanges()
            .ExpectDelegateIdentityWarningAt("Program.cs:10")
            .RunAsync();
}
