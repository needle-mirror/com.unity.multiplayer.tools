using System.Reflection;
using NUnit.Framework;
using UnityEngine;

namespace Unity.Multiplayer.Tools.NetStatsMonitor.Tests.Interface.Configuration
{
    class CreateAssetMenuTests
    {
        [Test]
        public void NetStatsMonitorConfiguration_CreateAssetMenu_UsesReadableLabel()
        {
            var attribute = typeof(NetStatsMonitorConfiguration).GetCustomAttribute<CreateAssetMenuAttribute>();

            Assert.IsNotNull(attribute);
            Assert.AreEqual("Multiplayer/Net Stats Monitor Configuration", attribute.menuName);
            Assert.AreEqual("NetStatsMonitorConfiguration", attribute.fileName);
        }
    }
}
