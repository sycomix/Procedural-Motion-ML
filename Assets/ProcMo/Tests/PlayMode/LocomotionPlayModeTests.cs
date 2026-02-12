using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using ProcMo.Runtime.Locomotion;
using ProcMo.Runtime.IK;
using ProcMo.Runtime.Gait;

namespace ProcMo.Tests.PlayMode
{
    public class LocomotionPlayModeTests
    {
        [UnityTest]
        public IEnumerator LocomotionMovesTowardTarget()
        {
            var agentGO = new GameObject("Agent");
            var locomotion = agentGO.AddComponent<LocomotionController>();
            locomotion.maxSpeed = 2f;

            Vector3 start = agentGO.transform.position;
            Vector3 target = start + Vector3.forward * 4f;
            locomotion.SetTarget(target);
            locomotion.SetMode(BehaviorMode.Walk);

            // wait a few frames
            float waitTime = 0f;
            while (waitTime < 1.0f)
            {
                waitTime += Time.deltaTime;
                yield return null;
            }

            float distAfter = Vector3.Distance(agentGO.transform.position, target);
            Assert.Less(distAfter, 3.9f, "Agent should have moved closer to the target after 1s");

            Object.Destroy(agentGO);
        }

        [UnityTest]
        public IEnumerator FootIK_SamplesGroundAndRespectsSwing()
        {
            // create a ground plane with collider
            var plane = GameObject.CreatePrimitive(PrimitiveType.Plane);
            plane.transform.position = Vector3.zero;

            // create an agent root above ground
            var root = new GameObject("root");
            root.transform.position = new Vector3(0f, 1f, 0f);

            var gaitGO = new GameObject("gait");
            var gait = gaitGO.AddComponent<GaitGenerator>();
            var profile = ScriptableObject.CreateInstance<GaitProfile>();
            profile.stepFrequency = 1.0f;
            profile.stepHeight = 0.2f;
            gait.profile = profile;

            var foot = root.AddComponent<FootIKHandler>();
            foot.gait = gait;
            foot.rootTransform = root.transform;
            foot.footHeightOffset = 0.02f;

            // simulate phase where left is swinging
            gait.Tick(0.25f);
            Vector3 leftIntended = foot.GetIntendedFootWorld(FootIKHandler.Leg.Left);
            Vector3 rightIntended = foot.GetIntendedFootWorld(FootIKHandler.Leg.Right);

            Assert.Greater(leftIntended.y, rightIntended.y + 0.05f, "Left foot should be higher during left swing");

            Vector3 leftGround = foot.SampleGroundPoint(leftIntended);
            Assert.AreEqual(foot.footHeightOffset, leftGround.y, 0.01f, "SampleGroundPoint should return ground + footHeightOffset on flat plane");

            Object.Destroy(plane);
            Object.Destroy(root);
            Object.Destroy(gaitGO);
            Object.Destroy(profile);

            yield return null;
        }
    }
}

