#if UNITY_INCLUDE_TESTS
using System;
using UnityEngine;
using ProcMo.Runtime.Gait;
using UnityEngine.Assertions;
using Object = UnityEngine.Object;

namespace ProcMo.Tests
{
    [TestFixture]
    public class GaitGeneratorTests
    {
        [Test]
        public void PhaseIncreasesWithTick()
        {
            var go = new GameObject();
            var gen = go.AddComponent<GaitGenerator>();
            var profile = ScriptableObject.CreateInstance<GaitProfile>();
            profile.stepFrequency = 1.0f;
            gen.profile = profile;

            gen.Tick(0.5f);
            var first = gen.Phase;
            gen.Tick(0.5f);
            var second = gen.Phase;
            Assert.IsTrue(second > first, "Phase should increase after Tick");

            Object.DestroyImmediate(go);
            Object.DestroyImmediate(profile);
        }

        [Test]
        public void LegSwingAlternatesAndProgress()
        {
            var go = new GameObject();
            var gen = go.AddComponent<GaitGenerator>();
            var profile = ScriptableObject.CreateInstance<GaitProfile>();
            profile.stepFrequency = 1.0f; // 1 unit time -> 1 phase
            gen.profile = profile;

            // At phase = 0.25 (left mid-swing)
            gen.Tick(0.25f);
            Assert.IsTrue(gen.IsLegSwinging(GaitGenerator.Leg.Left));
            Assert.IsFalse(gen.IsLegSwinging(GaitGenerator.Leg.Right));
            Assert.IsTrue(gen.GetLegSwingProgress(GaitGenerator.Leg.Left) > 0.4f);

            // Advance to phase = 0.75 (right mid-swing)
            gen.Tick(0.5f);
            Assert.IsTrue(gen.IsLegSwinging(GaitGenerator.Leg.Right));
            Assert.IsFalse(gen.IsLegSwinging(GaitGenerator.Leg.Left));
            Assert.IsTrue(gen.GetLegSwingProgress(GaitGenerator.Leg.Right) > 0.4f);

            Object.DestroyImmediate(go);
            Object.DestroyImmediate(profile);
        }

        [Test]
        public void FootTargetHasVerticalLiftDuringSwing()
        {
            var rootGO = new GameObject("root");
            var genGO = new GameObject();
            genGO.transform.position = Vector3.zero;
            var gen = genGO.AddComponent<GaitGenerator>();
            var profile = ScriptableObject.CreateInstance<GaitProfile>();
            profile.stepFrequency = 1.0f;
            profile.stepHeight = 0.2f;
            gen.profile = profile;

            // Position at phase where left is swinging
            gen.Tick(0.25f);
            var leftPos = gen.GetFootTargetWorld(GaitGenerator.Leg.Left, rootGO.transform);
            var rightPos = gen.GetFootTargetWorld(GaitGenerator.Leg.Right, rootGO.transform);

            Assert.IsTrue(leftPos.y > rightPos.y + 0.05f, "Swinging leg should be higher than stationary leg");

            Object.DestroyImmediate(rootGO);
            Object.DestroyImmediate(genGO);
            Object.DestroyImmediate(profile);
        }
    }

    public class TestFixtureAttribute : Attribute
    {
    }

    public class TestAttribute : Attribute
    {
    }
}
#endif