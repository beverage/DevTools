using System.Collections.Generic;
using System.Linq;
using DevTools.Testing;
using UnityEngine.Assertions;

namespace DevTools.Tests;

[TestFixture(TestType.MainMenu)]
[TestDescription("Runs a fixture's tests by priority, and tests of equal priority in the order they are declared.")]
internal class Test_TestOrder
{
  [Test]
  private void EqualPrioritiesKeepDeclarationOrder()
  {
    TestFixture fixture = new(null, typeof(ManyTests), TestType.MainMenu);
    fixture.AddFromType(typeof(ManyTests));
    fixture.SortByExecutionPriority();

    List<string> expected = ["First", .. Enumerable.Range(1, 20).Select(static i => $"T{i:00}"), "Last"];
    Assert.AreEqual(string.Join(",", expected),
      string.Join(",", fixture.TestFunctions.Select(static function => function.Name)));
  }

  private class ManyTests
  {
    [Test, ExecutionPriority(-1)] private void Last() { }
    [Test] private void T01() { }
    [Test] private void T02() { }
    [Test] private void T03() { }
    [Test] private void T04() { }
    [Test] private void T05() { }
    [Test] private void T06() { }
    [Test] private void T07() { }
    [Test] private void T08() { }
    [Test] private void T09() { }
    [Test] private void T10() { }
    [Test, ExecutionPriority(1)] private void First() { }
    [Test] private void T11() { }
    [Test] private void T12() { }
    [Test] private void T13() { }
    [Test] private void T14() { }
    [Test] private void T15() { }
    [Test] private void T16() { }
    [Test] private void T17() { }
    [Test] private void T18() { }
    [Test] private void T19() { }
    [Test] private void T20() { }
  }
}
