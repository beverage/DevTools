using DevTools.Testing;
using UnityEngine.Assertions;

namespace DevTools.Tests;

[TestFixture(TestType.MainMenu)]
internal class Test_Retry
{
  private int attempts;

  [Test, Retry(1)]
  private void PassesOnRetry()
  {
    attempts++;
    if (attempts == 1)
    {
      Test.Fail("Test_Retry: first attempt fails");
    }
  }
}

[TestFixture(TestType.MainMenu)]
internal class Test_RetrySetUp
{
  private int setUps;
  private int bodies;

  [SetUp]
  private void FailsFirstSetUp()
  {
    setUps++;
    if (setUps == 1)
    {
      Test.Fail("Test_RetrySetUp: first setup fails");
    }
  }

  [Test, Retry(1)]
  private void BodyRunsAfterSetUpPasses()
  {
    bodies++;
    Assert.AreEqual(2, setUps);
    Assert.AreEqual(1, bodies);
  }
}
