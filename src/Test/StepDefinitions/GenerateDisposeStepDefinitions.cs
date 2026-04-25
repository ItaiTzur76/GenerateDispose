using FluentAssertions;
using FluentAssertions.Collections;
using Reqnroll;
using System.Diagnostics.CodeAnalysis;
using System.Reflection;

namespace GenerateDispose.SourceGenerators.Test;

[SuppressMessage("Style", "IDE0051:Remove unused private members", Justification = "The class private methods are used by Reqnroll.")]
[GenerateDispose(nameof(DisposeImpl))]
[Binding]
internal sealed partial class GenerateDisposeStepDefinitions
{
    private IDisposable? _disposable;
    private int[]? _disposePerClassCounter;

    private void DisposeImpl()
    {
        _disposable!.Dispose();
    }

    /*public static Task OpenMyTxtAsync()
    {
        using FileStream fileStream = new(@"D:\My Documents\my.txt", FileMode.Open, FileAccess.Read);
        return CompletedAsync();
    }

    private static Task CompletedAsync() => Task.CompletedTask;*/

    [Given("a sealed Dispose-generated orphan class is instantiated")]
    private void GivenASealedDisposeGeneratedOrphanClassIsInstantiated()
    {
        _disposePerClassCounter = [0];
        _disposable = new SealedDisposeGeneratedOrphanClass(IncrementAction(0));
    }

    [Given("a non-sealed Dispose-generated orphan class is instantiated")]
    private void GivenANonSealedDisposeGeneratedOrphanClassIsInstantiated()
    {
        _disposePerClassCounter = [0];
        _disposable = new NonSealedDisposeGeneratedOrphanClass(IncrementAction(0));
    }

    [Given("a sealed Dispose-generated child of a Dispose-generated orphan class is instantiated")]
    private void GivenASealedDisposeGeneratedChildOfADisposeGeneratedOrphanClassIsInstantiated()
    {
        _disposePerClassCounter = [0, 0];
        _disposable = new SealedDisposeGeneratedChildOfADisposeGeneratedOrphanClass(
            IncrementAction(0), IncrementAction(1));
    }

    [Given("a non-sealed Dispose-generated child of a Dispose-generated orphan class is instantiated")]
    private void GivenANonSealedDisposeGeneratedChildOfADisposeGeneratedOrphanClassIsInstantiated()
    {
        _disposePerClassCounter = [0, 0];
        _disposable = new NonSealedDisposeGeneratedChildOfADisposeGeneratedOrphanClass(IncrementAction(0), IncrementAction(1));
    }

    [Given("a sealed Dispose-generated child of a Disposable non-generated orphan class is instantiated")]
    private void GivenASealedDisposeGeneratedChildOfADisposableNonGeneratedOrphanClassIsInstantiated()
    {
        _disposePerClassCounter = [0, 0];
        _disposable = new SealedDisposeGeneratedChildOfADisposableNonGeneratedOrphanClass(
            IncrementAction(0), IncrementAction(1));
    }

    [Given("a non-sealed Dispose-generated child of a Disposable non-generated orphan class is instantiated")]
    private void GivenANonSealedDisposeGeneratedChildOfADisposableNonGeneratedOrphanClassIsInstantiated()
    {
        _disposePerClassCounter = [0, 0];
        _disposable = new NonSealedDisposeGeneratedChildOfADisposableNonGeneratedOrphanClass(
            IncrementAction(0), IncrementAction(1));
    }

    [Given("a sealed Dispose-generated child of a Serializable orphan class is instantiated")]
    private void GivenASealedDisposeGeneratedChildOfASerializableOrphanClassIsInstantiated()
    {
        _disposePerClassCounter = [0];
        _disposable = new SealedDisposeGeneratedChildOfASerializableOrphanClass(IncrementAction(0));
    }

    [Given("a non-sealed Dispose-generated child of a Serializable orphan class is instantiated")]
    private void GivenANonSealedDisposeGeneratedChildOfASerializableOrphanClassIsInstantiated()
    {
        _disposePerClassCounter = [0];
        _disposable = new NonSealedDisposeGeneratedChildOfASerializableOrphanClass(IncrementAction(0));
    }

    [Given("a Dispose-generated generic-class with 1 type-parameter is instantiated")]
    private void GivenADisposeGeneratedGenericClassWith1TypeParameterIsInstantiated()
    {
        _disposePerClassCounter = [0];
        _disposable = new DisposeGeneratedGenericClass<int>(IncrementAction(0));
    }

    [Given("a Dispose-generated generic-class with 2 type-parameters is instantiated")]
    private void GivenADisposeGeneratedGenericClassWith2TypeParametersIsInstantiated()
    {
        _disposePerClassCounter = [0];
        _disposable = new DisposeGeneratedGenericClass<int, string>(IncrementAction(0));
    }

    private Action IncrementAction(int index) => () => ++_disposePerClassCounter![index];

    [When(@"the Dispose method of that class is called (\d+) times")]
    private void WhenTheDisposeMethodOfThatClassIsCalledTimes(int times)
    {
        while (times > 0)
        {
            _disposable!.Dispose();
            --times;
        }
    }

    [Then("the Dispose-implementation has been called exactly once")]
    private AndConstraint<GenericCollectionAssertions<int>> ThenTheDisposeImplementationHasBeenCalledExactlyOnce()
        => _disposePerClassCounter.Should().OnlyContain(static i => i == 1);

    [Then("that class generated its own Dispose method")]
    private AndWhichConstraint<GenericCollectionAssertions<MethodInfo>, MethodInfo> ThenThatClassGeneratedItsOwnDisposeMethod()
        => DisposeMethodsImplementedInSubjectClassShould().ContainSingle();

    [Then("that class did not generate its own Dispose method")]
    private AndConstraint<GenericCollectionAssertions<MethodInfo>> ThenThatClassDidNotGenerateItsOwnDisposeMethod()
        => DisposeMethodsImplementedInSubjectClassShould().BeEmpty();

    private GenericCollectionAssertions<MethodInfo> DisposeMethodsImplementedInSubjectClassShould()
        => _disposable!.GetType()
                       .GetMethods()
                       .Where(static methodInfo => methodInfo.Name == nameof(Dispose)
                                                && methodInfo.DeclaringType == methodInfo.ReflectedType)
                       .Should();
}
