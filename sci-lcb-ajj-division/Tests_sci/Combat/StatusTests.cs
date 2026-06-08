using Models.Models;
using Tests.Combat;

namespace Tests.Services
{
    [TestClass]
    public class StatusTests : BaseTests
    {
        public StatusTests()
        {
        }

        [TestInitialize]
        public void Init()
        {
            base.Init();
        }

        [TestMethod]
        public void HasStatusFalseIfOtherStatusIsOnCard()
        {
            _playableCardA.AddStatusValue(Status.RAGE_STATUS_ID, 2);

            Assert.IsFalse(_playableCardA.HasStatus(Status.POISON_STATUS_ID));
        }

        [TestMethod]
        public void GetStatusValueReturnsZeroIfStatusIsMissing()
        {
            Assert.AreEqual(0, _playableCardA.GetStatusValue(Status.POISON_STATUS_ID));
        }

        [TestMethod]
        public void HasStatusTrueIfStatusSameId()
        {
            _playableCardA.AddStatusValue(Status.POISON_STATUS_ID, 3);

            Assert.IsTrue(_playableCardA.HasStatus(Status.POISON_STATUS_ID));
        }

        [TestMethod]
        public void AddStatusValueStacksAndDecrementsToRemoval()
        {
            _playableCardA.AddStatusValue(Status.POISON_STATUS_ID, 2);
            _playableCardA.AddStatusValue(Status.POISON_STATUS_ID, 3);

            Assert.AreEqual(5, _playableCardA.GetStatusValue(Status.POISON_STATUS_ID));

            _playableCardA.AddStatusValue(Status.POISON_STATUS_ID, -5);

            Assert.IsFalse(_playableCardA.HasStatus(Status.POISON_STATUS_ID));
            Assert.AreEqual(0, _playableCardA.GetStatusValue(Status.POISON_STATUS_ID));
        }
    }
}
