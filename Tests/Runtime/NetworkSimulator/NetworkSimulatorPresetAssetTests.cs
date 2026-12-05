using System.Reflection;
using NUnit.Framework;
using Unity.Multiplayer.Tools.NetworkSimulator.Runtime;
using UnityEngine;

namespace Unity.Multiplayer.Tools.Tests.NetworkSimulator
{
    internal class NetworkSimulatorPresetAssetTests
    {
        [Test]
        public void NetworkSimulatorPresetAsset_CreateAssetMenu_UsesReadableLabel()
        {
            var attribute = typeof(NetworkSimulatorPresetAsset).GetCustomAttribute<CreateAssetMenuAttribute>();

            Assert.IsNotNull(attribute);
            Assert.AreEqual("Multiplayer/Network Simulator Preset Asset", attribute.menuName);
            Assert.AreEqual(nameof(NetworkSimulatorPresetAsset), attribute.fileName);
        }
    }
}
