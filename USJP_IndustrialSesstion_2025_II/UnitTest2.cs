using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace USJP_IndustrialSesstion_2025_II.PracticingAttributes
{
    [TestFixture]
    internal class UnitTest2
    {
        [SetUp]
        public void Setup()
        {
            TestContext.WriteLine("This is the set up");
        }
        
        [OneTimeSetUp]
        public void OneTimeSetUp()
        {
            TestContext.WriteLine("This is the one time set up");
        }

        [TestCase(TestName = "TC001 - Practice Attributes1")]
        public void SampleTest1()
        {
            TestContext.WriteLine("This is the first test.");
        }

        [TestCase(TestName = "TC002 - Practice Attributes2")]
        public void SampleTest2()
        {
            TestContext.WriteLine("This is the second test.");
        }

        [TearDown]
        public void TearDown()
        {
            TestContext.WriteLine("This is the tear down");
        }

        [OneTimeTearDown]
        public void OneTimeTearDown()
        {
            TestContext.WriteLine("This is the one time tear down");
        }
    }
}
