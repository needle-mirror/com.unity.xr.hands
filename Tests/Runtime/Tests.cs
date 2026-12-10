using NUnit.Framework;
using System.Collections;
using System.Linq;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SubsystemsImplementation.Extensions;
using UnityEngine.TestTools;
using UnityEngine.XR;
using UnityEngine.XR.Hands;
using UnityEngine.XR.Hands.Configuration;
using UnityEngine.XR.Hands.ProviderImplementation;

class Tests
{
    [Test]
    public void TestHandProcessingUtilHasFlagSameAsBitwiseCheck()
    {
        XRHandJointTrackingState trackingState1 = XRHandJointTrackingState.WillNeverBeValid;
        Assert.AreEqual((trackingState1 & XRHandJointTrackingState.WillNeverBeValid) != 0, true);
        Assert.AreEqual((trackingState1 & XRHandJointTrackingState.WillNeverBeValid) != 0,
            trackingState1.HasFlag(XRHandJointTrackingState.WillNeverBeValid));

        XRHandJointTrackingState trackingState2 = XRHandJointTrackingState.HighFidelityPose;
        Assert.AreEqual((trackingState2 & XRHandJointTrackingState.WillNeverBeValid) != 0, false);
        Assert.AreEqual((trackingState2 & XRHandJointTrackingState.WillNeverBeValid) != 0,
            trackingState2.HasFlag(XRHandJointTrackingState.WillNeverBeValid));
    }

    [Test]
    public void TestFingerIDsToJointIDs()
    {
        Assert.AreEqual((int)XRHandFingerID.Thumb.GetFrontJointID() + 3, (int)XRHandFingerID.Thumb.GetBackJointID());
        Assert.AreEqual((int)XRHandFingerID.Index.GetFrontJointID() + 4, (int)XRHandFingerID.Index.GetBackJointID());
        Assert.AreEqual((int)XRHandFingerID.Middle.GetFrontJointID() + 4, (int)XRHandFingerID.Middle.GetBackJointID());
        Assert.AreEqual((int)XRHandFingerID.Ring.GetFrontJointID() + 4, (int)XRHandFingerID.Ring.GetBackJointID());
        Assert.AreEqual((int)XRHandFingerID.Little.GetFrontJointID() + 4, (int)XRHandFingerID.Little.GetBackJointID());

        Assert.IsTrue(XRHandFingerID.Thumb.GetBackJointID() < XRHandFingerID.Index.GetFrontJointID());
        Assert.IsTrue(XRHandFingerID.Index.GetBackJointID() < XRHandFingerID.Middle.GetFrontJointID());
        Assert.IsTrue(XRHandFingerID.Middle.GetBackJointID() < XRHandFingerID.Ring.GetFrontJointID());
        Assert.IsTrue(XRHandFingerID.Ring.GetBackJointID() < XRHandFingerID.Little.GetFrontJointID());
    }

    [Test]
    public void CanCreateTestSubsystem()
    {
        var subsystem = TestHandUtils.CreateTestSubsystem();
        Assert.That(subsystem, Is.Not.Null);
        subsystem.Destroy();
    }

    [Test]
    public void SubsystemAsksForHandLayoutDuringCreate()
    {
        var subsystem = TestHandUtils.CreateTestSubsystem();

        var testProvider = subsystem.GetProvider() as TestHandProvider;
        Assert.IsNotNull(testProvider);
        Assert.AreEqual(1, testProvider.numGetHandLayoutCalls);

        subsystem.Destroy();
    }

    [Test]
    public void SubsystemWontAskProviderForHandDataWithoutStarting()
    {
        var subsystem = TestHandUtils.CreateTestSubsystem();
        for (var call = 0; call < 10; ++call)
        {
            var flags = subsystem.TryUpdateHands(
                ((call & 1) != 0)
                    ? XRHandSubsystem.UpdateType.Dynamic
                    : XRHandSubsystem.UpdateType.BeforeRender);
            Assert.AreEqual(XRHandSubsystem.UpdateSuccessFlags.None, flags);
        }

        var testProvider = subsystem.GetProvider() as TestHandProvider;
        Assert.IsNotNull(testProvider);
        Assert.AreEqual(0, testProvider.numTryUpdateHandsCalls);

        subsystem.Destroy();
    }

    [Test]
    public void SubsystemAsksForHandsDataIfRunning()
    {
        const int numUpdates = 10;
        var subsystem = TestHandUtils.CreateTestSubsystem();
        subsystem.Start();

        for (var call = 0; call < numUpdates; ++call)
        {
            var flags = subsystem.TryUpdateHands(
                ((call & 1) != 0)
                ? XRHandSubsystem.UpdateType.Dynamic
                : XRHandSubsystem.UpdateType.BeforeRender);
            Assert.AreEqual(XRHandSubsystem.UpdateSuccessFlags.All, flags);
        }

        var testProvider = subsystem.GetProvider() as TestHandProvider;
        Assert.IsNotNull(testProvider);
        Assert.AreEqual(numUpdates, testProvider.numTryUpdateHandsCalls);

        subsystem.Destroy();
    }

    [Test]
    public void HandsMarkedWithCorrectHandedness()
    {
        var subsystem = TestHandUtils.CreateTestSubsystem();

        Assert.AreEqual(Handedness.Left, subsystem.leftHand.handedness);
        Assert.AreEqual(Handedness.Right, subsystem.rightHand.handedness);

        subsystem.Destroy();
    }

    [Test]
    public void StopIsCalledImplicitlyOnDestroyIfRunning()
    {
        var subsystem = TestHandUtils.CreateTestSubsystem();
        subsystem.Start();
        subsystem.Destroy();

        var testProvider = subsystem.GetProvider() as TestHandProvider;
        Assert.IsNotNull(testProvider);
        Assert.AreEqual(1, testProvider.numStartCalls);
        Assert.AreEqual(1, testProvider.numStopCalls);
        Assert.AreEqual(1, testProvider.numDestroyCalls);
    }

    [Test]
    public void ProviderGivesValidHandDataWhenRunning()
    {
        var subsystem = TestHandUtils.CreateTestSubsystem();
        subsystem.Start();

        var updateFlags = subsystem.TryUpdateHands(XRHandSubsystem.UpdateType.Dynamic);
        Assert.AreEqual(XRHandSubsystem.UpdateSuccessFlags.All, updateFlags);

        TestHandUtils.AssertAreApproximatelyEqual(TestHandData.leftRoot, subsystem.leftHand.rootPose);
        TestHandUtils.AssertAreApproximatelyEqual(TestHandData.rightRoot, subsystem.rightHand.rootPose);

        int numValidLeftJoints = 0, numValidRightJoints = 0;
        for (int jointIndex = XRHandJointID.BeginMarker.ToIndex();
             jointIndex < XRHandJointID.EndMarker.ToIndex();
             ++jointIndex)
        {
            var id = XRHandJointIDUtility.FromIndex(jointIndex);

            var leftJoint = subsystem.leftHand.GetJoint(id);
            if (leftJoint.TryGetPose(out var leftPose))
            {
                ++numValidLeftJoints;
                TestHandUtils.AssertAreApproximatelyEqual(TestHandData.leftHand[jointIndex], leftPose);
            }
            else
            {
                Assert.IsFalse(subsystem.jointsInLayout[jointIndex]);
            }

            var rightJoint = subsystem.rightHand.GetJoint(id);
            if (rightJoint.TryGetPose(out var rightPose))
            {
                ++numValidRightJoints;
                TestHandUtils.AssertAreApproximatelyEqual(TestHandData.rightHand[jointIndex], rightPose);
            }
            else
            {
                Assert.IsFalse(subsystem.jointsInLayout[jointIndex]);
            }
        }

        Assert.AreEqual(26, numValidLeftJoints);
        Assert.AreEqual(26, numValidRightJoints);
        subsystem.Destroy();
    }

    [Test]
    public void MockProviderOnlyGivesHandPosesAndSensibleDefaults()
    {
        var subsystem = TestHandUtils.CreateTestSubsystem();
        subsystem.Start();

        var updateFlags = subsystem.TryUpdateHands(XRHandSubsystem.UpdateType.Dynamic);
        Assert.AreEqual(XRHandSubsystem.UpdateSuccessFlags.All, updateFlags);

        for (int jointIndex = XRHandJointID.BeginMarker.ToIndex();
             jointIndex < XRHandJointID.EndMarker.ToIndex();
             ++jointIndex)
        {
            var id = XRHandJointIDUtility.FromIndex(jointIndex);

            var leftJoint = subsystem.leftHand.GetJoint(id);
            Assert.AreEqual(XRHandJointTrackingState.Pose | XRHandJointTrackingState.HighFidelityPose, leftJoint.trackingState);
            Assert.IsFalse(leftJoint.TryGetRadius(out var leftRadius));
            Assert.IsFalse(leftJoint.TryGetLinearVelocity(out var leftLinearVelocity));
            Assert.IsFalse(leftJoint.TryGetAngularVelocity(out var leftAngularVelocity));
            Assert.AreEqual(0f, leftRadius);
            Assert.AreEqual(Vector3.zero, leftLinearVelocity);
            Assert.AreEqual(Vector3.zero, leftAngularVelocity);

            var rightJoint = subsystem.rightHand.GetJoint(id);
            Assert.AreEqual(XRHandJointTrackingState.Pose | XRHandJointTrackingState.HighFidelityPose, rightJoint.trackingState);
            Assert.IsFalse(rightJoint.TryGetRadius(out var rightRadius));
            Assert.IsFalse(rightJoint.TryGetLinearVelocity(out var rightLinearVelocity));
            Assert.IsFalse(rightJoint.TryGetAngularVelocity(out var rightAngularVelocity));
            Assert.AreEqual(0f, rightRadius);
            Assert.AreEqual(Vector3.zero, rightLinearVelocity);
            Assert.AreEqual(Vector3.zero, rightAngularVelocity);
        }

        subsystem.Destroy();
    }

    [Test]
    public void XRHandJointToStringNeverNull()
    {
        var subsystem = TestHandUtils.CreateTestSubsystem();

        for (int jointIndex = XRHandJointID.BeginMarker.ToIndex();
             jointIndex < XRHandJointID.EndMarker.ToIndex();
             ++jointIndex)
        {
            var id = XRHandJointIDUtility.FromIndex(jointIndex);
            var leftJoint = subsystem.leftHand.GetJoint(id);
            var rightJoint = subsystem.rightHand.GetJoint(id);
            Assert.AreNotEqual(null, leftJoint.ToString());
            Assert.AreNotEqual(null, rightJoint.ToString());
        }

        subsystem.Destroy();
    }

    [Test]
    public void ToIndexJustSubtractsOne()
    {
        Assert.AreEqual(XRHandJointID.Invalid.ToIndex(), (int)XRHandJointID.Invalid - 1);
        Assert.AreEqual(XRHandJointID.BeginMarker.ToIndex(), (int)XRHandJointID.BeginMarker - 1);
        Assert.AreEqual(XRHandJointID.Wrist.ToIndex(), (int)XRHandJointID.Wrist - 1);
        Assert.AreEqual(XRHandJointID.Palm.ToIndex(), (int)XRHandJointID.Palm - 1);
        Assert.AreEqual(XRHandJointID.ThumbMetacarpal.ToIndex(), (int)XRHandJointID.ThumbMetacarpal - 1);
        Assert.AreEqual(XRHandJointID.ThumbProximal.ToIndex(), (int)XRHandJointID.ThumbProximal - 1);
        Assert.AreEqual(XRHandJointID.ThumbDistal.ToIndex(), (int)XRHandJointID.ThumbDistal - 1);
        Assert.AreEqual(XRHandJointID.ThumbTip.ToIndex(), (int)XRHandJointID.ThumbTip - 1);
        Assert.AreEqual(XRHandJointID.IndexMetacarpal.ToIndex(), (int)XRHandJointID.IndexMetacarpal - 1);
        Assert.AreEqual(XRHandJointID.IndexProximal.ToIndex(), (int)XRHandJointID.IndexProximal - 1);
        Assert.AreEqual(XRHandJointID.IndexIntermediate.ToIndex(), (int)XRHandJointID.IndexIntermediate - 1);
        Assert.AreEqual(XRHandJointID.IndexDistal.ToIndex(), (int)XRHandJointID.IndexDistal - 1);
        Assert.AreEqual(XRHandJointID.IndexTip.ToIndex(), (int)XRHandJointID.IndexTip - 1);
        Assert.AreEqual(XRHandJointID.MiddleMetacarpal.ToIndex(), (int)XRHandJointID.MiddleMetacarpal - 1);
        Assert.AreEqual(XRHandJointID.MiddleProximal.ToIndex(), (int)XRHandJointID.MiddleProximal - 1);
        Assert.AreEqual(XRHandJointID.MiddleIntermediate.ToIndex(), (int)XRHandJointID.MiddleIntermediate - 1);
        Assert.AreEqual(XRHandJointID.MiddleDistal.ToIndex(), (int)XRHandJointID.MiddleDistal - 1);
        Assert.AreEqual(XRHandJointID.MiddleTip.ToIndex(), (int)XRHandJointID.MiddleTip - 1);
        Assert.AreEqual(XRHandJointID.RingMetacarpal.ToIndex(), (int)XRHandJointID.RingMetacarpal - 1);
        Assert.AreEqual(XRHandJointID.RingProximal.ToIndex(), (int)XRHandJointID.RingProximal - 1);
        Assert.AreEqual(XRHandJointID.RingIntermediate.ToIndex(), (int)XRHandJointID.RingIntermediate - 1);
        Assert.AreEqual(XRHandJointID.RingDistal.ToIndex(), (int)XRHandJointID.RingDistal - 1);
        Assert.AreEqual(XRHandJointID.RingTip.ToIndex(), (int)XRHandJointID.RingTip - 1);
        Assert.AreEqual(XRHandJointID.LittleMetacarpal.ToIndex(), (int)XRHandJointID.LittleMetacarpal - 1);
        Assert.AreEqual(XRHandJointID.LittleProximal.ToIndex(), (int)XRHandJointID.LittleProximal - 1);
        Assert.AreEqual(XRHandJointID.LittleIntermediate.ToIndex(), (int)XRHandJointID.LittleIntermediate - 1);
        Assert.AreEqual(XRHandJointID.LittleDistal.ToIndex(), (int)XRHandJointID.LittleDistal - 1);
        Assert.AreEqual(XRHandJointID.LittleTip.ToIndex(), (int)XRHandJointID.LittleTip - 1);
        Assert.AreEqual(XRHandJointID.EndMarker.ToIndex(), (int)XRHandJointID.EndMarker - 1);
    }

    [Test]
    public void FromIndexJustAddsOne()
    {
        Assert.AreEqual(XRHandJointIDUtility.FromIndex((int)XRHandJointID.Invalid - 1), XRHandJointID.Invalid);
        Assert.AreEqual(XRHandJointIDUtility.FromIndex((int)XRHandJointID.BeginMarker - 1), XRHandJointID.BeginMarker);
        Assert.AreEqual(XRHandJointIDUtility.FromIndex((int)XRHandJointID.Wrist - 1), XRHandJointID.Wrist);
        Assert.AreEqual(XRHandJointIDUtility.FromIndex((int)XRHandJointID.Palm - 1), XRHandJointID.Palm);
        Assert.AreEqual(XRHandJointIDUtility.FromIndex((int)XRHandJointID.ThumbMetacarpal - 1), XRHandJointID.ThumbMetacarpal);
        Assert.AreEqual(XRHandJointIDUtility.FromIndex((int)XRHandJointID.ThumbProximal - 1), XRHandJointID.ThumbProximal);
        Assert.AreEqual(XRHandJointIDUtility.FromIndex((int)XRHandJointID.ThumbDistal - 1), XRHandJointID.ThumbDistal);
        Assert.AreEqual(XRHandJointIDUtility.FromIndex((int)XRHandJointID.ThumbTip - 1), XRHandJointID.ThumbTip);
        Assert.AreEqual(XRHandJointIDUtility.FromIndex((int)XRHandJointID.IndexMetacarpal - 1), XRHandJointID.IndexMetacarpal);
        Assert.AreEqual(XRHandJointIDUtility.FromIndex((int)XRHandJointID.IndexProximal - 1), XRHandJointID.IndexProximal);
        Assert.AreEqual(XRHandJointIDUtility.FromIndex((int)XRHandJointID.IndexIntermediate - 1), XRHandJointID.IndexIntermediate);
        Assert.AreEqual(XRHandJointIDUtility.FromIndex((int)XRHandJointID.IndexDistal - 1), XRHandJointID.IndexDistal);
        Assert.AreEqual(XRHandJointIDUtility.FromIndex((int)XRHandJointID.IndexTip - 1), XRHandJointID.IndexTip);
        Assert.AreEqual(XRHandJointIDUtility.FromIndex((int)XRHandJointID.MiddleMetacarpal - 1), XRHandJointID.MiddleMetacarpal);
        Assert.AreEqual(XRHandJointIDUtility.FromIndex((int)XRHandJointID.MiddleProximal - 1), XRHandJointID.MiddleProximal);
        Assert.AreEqual(XRHandJointIDUtility.FromIndex((int)XRHandJointID.MiddleIntermediate - 1), XRHandJointID.MiddleIntermediate);
        Assert.AreEqual(XRHandJointIDUtility.FromIndex((int)XRHandJointID.MiddleDistal - 1), XRHandJointID.MiddleDistal);
        Assert.AreEqual(XRHandJointIDUtility.FromIndex((int)XRHandJointID.MiddleTip - 1), XRHandJointID.MiddleTip);
        Assert.AreEqual(XRHandJointIDUtility.FromIndex((int)XRHandJointID.RingMetacarpal - 1), XRHandJointID.RingMetacarpal);
        Assert.AreEqual(XRHandJointIDUtility.FromIndex((int)XRHandJointID.RingProximal - 1), XRHandJointID.RingProximal);
        Assert.AreEqual(XRHandJointIDUtility.FromIndex((int)XRHandJointID.RingIntermediate - 1), XRHandJointID.RingIntermediate);
        Assert.AreEqual(XRHandJointIDUtility.FromIndex((int)XRHandJointID.RingDistal - 1), XRHandJointID.RingDistal);
        Assert.AreEqual(XRHandJointIDUtility.FromIndex((int)XRHandJointID.RingTip - 1), XRHandJointID.RingTip);
        Assert.AreEqual(XRHandJointIDUtility.FromIndex((int)XRHandJointID.LittleMetacarpal - 1), XRHandJointID.LittleMetacarpal);
        Assert.AreEqual(XRHandJointIDUtility.FromIndex((int)XRHandJointID.LittleProximal - 1), XRHandJointID.LittleProximal);
        Assert.AreEqual(XRHandJointIDUtility.FromIndex((int)XRHandJointID.LittleIntermediate - 1), XRHandJointID.LittleIntermediate);
        Assert.AreEqual(XRHandJointIDUtility.FromIndex((int)XRHandJointID.LittleDistal - 1), XRHandJointID.LittleDistal);
        Assert.AreEqual(XRHandJointIDUtility.FromIndex((int)XRHandJointID.LittleTip - 1), XRHandJointID.LittleTip);
        Assert.AreEqual(XRHandJointIDUtility.FromIndex((int)XRHandJointID.EndMarker - 1), XRHandJointID.EndMarker);
    }

    [Test]
    public void SubsystemPassesUpdateTypeDirectlyToProvider()
    {
        var subsystem = TestHandUtils.CreateTestSubsystem();
        var testProvider = subsystem.GetProvider() as TestHandProvider;
        subsystem.Start();

        subsystem.TryUpdateHands(XRHandSubsystem.UpdateType.Dynamic);
        Assert.IsNotNull(testProvider);
        Assert.AreEqual(XRHandSubsystem.UpdateType.Dynamic, testProvider.mostRecentUpdateType);

        subsystem.TryUpdateHands(XRHandSubsystem.UpdateType.BeforeRender);
        Assert.AreEqual(XRHandSubsystem.UpdateType.BeforeRender, testProvider.mostRecentUpdateType);

        subsystem.Destroy();
    }

    [Test]
    public void HandsUpdatedCallbackWorks()
    {
        var flags = XRHandSubsystem.UpdateSuccessFlags.None;
        void OnUpdatedHands(XRHandSubsystem xrHandSubsystem, XRHandSubsystem.UpdateSuccessFlags updateSuccessFlags, XRHandSubsystem.UpdateType updateType) => flags = updateSuccessFlags;

        var subsystem = TestHandUtils.CreateTestSubsystem();
        subsystem.updatedHands += OnUpdatedHands;
        subsystem.Start();

        subsystem.TryUpdateHands(XRHandSubsystem.UpdateType.Dynamic);
        Assert.AreEqual(XRHandSubsystem.UpdateSuccessFlags.All, flags);

        subsystem.Destroy();
    }

    [Test]
    public void DescriptorCinfoEqualsReturnsTrue()
    {
        var testCinfo = new XRHandSubsystemDescriptor.Cinfo
        {
            id = TestHandProvider.descriptorId,
            providerType = typeof(TestHandProvider)
        };

        var testCinfo2 = new XRHandSubsystemDescriptor.Cinfo
        {
            id = TestHandProvider.descriptorId,
            providerType = typeof(TestHandProvider)
        };

        Assert.IsTrue(testCinfo.Equals(testCinfo2));
        Assert.AreEqual(testCinfo.GetHashCode(), testCinfo2.GetHashCode());
    }

    [Test]
    public void DescriptorCinfoEqualsReturnsFalse()
    {
        var testCinfo = new XRHandSubsystemDescriptor.Cinfo
        {
            id = TestHandProvider.descriptorId,
            providerType = typeof(TestHandProvider)
        };

        var testCinfo2 = new XRHandSubsystemDescriptor.Cinfo
        {
            id = "Dummy-Hands"
        };

        Assert.IsFalse(testCinfo.Equals(testCinfo2));
        Assert.AreNotEqual(testCinfo.GetHashCode(), testCinfo2.GetHashCode());
    }

    [Test]
    public void JointIDsMatch()
    {
        var subsystem = TestHandUtils.CreateTestSubsystem();
        subsystem.Start();

        var flags = subsystem.TryUpdateHands(XRHandSubsystem.UpdateType.Dynamic);
        Assert.AreEqual(XRHandSubsystem.UpdateSuccessFlags.All, flags);

        for (int jointIndex = XRHandJointID.BeginMarker.ToIndex();
             jointIndex < XRHandJointID.EndMarker.ToIndex();
             ++jointIndex)
        {
            var id = XRHandJointIDUtility.FromIndex(jointIndex);
            var leftJoint = subsystem.leftHand.GetJoint(id);
            var rightJoint = subsystem.rightHand.GetJoint(id);

            Assert.AreEqual(id, leftJoint.id);
            Assert.AreEqual(id, rightJoint.id);
        }

        subsystem.Destroy();
    }

    [Test]
    public void TestJointsAreInSubsystemLayout()
    {
        var subsystem = TestHandUtils.CreateTestSubsystem();

        for (int jointIndex = XRHandJointID.BeginMarker.ToIndex();
             jointIndex < XRHandJointID.EndMarker.ToIndex();
             ++jointIndex)
        {
            Assert.AreEqual(TestHandData.jointsInLayout[jointIndex], subsystem.jointsInLayout[jointIndex]);
        }

        subsystem.Destroy();
    }

    [Test]
    public void TestConfigurationUpdate()
    {
        var subsystem = TestHandUtils.CreateTestSubsystem();
        XRHandSubsystemConfiguration configuration = new()
        {
            xrHandDevicePoseSource = XRHandDevicePoseSource.CommonGestures,
        };

        XRHandDevicePoseSource expectedPoseSource = XRHandDevicePoseSource.CommonGestures;
        XRHandSubsystemConfiguration receivedConfiguration = default;
        XRHandSubsystem subsystemSender = null;
        bool configurationUpdatedInvoked = false;
        subsystem.configurationUpdated += (args) =>
        {
            receivedConfiguration = args.newConfiguration;
            subsystemSender = args.subsystem;
            configurationUpdatedInvoked = true;
        };

        subsystem.UpdateHandsConfiguration(configuration);

        Assert.That(configurationUpdatedInvoked, Is.True);
        Assert.That(receivedConfiguration, Is.EqualTo(configuration));
        Assert.That(receivedConfiguration.xrHandDevicePoseSource, Is.EqualTo(expectedPoseSource));
        Assert.That(subsystemSender, Is.EqualTo(subsystem));
        Assert.That(subsystem.handSubsystemConfiguration, Is.EqualTo(configuration));
        Assert.That(subsystem.handSubsystemConfiguration.xrHandDevicePoseSource, Is.EqualTo(expectedPoseSource));

        expectedPoseSource = XRHandDevicePoseSource.LegacyJointRecognition;
        subsystemSender = null;
        configurationUpdatedInvoked = false;
        configuration.xrHandDevicePoseSource = expectedPoseSource;
        subsystem.UpdateHandsConfiguration(configuration);

        Assert.That(configurationUpdatedInvoked, Is.True);
        Assert.That(receivedConfiguration, Is.EqualTo(configuration));
        Assert.That(receivedConfiguration.xrHandDevicePoseSource, Is.EqualTo(expectedPoseSource));
        Assert.That(subsystemSender, Is.EqualTo(subsystem));
        Assert.That(subsystem.handSubsystemConfiguration, Is.EqualTo(configuration));
        Assert.That(subsystem.handSubsystemConfiguration.xrHandDevicePoseSource, Is.EqualTo(expectedPoseSource));

        // Setting the configuration to the same value should not retrigger the updated event
        subsystemSender = null;
        configurationUpdatedInvoked = false;
        subsystem.UpdateHandsConfiguration(configuration);

        Assert.That(configurationUpdatedInvoked, Is.False);
        Assert.That(subsystemSender, Is.Null);
    }

    [UnityTest]
    public IEnumerator CommonGesturePoseUpdatesXRHandDevice([ValueSource(typeof(TestHandUtils), nameof(TestHandUtils.handednessOptions))] Handedness handedness)
    {
#if ENABLE_INPUT_SYSTEM
        Assume.That(handedness, Is.Not.EqualTo(Handedness.Invalid));
        Assume.That(XRHandDevice.leftHand, Is.Null);
        Assume.That(XRHandDevice.rightHand, Is.Null);

        var expectedData = TestCommonGestureData.GetCommonGestureData(handedness);
        var subsystem = TestHandUtils.CreateTestSubsystem();
        var configuration = new XRHandSubsystemConfiguration
        {
            xrHandDevicePoseSource = XRHandDevicePoseSource.CommonGestures,
        };
        subsystem.UpdateHandsConfiguration(configuration);
        subsystem.Start();

        var provider = (TestHandProvider)subsystem.GetProvider();
        provider.commonGestureBehavior = TestHandProvider.CommonGestureBehavior.Extended;

        if (handedness == Handedness.Left)
            XRHandDevice.leftHand = XRHandDevice.Create(subsystem, Handedness.Left, XRHandSubsystem.UpdateSuccessFlags.None, XRHandSubsystem.UpdateType.Dynamic);
        else if (handedness == Handedness.Right)
            XRHandDevice.rightHand = XRHandDevice.Create(subsystem, Handedness.Right, XRHandSubsystem.UpdateSuccessFlags.None, XRHandSubsystem.UpdateType.Dynamic);

        XRHandDevice currentHandDevice = handedness == Handedness.Left ? XRHandDevice.leftHand : XRHandDevice.rightHand;
        Assert.That(currentHandDevice, Is.Not.Null);

        // It takes at least one Input System update for the rotations to change from default to identity
        InputSystem.Update();
        yield return null;

        // Assert tracking states are default and poses are identity before subsystem update
        Assert.That((InputTrackingState)currentHandDevice.pinchTrackingState.ReadValue(), Is.EqualTo(InputTrackingState.None));
        Assert.That(currentHandDevice.pinchIsTracked.IsPressed(), Is.False);
        Assert.That(currentHandDevice.pinchPosition.ReadValue(), Is.EqualTo(Vector3.zero));
        Assert.That(currentHandDevice.pinchRotation.ReadValue(), Is.EqualTo(Quaternion.identity));
        Assert.That(currentHandDevice.pinchValue.ReadValue(), Is.EqualTo(0f));
        Assert.That(currentHandDevice.pinchTouched.IsPressed(), Is.False);
        Assert.That(currentHandDevice.pinchReady.IsPressed(), Is.False);

        Assert.That((InputTrackingState)currentHandDevice.aimTrackingState.ReadValue(), Is.EqualTo(InputTrackingState.None));
        Assert.That(currentHandDevice.aimIsTracked.IsPressed(), Is.False);
        Assert.That(currentHandDevice.aimPosition.ReadValue(), Is.EqualTo(Vector3.zero));
        Assert.That(currentHandDevice.aimRotation.ReadValue(), Is.EqualTo(Quaternion.identity));
        Assert.That(currentHandDevice.aimActivateValue.ReadValue(), Is.EqualTo(0f));
        Assert.That(currentHandDevice.aimActivated.IsPressed(), Is.False);
        Assert.That(currentHandDevice.aimActivateReady.IsPressed(), Is.False);

        Assert.That((InputTrackingState)currentHandDevice.gripTrackingState.ReadValue(), Is.EqualTo(InputTrackingState.None));
        Assert.That(currentHandDevice.gripIsTracked.IsPressed(), Is.False);
        Assert.That(currentHandDevice.gripPosition.ReadValue(), Is.EqualTo(Vector3.zero));
        Assert.That(currentHandDevice.gripRotation.ReadValue(), Is.EqualTo(Quaternion.identity));
        Assert.That(currentHandDevice.graspValue.ReadValue(), Is.EqualTo(0f));
        Assert.That(currentHandDevice.graspFirm.IsPressed(), Is.False);
        Assert.That(currentHandDevice.graspReady.IsPressed(), Is.False);

        Assert.That((InputTrackingState)currentHandDevice.pokeTrackingState.ReadValue(), Is.EqualTo(InputTrackingState.None));
        Assert.That(currentHandDevice.pokeIsTracked.IsPressed(), Is.False);
        Assert.That(currentHandDevice.pokePosition.ReadValue(), Is.EqualTo(Vector3.zero));
        Assert.That(currentHandDevice.pokeRotation.ReadValue(), Is.EqualTo(Quaternion.identity));

        Assert.That((InputTrackingState)currentHandDevice.wristTrackingState.ReadValue(), Is.EqualTo(InputTrackingState.None));
        Assert.That(currentHandDevice.wristIsTracked.IsPressed(), Is.False);
        Assert.That(currentHandDevice.wristPosition.ReadValue(), Is.EqualTo(Vector3.zero));
        Assert.That(currentHandDevice.wristRotation.ReadValue(), Is.EqualTo(Quaternion.identity));

        Assert.That((InputTrackingState)currentHandDevice.trackingState.ReadValue(), Is.EqualTo(InputTrackingState.None));
        Assert.That(currentHandDevice.isTracked.IsPressed(), Is.False);
        Assert.That(currentHandDevice.devicePosition.ReadValue(), Is.EqualTo(Vector3.zero));
        Assert.That(currentHandDevice.deviceRotation.ReadValue(), Is.EqualTo(Quaternion.identity));

        Assert.That(subsystem.TryUpdateHands(XRHandSubsystem.UpdateType.Dynamic), Is.EqualTo(XRHandSubsystem.UpdateSuccessFlags.All));
        InputSystem.Update();
        yield return null;

        XRHand currentHand = handedness == Handedness.Left ? subsystem.leftHand : subsystem.rightHand;

        var wristJoint = currentHand.GetJoint(XRHandJointID.Wrist);
        Assert.That(wristJoint.TryGetPose(out var wristPose), Is.True);

        Assert.That((InputTrackingState)currentHandDevice.pinchTrackingState.ReadValue(), Is.EqualTo(InputTrackingState.Position | InputTrackingState.Rotation));
        Assert.That(currentHandDevice.pinchIsTracked.IsPressed(), Is.EqualTo(expectedData.pinchPoseIsTracked));
        Assert.That(currentHandDevice.pinchPosition.ReadValue(), Is.EqualTo(expectedData.pinchPose.position));
        Assert.That(currentHandDevice.pinchRotation.ReadValue(), Is.EqualTo(expectedData.pinchPose.rotation));
        Assert.That(currentHandDevice.pinchValue.ReadValue(), Is.EqualTo(expectedData.pinchValue));
        Assert.That(currentHandDevice.pinchTouched.IsPressed(), Is.EqualTo(expectedData.pinchTouchedState));
        Assert.That(currentHandDevice.pinchReady.IsPressed(), Is.True);

        Assert.That((InputTrackingState)currentHandDevice.aimTrackingState.ReadValue(), Is.EqualTo(InputTrackingState.Position | InputTrackingState.Rotation));
        Assert.That(currentHandDevice.aimIsTracked.IsPressed(), Is.EqualTo(expectedData.aimPoseIsTracked));
        Assert.That(currentHandDevice.aimPosition.ReadValue(), Is.EqualTo(expectedData.aimPose.position));
        Assert.That(currentHandDevice.aimRotation.ReadValue(), Is.EqualTo(expectedData.aimPose.rotation));
        Assert.That(currentHandDevice.aimActivateValue.ReadValue(), Is.EqualTo(expectedData.aimActivateValue));
        Assert.That(currentHandDevice.aimActivated.IsPressed(), Is.EqualTo(expectedData.aimActivatedState));
        Assert.That(currentHandDevice.aimActivateReady.IsPressed(), Is.True);

        Assert.That((InputTrackingState)currentHandDevice.gripTrackingState.ReadValue(), Is.EqualTo(InputTrackingState.Position | InputTrackingState.Rotation));
        Assert.That(currentHandDevice.gripIsTracked.IsPressed(), Is.EqualTo(expectedData.gripPoseIsTracked));
        Assert.That(currentHandDevice.gripPosition.ReadValue(), Is.EqualTo(expectedData.gripPose.position));
        Assert.That(currentHandDevice.gripRotation.ReadValue(), Is.EqualTo(expectedData.gripPose.rotation));
        Assert.That(currentHandDevice.graspValue.ReadValue(), Is.EqualTo(expectedData.graspValue));
        Assert.That(currentHandDevice.graspFirm.IsPressed(), Is.EqualTo(expectedData.graspFirmState));
        Assert.That(currentHandDevice.graspReady.IsPressed(), Is.True);

        Assert.That((InputTrackingState)currentHandDevice.pokeTrackingState.ReadValue(), Is.EqualTo(InputTrackingState.Position | InputTrackingState.Rotation));
        Assert.That(currentHandDevice.pokeIsTracked.IsPressed(), Is.EqualTo(expectedData.pokePoseIsTracked));
        Assert.That(currentHandDevice.pokePosition.ReadValue(), Is.EqualTo(expectedData.pokePose.position));
        Assert.That(currentHandDevice.pokeRotation.ReadValue(), Is.EqualTo(expectedData.pokePose.rotation));

        Assert.That((InputTrackingState)currentHandDevice.wristTrackingState.ReadValue(), Is.EqualTo(InputTrackingState.Position | InputTrackingState.Rotation));
        Assert.That(currentHandDevice.wristIsTracked.IsPressed(), Is.EqualTo((wristJoint.trackingState & XRHandJointTrackingState.HighFidelityPose) != 0));
        Assert.That(currentHandDevice.wristPosition.ReadValue(), Is.EqualTo(wristPose.position));
        Assert.That(currentHandDevice.wristRotation.ReadValue(), Is.EqualTo(wristPose.rotation));

        Assert.That((InputTrackingState)currentHandDevice.trackingState.ReadValue(), Is.EqualTo(InputTrackingState.Position | InputTrackingState.Rotation));
        Assert.That(currentHandDevice.isTracked.IsPressed(), Is.EqualTo(expectedData.gripPoseIsTracked));
        Assert.That(currentHandDevice.devicePosition.ReadValue(), Is.EqualTo(expectedData.gripPose.position));
        Assert.That(currentHandDevice.deviceRotation.ReadValue(), Is.EqualTo(expectedData.gripPose.rotation));

        subsystem.Destroy();
        InputSystem.RemoveDevice(currentHandDevice);
        XRHandDevice.leftHand = null;
        XRHandDevice.rightHand = null;
#else
        yield return null;
#endif
    }

    [UnityTest]
    public IEnumerator LegacyJointRecognitionPoseUpdatesXRHandDevice([ValueSource(typeof(TestHandUtils), nameof(TestHandUtils.handednessOptions))] Handedness handedness)
    {
#if ENABLE_INPUT_SYSTEM
        Assume.That(handedness, Is.Not.EqualTo(Handedness.Invalid));
        Assume.That(XRHandDevice.leftHand, Is.Null);
        Assume.That(XRHandDevice.rightHand, Is.Null);

        var expectedData = TestCommonGestureData.GetCommonGestureData(handedness);
        var subsystem = TestHandUtils.CreateTestSubsystem();
        var configuration = new XRHandSubsystemConfiguration
        {
            xrHandDevicePoseSource = XRHandDevicePoseSource.LegacyJointRecognition,
        };

        subsystem.UpdateHandsConfiguration(configuration);
        subsystem.Start();

        var provider = (TestHandProvider)subsystem.GetProvider();
        provider.commonGestureBehavior = TestHandProvider.CommonGestureBehavior.CorePosesOnly;

        if (handedness == Handedness.Left)
            XRHandDevice.leftHand = XRHandDevice.Create(subsystem, Handedness.Left, XRHandSubsystem.UpdateSuccessFlags.None, XRHandSubsystem.UpdateType.Dynamic);
        else if (handedness == Handedness.Right)
            XRHandDevice.rightHand = XRHandDevice.Create(subsystem, Handedness.Right, XRHandSubsystem.UpdateSuccessFlags.None, XRHandSubsystem.UpdateType.Dynamic);

        XRHandDevice currentHandDevice = handedness == Handedness.Left ? XRHandDevice.leftHand : XRHandDevice.rightHand;
        Assert.That(currentHandDevice, Is.Not.Null);

        // It takes at least one Input System update for the rotations to change from default to identity
        InputSystem.Update();
        yield return null;

        // Assert tracking states are default and poses are identity before subsystem update
        Assert.That((InputTrackingState)currentHandDevice.trackingState.ReadValue(), Is.EqualTo(InputTrackingState.None));
        Assert.That(currentHandDevice.isTracked.IsPressed(), Is.False);
        Assert.That(currentHandDevice.devicePosition.ReadValue(), Is.EqualTo(Vector3.zero));
        Assert.That(currentHandDevice.deviceRotation.ReadValue(), Is.EqualTo(Quaternion.identity));

        Assert.That((InputTrackingState)currentHandDevice.wristTrackingState.ReadValue(), Is.EqualTo(InputTrackingState.None));
        Assert.That(currentHandDevice.wristIsTracked.IsPressed(), Is.False);
        Assert.That(currentHandDevice.wristPosition.ReadValue(), Is.EqualTo(Vector3.zero));
        Assert.That(currentHandDevice.wristRotation.ReadValue(), Is.EqualTo(Quaternion.identity));

        Assert.That((InputTrackingState)currentHandDevice.gripTrackingState.ReadValue(), Is.EqualTo(InputTrackingState.None));
        Assert.That(currentHandDevice.gripIsTracked.IsPressed(), Is.False);
        Assert.That(currentHandDevice.gripPosition.ReadValue(), Is.EqualTo(Vector3.zero));
        Assert.That(currentHandDevice.gripRotation.ReadValue(), Is.EqualTo(Quaternion.identity));

        Assert.That((InputTrackingState)currentHandDevice.pokeTrackingState.ReadValue(), Is.EqualTo(InputTrackingState.None));
        Assert.That(currentHandDevice.pokeIsTracked.IsPressed(), Is.False);
        Assert.That(currentHandDevice.pokePosition.ReadValue(), Is.EqualTo(Vector3.zero));
        Assert.That(currentHandDevice.pokeRotation.ReadValue(), Is.EqualTo(Quaternion.identity));

        Assert.That((InputTrackingState)currentHandDevice.pinchTrackingState.ReadValue(), Is.EqualTo(InputTrackingState.None));
        Assert.That(currentHandDevice.pinchIsTracked.IsPressed(), Is.False);
        Assert.That(currentHandDevice.pinchPosition.ReadValue(), Is.EqualTo(Vector3.zero));
        Assert.That(currentHandDevice.pinchRotation.ReadValue(), Is.EqualTo(Quaternion.identity));

        Assert.That((InputTrackingState)currentHandDevice.aimTrackingState.ReadValue(), Is.EqualTo(InputTrackingState.None));
        Assert.That(currentHandDevice.aimIsTracked.IsPressed(), Is.False);
        Assert.That(currentHandDevice.aimPosition.ReadValue(), Is.EqualTo(Vector3.zero));
        Assert.That(currentHandDevice.aimRotation.ReadValue(), Is.EqualTo(Quaternion.identity));

        Assert.That(subsystem.TryUpdateHands(XRHandSubsystem.UpdateType.Dynamic), Is.EqualTo(XRHandSubsystem.UpdateSuccessFlags.All));
        InputSystem.Update();
        yield return null;

        XRHand currentHand = handedness == Handedness.Left ? subsystem.leftHand : subsystem.rightHand;

        var wristJoint = currentHand.GetJoint(XRHandJointID.Wrist);
        var palmJoint = currentHand.GetJoint(XRHandJointID.Palm);
        var indexTipJoint = currentHand.GetJoint(XRHandJointID.IndexTip);
        var thumbTipJoint = currentHand.GetJoint(XRHandJointID.ThumbTip);
        Assert.That(wristJoint.TryGetPose(out var wristPose), Is.True);
        Assert.That(palmJoint.TryGetPose(out var palmPose), Is.True);
        Assert.That(indexTipJoint.TryGetPose(out var indexTipPose), Is.True);
        Assert.That(thumbTipJoint.TryGetPose(out var thumbTipPose), Is.True);

        Assert.That((InputTrackingState)currentHandDevice.trackingState.ReadValue(), Is.EqualTo(InputTrackingState.Position | InputTrackingState.Rotation));
        Assert.That(currentHandDevice.isTracked.IsPressed(), Is.EqualTo((wristJoint.trackingState & XRHandJointTrackingState.HighFidelityPose) != 0));
        Assert.That(currentHandDevice.devicePosition.ReadValue(), Is.EqualTo(wristPose.position));
        Assert.That(currentHandDevice.deviceRotation.ReadValue(), Is.EqualTo(wristPose.rotation));

        Assert.That((InputTrackingState)currentHandDevice.wristTrackingState.ReadValue(), Is.EqualTo(InputTrackingState.Position | InputTrackingState.Rotation));
        Assert.That(currentHandDevice.wristIsTracked.IsPressed(), Is.EqualTo((wristJoint.trackingState & XRHandJointTrackingState.HighFidelityPose) != 0));
        Assert.That(currentHandDevice.wristPosition.ReadValue(), Is.EqualTo(wristPose.position));
        Assert.That(currentHandDevice.wristRotation.ReadValue(), Is.EqualTo(wristPose.rotation));

        Assert.That((InputTrackingState)currentHandDevice.gripTrackingState.ReadValue(), Is.EqualTo(InputTrackingState.Position | InputTrackingState.Rotation));
        Assert.That(currentHandDevice.gripIsTracked.IsPressed(), Is.EqualTo((palmJoint.trackingState & XRHandJointTrackingState.HighFidelityPose) != 0));
        Assert.That(currentHandDevice.gripPosition.ReadValue(), Is.EqualTo(palmPose.position));
        Assert.That(currentHandDevice.gripRotation.ReadValue(), Is.EqualTo(palmPose.rotation));

        Assert.That((InputTrackingState)currentHandDevice.pokeTrackingState.ReadValue(), Is.EqualTo(InputTrackingState.Position | InputTrackingState.Rotation));
        Assert.That(currentHandDevice.pokeIsTracked.IsPressed(), Is.EqualTo((indexTipJoint.trackingState & XRHandJointTrackingState.HighFidelityPose) != 0));
        Assert.That(currentHandDevice.pokePosition.ReadValue(), Is.EqualTo(indexTipPose.position));
        Assert.That(currentHandDevice.pokeRotation.ReadValue(), Is.EqualTo(indexTipPose.rotation));

        Assert.That((InputTrackingState)currentHandDevice.pinchTrackingState.ReadValue(), Is.EqualTo(InputTrackingState.Position | InputTrackingState.Rotation));
        Assert.That(currentHandDevice.pinchIsTracked.IsPressed(), Is.EqualTo((thumbTipJoint.trackingState & XRHandJointTrackingState.HighFidelityPose) != 0));
        Assert.That(currentHandDevice.pinchPosition.ReadValue(), Is.EqualTo(thumbTipPose.position));
        Assert.That(currentHandDevice.pinchRotation.ReadValue(), Is.EqualTo(thumbTipPose.rotation));

        Assert.That((InputTrackingState)currentHandDevice.aimTrackingState.ReadValue(), Is.EqualTo(InputTrackingState.Position | InputTrackingState.Rotation));
        Assert.That(currentHandDevice.aimIsTracked.IsPressed(), Is.EqualTo(expectedData.aimPoseIsTracked));
        Assert.That(currentHandDevice.aimPosition.ReadValue(), Is.EqualTo(expectedData.aimPose.position));
        Assert.That(currentHandDevice.aimRotation.ReadValue(), Is.EqualTo(expectedData.aimPose.rotation));

        Assert.That(currentHandDevice.graspValue.ReadValue(), Is.EqualTo(0f));
        Assert.That(currentHandDevice.graspFirm.IsPressed(), Is.False);
        Assert.That(currentHandDevice.graspReady.IsPressed(), Is.False);
        Assert.That(currentHandDevice.pinchValue.ReadValue(), Is.EqualTo(0f));
        Assert.That(currentHandDevice.pinchTouched.IsPressed(), Is.False);
        Assert.That(currentHandDevice.pinchReady.IsPressed(), Is.False);
        Assert.That(currentHandDevice.aimActivateValue.ReadValue(), Is.EqualTo(0f));
        Assert.That(currentHandDevice.aimActivated.IsPressed(), Is.False);
        Assert.That(currentHandDevice.aimActivateReady.IsPressed(), Is.False);

        subsystem.Destroy();
        InputSystem.RemoveDevice(currentHandDevice);
        XRHandDevice.leftHand = null;
        XRHandDevice.rightHand = null;
#else
        yield return null;
#endif
    }

    [UnityTest]
    public IEnumerator LegacyJointRecognitionGestureValuesUpdateXRHandDevice([ValueSource(typeof(TestHandUtils), nameof(TestHandUtils.handednessOptions))] Handedness handedness)
    {
#if ENABLE_INPUT_SYSTEM
        Assume.That(handedness, Is.Not.EqualTo(Handedness.Invalid));
        Assume.That(XRHandDevice.leftHand, Is.Null);
        Assume.That(XRHandDevice.rightHand, Is.Null);

        var expectedData = TestCommonGestureData.GetCommonGestureData(handedness);
        var subsystem = TestHandUtils.CreateTestSubsystem();
        XRHandDevice currentHandDevice = null;

        try
        {
            var configuration = new XRHandSubsystemConfiguration
            {
                xrHandDevicePoseSource = XRHandDevicePoseSource.LegacyJointRecognition,
            };

            subsystem.UpdateHandsConfiguration(configuration);
            subsystem.Start();

            var provider = (TestHandProvider)subsystem.GetProvider();
            provider.commonGestureBehavior = TestHandProvider.CommonGestureBehavior.Extended;

            if (handedness == Handedness.Left)
                XRHandDevice.leftHand = XRHandDevice.Create(subsystem, Handedness.Left, XRHandSubsystem.UpdateSuccessFlags.None, XRHandSubsystem.UpdateType.Dynamic);
            else
                XRHandDevice.rightHand = XRHandDevice.Create(subsystem, Handedness.Right, XRHandSubsystem.UpdateSuccessFlags.None, XRHandSubsystem.UpdateType.Dynamic);

            currentHandDevice = handedness == Handedness.Left ? XRHandDevice.leftHand : XRHandDevice.rightHand;
            Assert.That(currentHandDevice, Is.Not.Null);

            Assert.That(subsystem.TryUpdateHands(XRHandSubsystem.UpdateType.Dynamic), Is.EqualTo(XRHandSubsystem.UpdateSuccessFlags.All));
            InputSystem.Update();
            yield return null;

            XRHand currentHand = handedness == Handedness.Left ? subsystem.leftHand : subsystem.rightHand;
            var wristJoint = currentHand.GetJoint(XRHandJointID.Wrist);
            var palmJoint = currentHand.GetJoint(XRHandJointID.Palm);
            var indexTipJoint = currentHand.GetJoint(XRHandJointID.IndexTip);
            var thumbTipJoint = currentHand.GetJoint(XRHandJointID.ThumbTip);
            Assert.That(wristJoint.TryGetPose(out var wristPose), Is.True);
            Assert.That(palmJoint.TryGetPose(out var palmPose), Is.True);
            Assert.That(indexTipJoint.TryGetPose(out var indexTipPose), Is.True);
            Assert.That(thumbTipJoint.TryGetPose(out var thumbTipPose), Is.True);

            Assert.That(currentHandDevice.graspValue.ReadValue(), Is.EqualTo(expectedData.graspValue));
            Assert.That(currentHandDevice.graspFirm.IsPressed(), Is.EqualTo(expectedData.graspFirmState));
            Assert.That(currentHandDevice.graspReady.IsPressed(), Is.True);
            Assert.That(currentHandDevice.pinchValue.ReadValue(), Is.EqualTo(expectedData.pinchValue));
            Assert.That(currentHandDevice.pinchTouched.IsPressed(), Is.EqualTo(expectedData.pinchTouchedState));
            Assert.That(currentHandDevice.pinchReady.IsPressed(), Is.True);
            Assert.That(currentHandDevice.aimActivateValue.ReadValue(), Is.EqualTo(expectedData.aimActivateValue));
            Assert.That(currentHandDevice.aimActivated.IsPressed(), Is.EqualTo(expectedData.aimActivatedState));
            Assert.That(currentHandDevice.aimActivateReady.IsPressed(), Is.True);

            Assert.That(currentHandDevice.devicePosition.ReadValue(), Is.EqualTo(wristPose.position));
            Assert.That(currentHandDevice.deviceRotation.ReadValue(), Is.EqualTo(wristPose.rotation));
            Assert.That(currentHandDevice.wristPosition.ReadValue(), Is.EqualTo(wristPose.position));
            Assert.That(currentHandDevice.wristRotation.ReadValue(), Is.EqualTo(wristPose.rotation));
            Assert.That(currentHandDevice.gripPosition.ReadValue(), Is.EqualTo(palmPose.position));
            Assert.That(currentHandDevice.gripRotation.ReadValue(), Is.EqualTo(palmPose.rotation));
            Assert.That(currentHandDevice.pokePosition.ReadValue(), Is.EqualTo(indexTipPose.position));
            Assert.That(currentHandDevice.pokeRotation.ReadValue(), Is.EqualTo(indexTipPose.rotation));
            Assert.That(currentHandDevice.pinchPosition.ReadValue(), Is.EqualTo(thumbTipPose.position));
            Assert.That(currentHandDevice.pinchRotation.ReadValue(), Is.EqualTo(thumbTipPose.rotation));
            Assert.That(currentHandDevice.aimPosition.ReadValue(), Is.EqualTo(expectedData.aimPose.position));
            Assert.That(currentHandDevice.aimRotation.ReadValue(), Is.EqualTo(expectedData.aimPose.rotation));
        }
        finally
        {
            subsystem.Destroy();
            if (currentHandDevice != null)
                InputSystem.RemoveDevice(currentHandDevice);

            XRHandDevice.leftHand = null;
            XRHandDevice.rightHand = null;
        }
#else
        yield return null;
#endif
    }

    [UnityTest]
    public IEnumerator TrackingLossForwardsGestureValuesXRHandDevice(
        [ValueSource(typeof(TestHandUtils), nameof(TestHandUtils.handednessOptions))] Handedness handedness,
        [Values(XRHandDevicePoseSource.LegacyJointRecognition, XRHandDevicePoseSource.CommonGestures)] XRHandDevicePoseSource poseSource)
    {
#if ENABLE_INPUT_SYSTEM
        Assume.That(handedness, Is.Not.EqualTo(Handedness.Invalid));
        Assume.That(XRHandDevice.leftHand, Is.Null);
        Assume.That(XRHandDevice.rightHand, Is.Null);

        var subsystem = TestHandUtils.CreateTestSubsystem();
        XRHandDevice currentHandDevice = null;

        try
        {
            subsystem.UpdateHandsConfiguration(new XRHandSubsystemConfiguration { xrHandDevicePoseSource = poseSource });
            subsystem.Start();

            var provider = (TestHandProvider)subsystem.GetProvider();
            provider.commonGestureBehavior = TestHandProvider.CommonGestureBehavior.Extended;

            if (handedness == Handedness.Left)
                XRHandDevice.leftHand = XRHandDevice.Create(subsystem, Handedness.Left, XRHandSubsystem.UpdateSuccessFlags.None, XRHandSubsystem.UpdateType.Dynamic);
            else
                XRHandDevice.rightHand = XRHandDevice.Create(subsystem, Handedness.Right, XRHandSubsystem.UpdateSuccessFlags.None, XRHandSubsystem.UpdateType.Dynamic);

            currentHandDevice = handedness == Handedness.Left ? XRHandDevice.leftHand : XRHandDevice.rightHand;
            Assert.That(currentHandDevice, Is.Not.Null);

            Assert.That(subsystem.TryUpdateHands(XRHandSubsystem.UpdateType.Dynamic), Is.EqualTo(XRHandSubsystem.UpdateSuccessFlags.All));
            InputSystem.Update();
            yield return null;

            var expectedData = TestCommonGestureData.GetCommonGestureData(handedness);
            Assert.That(expectedData.graspValue, Is.Not.EqualTo(0f));
            Assert.That(expectedData.pinchValue, Is.Not.EqualTo(0f));
            Assert.That(expectedData.aimActivateValue, Is.Not.EqualTo(0f));
            Assert.That(currentHandDevice.graspValue.ReadValue(), Is.EqualTo(expectedData.graspValue));
            Assert.That(currentHandDevice.pinchValue.ReadValue(), Is.EqualTo(expectedData.pinchValue));
            Assert.That(currentHandDevice.aimActivateValue.ReadValue(), Is.EqualTo(expectedData.aimActivateValue));
            Assert.That(currentHandDevice.graspReady.IsPressed(), Is.True);
            Assert.That(currentHandDevice.pinchReady.IsPressed(), Is.True);
            Assert.That(currentHandDevice.aimActivateReady.IsPressed(), Is.True);

            if (handedness == Handedness.Left)
                provider.leftHandIsTracked = false;
            else
                provider.rightHandIsTracked = false;

            Assert.That(subsystem.TryUpdateHands(XRHandSubsystem.UpdateType.Dynamic), Is.Not.EqualTo(XRHandSubsystem.UpdateSuccessFlags.All));
            InputSystem.Update();
            yield return null;

            Assert.That(currentHandDevice.isTracked.IsPressed(), Is.False);
            Assert.That(currentHandDevice.graspValue.ReadValue(), Is.EqualTo(expectedData.graspValue));
            Assert.That(currentHandDevice.pinchValue.ReadValue(), Is.EqualTo(expectedData.pinchValue));
            Assert.That(currentHandDevice.aimActivateValue.ReadValue(), Is.EqualTo(expectedData.aimActivateValue));
            Assert.That(currentHandDevice.graspReady.IsPressed(), Is.True);
            Assert.That(currentHandDevice.pinchReady.IsPressed(), Is.True);
            Assert.That(currentHandDevice.aimActivateReady.IsPressed(), Is.True);

            provider.commonGestureBehavior = TestHandProvider.CommonGestureBehavior.CorePosesOnly;
            Assert.That(subsystem.TryUpdateHands(XRHandSubsystem.UpdateType.Dynamic), Is.Not.EqualTo(XRHandSubsystem.UpdateSuccessFlags.All));
            InputSystem.Update();
            yield return null;

            Assert.That(currentHandDevice.graspValue.ReadValue(), Is.EqualTo(0f));
            Assert.That(currentHandDevice.graspFirm.IsPressed(), Is.False);
            Assert.That(currentHandDevice.graspReady.IsPressed(), Is.False);
            Assert.That(currentHandDevice.pinchValue.ReadValue(), Is.EqualTo(0f));
            Assert.That(currentHandDevice.pinchTouched.IsPressed(), Is.False);
            Assert.That(currentHandDevice.pinchReady.IsPressed(), Is.False);
            Assert.That(currentHandDevice.aimActivateValue.ReadValue(), Is.EqualTo(0f));
            Assert.That(currentHandDevice.aimActivated.IsPressed(), Is.False);
            Assert.That(currentHandDevice.aimActivateReady.IsPressed(), Is.False);
        }
        finally
        {
            subsystem.Destroy();
            if (currentHandDevice != null)
                InputSystem.RemoveDevice(currentHandDevice);

            XRHandDevice.leftHand = null;
            XRHandDevice.rightHand = null;
        }
#else
        yield return null;
#endif
    }

    [UnityTest]
    public IEnumerator ConfigurationUpdatePersistsXRHandDevice([ValueSource(typeof(TestHandUtils), nameof(TestHandUtils.handednessOptions))] Handedness handedness)
    {
#if ENABLE_INPUT_SYSTEM
        Assume.That(handedness, Is.Not.EqualTo(Handedness.Invalid));
        Assume.That(XRHandDevice.leftHand, Is.Null);
        Assume.That(XRHandDevice.rightHand, Is.Null);

        var expectedData = TestCommonGestureData.GetCommonGestureData(handedness);
        var subsystem = TestHandUtils.CreateTestSubsystem();
        var configuration = new XRHandSubsystemConfiguration
        {
            xrHandDevicePoseSource = XRHandDevicePoseSource.CommonGestures,
        };
        subsystem.UpdateHandsConfiguration(configuration);
        subsystem.Start();

        var provider = (TestHandProvider)subsystem.GetProvider();
        provider.commonGestureBehavior = TestHandProvider.CommonGestureBehavior.Extended;

        if (handedness == Handedness.Left)
            XRHandDevice.leftHand = XRHandDevice.Create(subsystem, Handedness.Left, XRHandSubsystem.UpdateSuccessFlags.None, XRHandSubsystem.UpdateType.Dynamic);
        else if (handedness == Handedness.Right)
            XRHandDevice.rightHand = XRHandDevice.Create(subsystem, Handedness.Right, XRHandSubsystem.UpdateSuccessFlags.None, XRHandSubsystem.UpdateType.Dynamic);

        XRHandDevice currentHandDevice = handedness == Handedness.Left ? XRHandDevice.leftHand : XRHandDevice.rightHand;
        Assert.That(currentHandDevice, Is.Not.Null);

        Assert.That(subsystem.TryUpdateHands(XRHandSubsystem.UpdateType.Dynamic), Is.EqualTo(XRHandSubsystem.UpdateSuccessFlags.All));
        InputSystem.Update();
        yield return null;

        XRHand currentHand = handedness == Handedness.Left ? subsystem.leftHand : subsystem.rightHand;

        var wristJoint = currentHand.GetJoint(XRHandJointID.Wrist);
        Assert.That(wristJoint.TryGetPose(out var wristPose), Is.True);

        Assert.That((InputTrackingState)currentHandDevice.pinchTrackingState.ReadValue(), Is.EqualTo(InputTrackingState.Position | InputTrackingState.Rotation));
        Assert.That(currentHandDevice.pinchIsTracked.IsPressed(), Is.EqualTo(expectedData.pinchPoseIsTracked));
        Assert.That(currentHandDevice.pinchPosition.ReadValue(), Is.EqualTo(expectedData.pinchPose.position));
        Assert.That(currentHandDevice.pinchRotation.ReadValue(), Is.EqualTo(expectedData.pinchPose.rotation));
        Assert.That(currentHandDevice.pinchValue.ReadValue(), Is.EqualTo(expectedData.pinchValue));
        Assert.That(currentHandDevice.pinchTouched.IsPressed(), Is.EqualTo(expectedData.pinchTouchedState));
        Assert.That(currentHandDevice.pinchReady.IsPressed(), Is.True);

        Assert.That((InputTrackingState)currentHandDevice.aimTrackingState.ReadValue(), Is.EqualTo(InputTrackingState.Position | InputTrackingState.Rotation));
        Assert.That(currentHandDevice.aimIsTracked.IsPressed(), Is.EqualTo(expectedData.aimPoseIsTracked));
        Assert.That(currentHandDevice.aimPosition.ReadValue(), Is.EqualTo(expectedData.aimPose.position));
        Assert.That(currentHandDevice.aimRotation.ReadValue(), Is.EqualTo(expectedData.aimPose.rotation));
        Assert.That(currentHandDevice.aimActivateValue.ReadValue(), Is.EqualTo(expectedData.aimActivateValue));
        Assert.That(currentHandDevice.aimActivated.IsPressed(), Is.EqualTo(expectedData.aimActivatedState));
        Assert.That(currentHandDevice.aimActivateReady.IsPressed(), Is.True);

        Assert.That((InputTrackingState)currentHandDevice.gripTrackingState.ReadValue(), Is.EqualTo(InputTrackingState.Position | InputTrackingState.Rotation));
        Assert.That(currentHandDevice.gripIsTracked.IsPressed(), Is.EqualTo(expectedData.gripPoseIsTracked));
        Assert.That(currentHandDevice.gripPosition.ReadValue(), Is.EqualTo(expectedData.gripPose.position));
        Assert.That(currentHandDevice.gripRotation.ReadValue(), Is.EqualTo(expectedData.gripPose.rotation));
        Assert.That(currentHandDevice.graspValue.ReadValue(), Is.EqualTo(expectedData.graspValue));
        Assert.That(currentHandDevice.graspFirm.IsPressed(), Is.EqualTo(expectedData.graspFirmState));
        Assert.That(currentHandDevice.graspReady.IsPressed(), Is.True);

        Assert.That((InputTrackingState)currentHandDevice.pokeTrackingState.ReadValue(), Is.EqualTo(InputTrackingState.Position | InputTrackingState.Rotation));
        Assert.That(currentHandDevice.pokeIsTracked.IsPressed(), Is.EqualTo(expectedData.pokePoseIsTracked));
        Assert.That(currentHandDevice.pokePosition.ReadValue(), Is.EqualTo(expectedData.pokePose.position));
        Assert.That(currentHandDevice.pokeRotation.ReadValue(), Is.EqualTo(expectedData.pokePose.rotation));

        Assert.That((InputTrackingState)currentHandDevice.wristTrackingState.ReadValue(), Is.EqualTo(InputTrackingState.Position | InputTrackingState.Rotation));
        Assert.That(currentHandDevice.wristIsTracked.IsPressed(), Is.EqualTo((wristJoint.trackingState & XRHandJointTrackingState.HighFidelityPose) != 0));
        Assert.That(currentHandDevice.wristPosition.ReadValue(), Is.EqualTo(wristPose.position));
        Assert.That(currentHandDevice.wristRotation.ReadValue(), Is.EqualTo(wristPose.rotation));

        Assert.That((InputTrackingState)currentHandDevice.trackingState.ReadValue(), Is.EqualTo(InputTrackingState.Position | InputTrackingState.Rotation));
        Assert.That(currentHandDevice.isTracked.IsPressed(), Is.EqualTo(expectedData.gripPoseIsTracked));
        Assert.That(currentHandDevice.devicePosition.ReadValue(), Is.EqualTo(expectedData.gripPose.position));
        Assert.That(currentHandDevice.deviceRotation.ReadValue(), Is.EqualTo(expectedData.gripPose.rotation));

        // Change configuration to legacy
        configuration.xrHandDevicePoseSource = XRHandDevicePoseSource.LegacyJointRecognition;
        subsystem.UpdateHandsConfiguration(configuration);

        Assert.That(subsystem.TryUpdateHands(XRHandSubsystem.UpdateType.Dynamic), Is.EqualTo(XRHandSubsystem.UpdateSuccessFlags.All));
        InputSystem.Update();
        yield return null;

        Assert.That(currentHandDevice.pinchValue.ReadValue(), Is.EqualTo(expectedData.pinchValue));
        Assert.That(currentHandDevice.pinchTouched.IsPressed(), Is.EqualTo(expectedData.pinchTouchedState));
        Assert.That(currentHandDevice.pinchReady.IsPressed(), Is.True);

        Assert.That(currentHandDevice.aimActivateValue.ReadValue(), Is.EqualTo(expectedData.aimActivateValue));
        Assert.That(currentHandDevice.aimActivated.IsPressed(), Is.EqualTo(expectedData.aimActivatedState));
        Assert.That(currentHandDevice.aimActivateReady.IsPressed(), Is.True);

        Assert.That(currentHandDevice.graspValue.ReadValue(), Is.EqualTo(expectedData.graspValue));
        Assert.That(currentHandDevice.graspFirm.IsPressed(), Is.EqualTo(expectedData.graspFirmState));
        Assert.That(currentHandDevice.graspReady.IsPressed(), Is.True);

        // Legacy mode must actively rewrite the gesture values, not leave stale ones
        provider.commonGestureBehavior = TestHandProvider.CommonGestureBehavior.CorePosesOnly;

        Assert.That(subsystem.TryUpdateHands(XRHandSubsystem.UpdateType.Dynamic), Is.EqualTo(XRHandSubsystem.UpdateSuccessFlags.All));
        InputSystem.Update();
        yield return null;

        Assert.That(currentHandDevice.pinchValue.ReadValue(), Is.EqualTo(0f));
        Assert.That(currentHandDevice.pinchTouched.IsPressed(), Is.False);
        Assert.That(currentHandDevice.pinchReady.IsPressed(), Is.False);

        Assert.That(currentHandDevice.aimActivateValue.ReadValue(), Is.EqualTo(0f));
        Assert.That(currentHandDevice.aimActivated.IsPressed(), Is.False);
        Assert.That(currentHandDevice.aimActivateReady.IsPressed(), Is.False);

        Assert.That(currentHandDevice.graspValue.ReadValue(), Is.EqualTo(0f));
        Assert.That(currentHandDevice.graspFirm.IsPressed(), Is.False);
        Assert.That(currentHandDevice.graspReady.IsPressed(), Is.False);

        subsystem.Destroy();
        InputSystem.RemoveDevice(currentHandDevice);
        XRHandDevice.leftHand = null;
        XRHandDevice.rightHand = null;
#else
        yield return null;
#endif
    }

    [UnityTest]
    public IEnumerator ConfigurationUpdateWorksWithTrackingStateAction([ValueSource(typeof(TestHandUtils), nameof(TestHandUtils.handednessOptions))] Handedness handedness)
    {
#if ENABLE_INPUT_SYSTEM
        Assume.That(handedness, Is.Not.EqualTo(Handedness.Invalid));
        Assume.That(XRHandDevice.leftHand, Is.Null);
        Assume.That(XRHandDevice.rightHand, Is.Null);

        var deviceUsageString = handedness == Handedness.Left ? "{LeftHand}" : "{RightHand}";
        var inputAction = new InputAction("Tracking State", InputActionType.Value, $"<XRHandDevice>{deviceUsageString}/trackingState");
        inputAction.Enable();

        var subsystem = TestHandUtils.CreateTestSubsystem();
        var configuration = new XRHandSubsystemConfiguration
        {
            xrHandDevicePoseSource = XRHandDevicePoseSource.LegacyJointRecognition,
        };

        subsystem.UpdateHandsConfiguration(configuration);
        subsystem.Start();

        var provider = (TestHandProvider)subsystem.GetProvider();
        provider.commonGestureBehavior = TestHandProvider.CommonGestureBehavior.Extended;

        if (handedness == Handedness.Left)
            XRHandDevice.leftHand = XRHandDevice.Create(subsystem, Handedness.Left, XRHandSubsystem.UpdateSuccessFlags.None, XRHandSubsystem.UpdateType.Dynamic);
        else if (handedness == Handedness.Right)
            XRHandDevice.rightHand = XRHandDevice.Create(subsystem, Handedness.Right, XRHandSubsystem.UpdateSuccessFlags.None, XRHandSubsystem.UpdateType.Dynamic);

        XRHandDevice currentHandDevice = handedness == Handedness.Left ? XRHandDevice.leftHand : XRHandDevice.rightHand;
        Assert.That(currentHandDevice, Is.Not.Null);

        // It takes at least one Input System update for the rotations to change from default to identity
        InputSystem.Update();
        yield return null;

        // Assert tracking states are default and poses are identity before subsystem update
        Assert.That((InputTrackingState)currentHandDevice.gripTrackingState.ReadValue(), Is.EqualTo(InputTrackingState.None));
        Assert.That(currentHandDevice.gripIsTracked.IsPressed(), Is.False);
        Assert.That(currentHandDevice.gripPosition.ReadValue(), Is.EqualTo(Vector3.zero));
        Assert.That(currentHandDevice.gripRotation.ReadValue(), Is.EqualTo(Quaternion.identity));
        Assert.That((InputTrackingState)inputAction.ReadValue<int>(), Is.EqualTo(InputTrackingState.None));

        Assert.That(subsystem.TryUpdateHands(XRHandSubsystem.UpdateType.Dynamic), Is.EqualTo(XRHandSubsystem.UpdateSuccessFlags.All));
        InputSystem.Update();
        yield return null;

        XRHand currentHand = handedness == Handedness.Left ? subsystem.leftHand : subsystem.rightHand;

        var palmJoint = currentHand.GetJoint(XRHandJointID.Palm);
        Assert.That(palmJoint.TryGetPose(out var palmPose), Is.True);

        Assert.That((InputTrackingState)currentHandDevice.gripTrackingState.ReadValue(), Is.EqualTo(InputTrackingState.Position | InputTrackingState.Rotation));
        Assert.That(currentHandDevice.gripIsTracked.IsPressed(), Is.EqualTo((palmJoint.trackingState & XRHandJointTrackingState.HighFidelityPose) != 0));
        Assert.That(currentHandDevice.gripPosition.ReadValue(), Is.EqualTo(palmPose.position));
        Assert.That(currentHandDevice.gripRotation.ReadValue(), Is.EqualTo(palmPose.rotation));
        Assert.That((InputTrackingState)inputAction.ReadValue<int>(), Is.EqualTo(InputTrackingState.Position | InputTrackingState.Rotation));

        // Change configuration from legacy to common gestures
        configuration.xrHandDevicePoseSource = XRHandDevicePoseSource.CommonGestures;
        subsystem.UpdateHandsConfiguration(configuration);

        Assert.That(subsystem.TryUpdateHands(XRHandSubsystem.UpdateType.Dynamic), Is.EqualTo(XRHandSubsystem.UpdateSuccessFlags.All));
        InputSystem.Update();
        yield return null;

        var expectedData = TestCommonGestureData.GetCommonGestureData(handedness);

        Assert.That((InputTrackingState)currentHandDevice.gripTrackingState.ReadValue(), Is.EqualTo(InputTrackingState.Position | InputTrackingState.Rotation));
        Assert.That(currentHandDevice.gripIsTracked.IsPressed(), Is.EqualTo(expectedData.gripPoseIsTracked));
        Assert.That(currentHandDevice.gripPosition.ReadValue(), Is.EqualTo(expectedData.gripPose.position));
        Assert.That(currentHandDevice.gripRotation.ReadValue(), Is.EqualTo(expectedData.gripPose.rotation));
        Assert.That((InputTrackingState)inputAction.ReadValue<int>(), Is.EqualTo(InputTrackingState.Position | InputTrackingState.Rotation));

        inputAction.Disable();
        inputAction.Dispose();

        subsystem.Destroy();
        InputSystem.RemoveDevice(currentHandDevice);
        XRHandDevice.leftHand = null;
        XRHandDevice.rightHand = null;
#else
        yield return null;
#endif
    }

    [Test]
    public void TestDefaultConfiguration()
    {
        var subsystem = TestHandUtils.CreateTestSubsystem();
        Assert.That(subsystem.handSubsystemConfiguration.xrHandDevicePoseSource, Is.EqualTo(XRHandDevicePoseSource.LegacyJointRecognition));
    }

    [UnityTest]
    public IEnumerator SubsystemUpdaterWorks()
    {
        var subsystem = TestHandUtils.CreateTestSubsystem();
        var updater = new XRHandProviderUtility.SubsystemUpdater(subsystem);
        try
        {
            bool updated = false;
            void OnUpdatedHands(XRHandSubsystem xrHandSubsystem, XRHandSubsystem.UpdateSuccessFlags successFlags, XRHandSubsystem.UpdateType updateType) => updated = true;
            subsystem.updatedHands += OnUpdatedHands;

            subsystem.Start();
            updater.Start();

            yield return null;
            Assert.IsTrue(updated);
        }
        finally
        {
            updater.Stop();
            updater.Destroy();
            subsystem.Destroy();
        }
    }

    [UnityTest]
    public IEnumerator HandTrackingEventCallbacks()
    {
        var subsystem = TestHandUtils.CreateTestSubsystem();
        var updater = new XRHandProviderUtility.SubsystemUpdater(subsystem);
        var provider = (TestHandProvider)subsystem.GetProvider();
        var go = new GameObject("TestHandTrackingEvents");

        try
        {
            subsystem.Start();
            updater.Start();
            yield return null;

            var rightHandTrackingEvents = go.AddComponent<XRHandTrackingEvents>();
            rightHandTrackingEvents.handedness = Handedness.Right;
            rightHandTrackingEvents.updateType = XRHandTrackingEvents.UpdateTypes.Dynamic;
            bool jointsUpdated = false, poseUpdated = false, trackingAcquired = false, trackingLost = false, trackingStateChanged = false;
            var jointsUpdateCallbackCount = 0;

            rightHandTrackingEvents.trackingAcquired.AddListener(() => trackingAcquired = true);
            rightHandTrackingEvents.trackingLost.AddListener(() => trackingLost = true);
            rightHandTrackingEvents.trackingChanged.AddListener(_ => trackingStateChanged = true);
            rightHandTrackingEvents.jointsUpdated.AddListener(_ =>
            {
                jointsUpdateCallbackCount++;
                jointsUpdated = true;
            });

            rightHandTrackingEvents.poseUpdated.AddListener(_ =>
            {
                poseUpdated = true;
            });

            rightHandTrackingEvents.SetSubsystem(subsystem);
            yield return null;

            // First acquire and first update
            Assert.AreEqual(1, jointsUpdateCallbackCount);
            Assert.IsTrue(rightHandTrackingEvents.handIsTracked);
            Assert.IsTrue(trackingAcquired);
            Assert.IsFalse(trackingLost);
            Assert.IsTrue(trackingStateChanged);
            Assert.IsTrue(jointsUpdated);
            Assert.IsTrue(poseUpdated);

            trackingStateChanged = false;
            yield return null;

            // Second update, no change to tracking state
            Assert.AreEqual(2, jointsUpdateCallbackCount);
            Assert.IsTrue(rightHandTrackingEvents.handIsTracked);
            Assert.IsFalse(trackingStateChanged);

            jointsUpdated = poseUpdated = trackingAcquired = trackingLost = trackingStateChanged = false;

            provider.rightHandIsTracked = false;

            yield return null;

            // Tracking changed (lost) no joints updated
            Assert.AreEqual(2, jointsUpdateCallbackCount);
            Assert.IsFalse(rightHandTrackingEvents.handIsTracked);
            Assert.IsTrue(trackingLost);
            Assert.IsTrue(trackingStateChanged);
            Assert.IsFalse(trackingAcquired);
            Assert.IsFalse(jointsUpdated);
            Assert.IsFalse(poseUpdated);

            jointsUpdated = poseUpdated = trackingAcquired = trackingLost = trackingStateChanged = false;
            provider.rightHandIsTracked = true;
            yield return null;

            // Tracking changed (acquired) and updated again
            Assert.AreEqual(3, jointsUpdateCallbackCount);
            Assert.IsTrue(rightHandTrackingEvents.handIsTracked);
            Assert.IsTrue(trackingAcquired);
            Assert.IsFalse(trackingLost);
            Assert.IsTrue(trackingStateChanged);
            Assert.IsTrue(jointsUpdated);
            Assert.IsTrue(poseUpdated);

            // Stopping tracking on the left hand does not affect the right hand
            jointsUpdated = poseUpdated = trackingAcquired = trackingLost = trackingStateChanged = false;
            provider.leftHandIsTracked = false;
            yield return null;

            Assert.AreEqual(4, jointsUpdateCallbackCount);
            Assert.IsTrue(rightHandTrackingEvents.handIsTracked);
            Assert.IsFalse(trackingAcquired);
            Assert.IsFalse(trackingLost);
            Assert.IsFalse(trackingStateChanged);
            Assert.IsTrue(jointsUpdated);
            Assert.IsTrue(poseUpdated);
        }
        finally
        {
            Object.DestroyImmediate(go);
            updater.Stop();
            updater.Destroy();
            subsystem.Destroy();
        }
    }

    [UnityTest]
    public IEnumerator HandTrackingPoseStatusUpdates()
    {
        var subsystem = TestHandUtils.CreateTestSubsystem();
        var updater = new XRHandProviderUtility.SubsystemUpdater(subsystem);
        var provider = (TestHandProvider)subsystem.GetProvider();

        int[] fingerTipIndices =
        {
            XRHandJointID.ThumbTip.ToIndex(),
            XRHandJointID.IndexTip.ToIndex(),
            XRHandJointID.MiddleTip.ToIndex(),
            XRHandJointID.RingTip.ToIndex(),
            XRHandJointID.LittleTip.ToIndex()
        };

        XRHandJointTrackingState[] expectedLeftHandJointsTrackingStates = new XRHandJointTrackingState[XRHandJointID.EndMarker.ToIndex()];
        XRHandJointTrackingState[] expectedRightHandJointsTrackingStates = new XRHandJointTrackingState[XRHandJointID.EndMarker.ToIndex()];

        System.Array.Fill(expectedLeftHandJointsTrackingStates, XRHandJointTrackingState.Pose | XRHandJointTrackingState.HighFidelityPose);
        System.Array.Fill(expectedRightHandJointsTrackingStates, XRHandJointTrackingState.Pose | XRHandJointTrackingState.HighFidelityPose);

        bool leftHandJointsUpdatedThisFrame = false;
        XRHandJointTrackingState[] actualLeftHandJointsTrackingStates = new XRHandJointTrackingState[XRHandJointID.EndMarker.ToIndex()];

        bool rightHandJointsUpdatedThisFrame = false;
        XRHandJointTrackingState[] actualRightHandJointsTrackingStates = new XRHandJointTrackingState[XRHandJointID.EndMarker.ToIndex()];

        void OnUpdatedHands(
            XRHandSubsystem xrHandSubsystem,
            XRHandSubsystem.UpdateSuccessFlags successFlags,
            XRHandSubsystem.UpdateType updateType)
        {
            if (updateType != XRHandSubsystem.UpdateType.Dynamic)
                return;

            leftHandJointsUpdatedThisFrame = successFlags.HasFlag(XRHandSubsystem.UpdateSuccessFlags.LeftHandRootPose)
                && successFlags.HasFlag(XRHandSubsystem.UpdateSuccessFlags.LeftHandJoints);
            rightHandJointsUpdatedThisFrame = successFlags.HasFlag(XRHandSubsystem.UpdateSuccessFlags.RightHandRootPose)
                && successFlags.HasFlag(XRHandSubsystem.UpdateSuccessFlags.RightHandJoints);

            for (int jointIndex = XRHandJointID.BeginMarker.ToIndex();
                 jointIndex < XRHandJointID.EndMarker.ToIndex();
                 ++jointIndex)
            {
                if (leftHandJointsUpdatedThisFrame)
                {
                    actualLeftHandJointsTrackingStates[jointIndex] =
                        xrHandSubsystem.leftHand.GetJoint(XRHandJointIDUtility.FromIndex(jointIndex)).trackingState;
                }

                if (rightHandJointsUpdatedThisFrame)
                {
                    actualRightHandJointsTrackingStates[jointIndex] =
                        xrHandSubsystem.rightHand.GetJoint(XRHandJointIDUtility.FromIndex(jointIndex)).trackingState;
                }
            }
        }

        subsystem.updatedHands += OnUpdatedHands;

        try
        {
            subsystem.Start();
            updater.Start();
            yield return null;

            Assert.IsTrue(leftHandJointsUpdatedThisFrame);
            Assert.IsTrue(rightHandJointsUpdatedThisFrame);
            Assert.IsTrue(expectedLeftHandJointsTrackingStates.SequenceEqual(actualLeftHandJointsTrackingStates));
            Assert.IsTrue(expectedRightHandJointsTrackingStates.SequenceEqual(actualRightHandJointsTrackingStates));


            // Mark some of the joints as having low-fidelity poses, as if they are occluded. Only mark the left hand.
            foreach (var fingerTipIndex in fingerTipIndices)
            {
                expectedLeftHandJointsTrackingStates[fingerTipIndex] = XRHandJointTrackingState.Pose;
            }
            expectedLeftHandJointsTrackingStates.CopyTo(provider.leftHandJointsTrackingStates, 0);

            yield return null;

            Assert.IsTrue(leftHandJointsUpdatedThisFrame);
            Assert.IsTrue(rightHandJointsUpdatedThisFrame);
            Assert.IsTrue(expectedLeftHandJointsTrackingStates.SequenceEqual(actualLeftHandJointsTrackingStates));
            Assert.IsTrue(expectedRightHandJointsTrackingStates.SequenceEqual(actualRightHandJointsTrackingStates));

            // Now mark the finger tips of the right hand as occluded.
            foreach (var fingerTipIndex in fingerTipIndices)
            {
                expectedRightHandJointsTrackingStates[fingerTipIndex] = XRHandJointTrackingState.Pose;
            }
            expectedRightHandJointsTrackingStates.CopyTo(provider.rightHandJointsTrackingStates, 0);

            yield return null;

            Assert.IsTrue(leftHandJointsUpdatedThisFrame);
            Assert.IsTrue(rightHandJointsUpdatedThisFrame);
            Assert.IsTrue(expectedLeftHandJointsTrackingStates.SequenceEqual(actualLeftHandJointsTrackingStates));
            Assert.IsTrue(expectedRightHandJointsTrackingStates.SequenceEqual(actualRightHandJointsTrackingStates));

            // Unocclude the left hand.
            foreach (var fingerTipIndex in fingerTipIndices)
            {
                expectedLeftHandJointsTrackingStates[fingerTipIndex] = XRHandJointTrackingState.Pose | XRHandJointTrackingState.HighFidelityPose;
            }
            expectedLeftHandJointsTrackingStates.CopyTo(provider.leftHandJointsTrackingStates, 0);

            yield return null;

            Assert.IsTrue(leftHandJointsUpdatedThisFrame);
            Assert.IsTrue(rightHandJointsUpdatedThisFrame);
            Assert.IsTrue(expectedLeftHandJointsTrackingStates.SequenceEqual(actualLeftHandJointsTrackingStates));
            Assert.IsTrue(expectedRightHandJointsTrackingStates.SequenceEqual(actualRightHandJointsTrackingStates));

            // ...and now the right hand.
            foreach (var fingerTipIndex in fingerTipIndices)
            {
                expectedRightHandJointsTrackingStates[fingerTipIndex] = XRHandJointTrackingState.Pose | XRHandJointTrackingState.HighFidelityPose;
            }
            expectedRightHandJointsTrackingStates.CopyTo(provider.rightHandJointsTrackingStates, 0);

            yield return null;

            Assert.IsTrue(leftHandJointsUpdatedThisFrame);
            Assert.IsTrue(rightHandJointsUpdatedThisFrame);
            Assert.IsTrue(expectedLeftHandJointsTrackingStates.SequenceEqual(actualLeftHandJointsTrackingStates));
            Assert.IsTrue(expectedRightHandJointsTrackingStates.SequenceEqual(actualRightHandJointsTrackingStates));
        }
        finally
        {
            updater.Stop();
            updater.Destroy();
            subsystem.Destroy();
        }
    }

    [UnityTest]
    public IEnumerator CommonGesturesProviderNoSupport()
    {
        var expectedDescriptorCinfo = new XRHandSubsystemDescriptor.Cinfo
        {
            id = "Test-Hands-NoGestureSupport",
            providerType = typeof(TestHandProvider),
            supportsAimPose = false,
            supportsAimActivateValue = false,
            supportsGripPose = false,
            supportsGraspValue = false,
            supportsPinchPose = false,
            supportsPinchValue = false,
            supportsPokePose = false
        };

        void CheckUnsupportedCommonGestureGetters(XRHandSubsystem subsystem, Handedness handedness)
        {
            var commonGestures =
                handedness == Handedness.Left ? subsystem.leftHandCommonGestures : subsystem.rightHandCommonGestures;

            Assert.That(TestHandUtils.InvokeTryGetFunc<Pose>(commonGestures.TryGetAimPose), Is.EqualTo((false, Pose.identity)));
            Assert.That(TestHandUtils.InvokeTryGetFunc<Pose>(commonGestures.TryGetPokePose), Is.EqualTo((false, Pose.identity)));
            Assert.That(TestHandUtils.InvokeTryGetFunc<Pose>(commonGestures.TryGetPinchPose), Is.EqualTo((false, Pose.identity)));
            Assert.That(TestHandUtils.InvokeTryGetFunc<Pose>(commonGestures.TryGetGripPose), Is.EqualTo((false, Pose.identity)));

            Assert.That(TestHandUtils.InvokeTryGetFunc<float>(commonGestures.TryGetGraspValue), Is.EqualTo((false, 0.0f)));
            Assert.That(TestHandUtils.InvokeTryGetFunc<bool>(commonGestures.TryGetGraspFirmState), Is.EqualTo((false, false)));
            Assert.That(TestHandUtils.InvokeTryGetFunc<float>(commonGestures.TryGetAimActivateValue), Is.EqualTo((false, 0.0f)));
            Assert.That(TestHandUtils.InvokeTryGetFunc<bool>(commonGestures.TryGetAimActivatedState), Is.EqualTo((false, false)));
            Assert.That(TestHandUtils.InvokeTryGetFunc<float>(commonGestures.TryGetPinchValue), Is.EqualTo((false, 0.0f)));
            Assert.That(TestHandUtils.InvokeTryGetFunc<bool>(commonGestures.TryGetPinchTouchedState), Is.EqualTo((false, false)));
        }

        void CheckUnsupportedCommonGestures(XRHandSubsystem subsystem, bool checkGestures)
        {
            TestHandUtils.AssertSubsystemGestureSupport(expectedDescriptorCinfo, subsystem.subsystemDescriptor);
            if (checkGestures)
            {
                CheckUnsupportedCommonGestureGetters(subsystem, Handedness.Left);
                CheckUnsupportedCommonGestureGetters(subsystem, Handedness.Right);
            }
        }

        void OnUpdatedHands(
            XRHandSubsystem subsystem,
            XRHandSubsystem.UpdateSuccessFlags successFlags,
            XRHandSubsystem.UpdateType updateType)
        {
            if (updateType != XRHandSubsystem.UpdateType.Dynamic)
                return;
        }

        var subsystem = TestHandUtils.CreateTestSubsystem(expectedDescriptorCinfo);
        var updater = new XRHandProviderUtility.SubsystemUpdater(subsystem);

        subsystem.updatedHands += OnUpdatedHands;

        CheckUnsupportedCommonGestures(subsystem, false);

        try
        {
            subsystem.Start();
            updater.Start();
            yield return null;

            CheckUnsupportedCommonGestures(subsystem, true);
        }
        finally
        {
            updater.Stop();
            updater.Destroy();
            subsystem.Destroy();
        }
    }

    [UnityTest]
    public IEnumerator CommonGesturesFullySupported()
    {
        var expectedHandsDescriptorCinfo = new XRHandSubsystemDescriptor.Cinfo
        {
            id = "Test-Hands-FullGestureSupport",
            providerType = typeof(TestHandProvider),
            supportsAimPose = true,
            supportsAimActivateValue = true,
            supportsGripPose = true,
            supportsGraspValue = true,
            supportsPinchPose = true,
            supportsPinchValue = true,
            supportsPokePose = true
        };

        void CheckCommonGestureGetters(XRHandSubsystem subsystem, Handedness handedness)
        {
            var commonGestures =
                handedness == Handedness.Left ? subsystem.leftHandCommonGestures : subsystem.rightHandCommonGestures;

            var expectedGestures = TestCommonGestureData.GetCommonGestureData(handedness);

            Assert.That(TestHandUtils.InvokeTryGetFunc<Pose>(commonGestures.TryGetAimPose), Is.EqualTo((true, expectedGestures.aimPose)));
            Assert.That(TestHandUtils.InvokeTryGetFunc<Pose>(commonGestures.TryGetPokePose), Is.EqualTo((true, expectedGestures.pokePose)));
            Assert.That(TestHandUtils.InvokeTryGetFunc<Pose>(commonGestures.TryGetPinchPose), Is.EqualTo((true, expectedGestures.pinchPose)));
            Assert.That(TestHandUtils.InvokeTryGetFunc<Pose>(commonGestures.TryGetGripPose), Is.EqualTo((true, expectedGestures.gripPose)));

            Assert.That(TestHandUtils.InvokeTryGetFunc<float>(commonGestures.TryGetGraspValue), Is.EqualTo((true, expectedGestures.graspValue)));
            Assert.That(TestHandUtils.InvokeTryGetFunc<bool>(commonGestures.TryGetGraspFirmState), Is.EqualTo((true, expectedGestures.graspFirmState)));
            Assert.That(TestHandUtils.InvokeTryGetFunc<float>(commonGestures.TryGetAimActivateValue), Is.EqualTo((true, expectedGestures.aimActivateValue)));
            Assert.That(TestHandUtils.InvokeTryGetFunc<bool>(commonGestures.TryGetAimActivatedState), Is.EqualTo((true, expectedGestures.aimActivatedState)));
            Assert.That(TestHandUtils.InvokeTryGetFunc<float>(commonGestures.TryGetPinchValue), Is.EqualTo((true, expectedGestures.pinchValue)));
            Assert.That(TestHandUtils.InvokeTryGetFunc<bool>(commonGestures.TryGetPinchTouchedState), Is.EqualTo((true, expectedGestures.pinchTouchedState)));
        }

        void CheckSupportedCommonGestures(XRHandSubsystem subsystem, bool checkGestures)
        {
            TestHandUtils.AssertSubsystemGestureSupport(expectedHandsDescriptorCinfo, subsystem.subsystemDescriptor);

            if (checkGestures)
            {
                CheckCommonGestureGetters(subsystem, Handedness.Left);
                CheckCommonGestureGetters(subsystem, Handedness.Right);
            }
        }

        var subsystem = TestHandUtils.CreateTestSubsystem(expectedHandsDescriptorCinfo);
        var updater = new XRHandProviderUtility.SubsystemUpdater(subsystem);
        var provider = (TestHandProvider)subsystem.GetProvider();

        provider.commonGestureBehavior = TestHandProvider.CommonGestureBehavior.Extended;

        MockCommonGestureListener mockGestureListener = new MockCommonGestureListener();
        mockGestureListener.SubscribeToAllGestureUpdates(subsystem);

        mockGestureListener.leftHandMocks.aimPoseUpdated
            .WillBeCalled(1)
            .WithArgumentValidator(args => args.handedness == Handedness.Left)
            .Calls(args => TestHandUtils.AssertAimPoseUpdated(Handedness.Left, args));

        mockGestureListener.rightHandMocks.aimPoseUpdated
            .WillBeCalled(1)
            .WithArgumentValidator(args => args.handedness == Handedness.Right)
            .Calls(args => TestHandUtils.AssertAimPoseUpdated(Handedness.Right, args));

        mockGestureListener.leftHandMocks.aimActivateValueUpdated
            .WillBeCalled(1)
            .WithArgumentValidator(args => args.handedness == Handedness.Left)
            .Calls(args => TestHandUtils.AssertAimActivateUpdated(Handedness.Left, args));

        mockGestureListener.rightHandMocks.aimActivateValueUpdated
            .WillBeCalled(1)
            .WithArgumentValidator(args => args.handedness == Handedness.Right)
            .Calls(args => TestHandUtils.AssertAimActivateUpdated(Handedness.Right, args));

        mockGestureListener.leftHandMocks.aimActivatedStateUpdated
            .WillBeCalled(1)
            .WithArgumentValidator(args => args.handedness == Handedness.Left)
            .Calls(args => TestHandUtils.AssertAimActivatedStateUpdated(Handedness.Left, args));

        mockGestureListener.rightHandMocks.aimActivatedStateUpdated
            .WillBeCalled(1)
            .WithArgumentValidator(args => args.handedness == Handedness.Right)
            .Calls(args => TestHandUtils.AssertAimActivatedStateUpdated(Handedness.Right, args));

        mockGestureListener.leftHandMocks.gripPoseUpdated
            .WillBeCalled(1)
            .WithArgumentValidator(args => args.handedness == Handedness.Left)
            .Calls(args => TestHandUtils.AssertGripPoseUpdated(Handedness.Left, args));

        mockGestureListener.rightHandMocks.gripPoseUpdated
            .WillBeCalled(1)
            .WithArgumentValidator(args => args.handedness == Handedness.Right)
            .Calls(args => TestHandUtils.AssertGripPoseUpdated(Handedness.Right, args));

        mockGestureListener.leftHandMocks.graspValueUpdated
            .WillBeCalled(1)
            .WithArgumentValidator(args => args.handedness == Handedness.Left)
            .Calls(args => TestHandUtils.AssertGraspValueUpdated(Handedness.Left, args));

        mockGestureListener.rightHandMocks.graspValueUpdated
            .WillBeCalled(1)
            .WithArgumentValidator(args => args.handedness == Handedness.Right)
            .Calls(args => TestHandUtils.AssertGraspValueUpdated(Handedness.Right, args));

        mockGestureListener.leftHandMocks.graspFirmStateUpdated
            .WillBeCalled(1)
            .WithArgumentValidator(args => args.handedness == Handedness.Left)
            .Calls(args => TestHandUtils.AssertGraspFirmStateUpdated(Handedness.Left, args));

        mockGestureListener.rightHandMocks.graspFirmStateUpdated
            .WillBeCalled(1)
            .WithArgumentValidator(args => args.handedness == Handedness.Right)
            .Calls(args => TestHandUtils.AssertGraspFirmStateUpdated(Handedness.Right, args));

        mockGestureListener.leftHandMocks.pinchPoseUpdated
            .WillBeCalled(1)
            .WithArgumentValidator(args => args.handedness == Handedness.Left)
            .Calls(args => TestHandUtils.AssertPinchPoseUpdated(Handedness.Left, args));

        mockGestureListener.rightHandMocks.pinchPoseUpdated
            .WillBeCalled(1)
            .WithArgumentValidator(args => args.handedness == Handedness.Right)
            .Calls(args => TestHandUtils.AssertPinchPoseUpdated(Handedness.Right, args));

        mockGestureListener.leftHandMocks.pinchValueUpdated
            .WillBeCalled(1)
            .WithArgumentValidator(args => args.handedness == Handedness.Left)
            .Calls(args => TestHandUtils.AssertPinchValueUpdated(Handedness.Left, args));

        mockGestureListener.rightHandMocks.pinchValueUpdated
            .WillBeCalled(1)
            .WithArgumentValidator(args => args.handedness == Handedness.Right)
            .Calls(args => TestHandUtils.AssertPinchValueUpdated(Handedness.Right, args));

        mockGestureListener.leftHandMocks.pinchTouchedStateUpdated
            .WillBeCalled(1)
            .WithArgumentValidator(args => args.handedness == Handedness.Left)
            .Calls(args => TestHandUtils.AssertPinchTouchedStateUpdated(Handedness.Left, args));

        mockGestureListener.rightHandMocks.pinchTouchedStateUpdated
            .WillBeCalled(1)
            .WithArgumentValidator(args => args.handedness == Handedness.Right)
            .Calls(args => TestHandUtils.AssertPinchTouchedStateUpdated(Handedness.Right, args));

        mockGestureListener.leftHandMocks.pokePoseUpdated
            .WillBeCalled(1)
            .WithArgumentValidator(args => args.handedness == Handedness.Left)
            .Calls(args => TestHandUtils.AssertPokePoseUpdated(Handedness.Left, args));

        mockGestureListener.rightHandMocks.pokePoseUpdated
            .WillBeCalled(1)
            .WithArgumentValidator(args => args.handedness == Handedness.Right)
            .Calls(args => TestHandUtils.AssertPokePoseUpdated(Handedness.Right, args));

        try
        {
            subsystem.Start();
            updater.Start();
            yield return null;

            CheckSupportedCommonGestures(subsystem, true);
        }
        finally
        {
            updater.Stop();
            updater.Destroy();
            subsystem.Destroy();

            mockGestureListener.AssertAllConditions();
        }
    }

    [UnityTest]
    public IEnumerator CommonGesturesPosesOnlySupported()
    {
        var expectedHandsSubsystemCinfo = new XRHandSubsystemDescriptor.Cinfo
        {
            id = "Test-Hands-PoseOnlySupport",
            providerType = typeof(TestHandProvider),
            supportsAimPose = true,
            supportsAimActivateValue = false,
            supportsGripPose = true,
            supportsGraspValue = false,
            supportsPinchPose = true,
            supportsPinchValue = false,
            supportsPokePose = true
        };

        void CheckGestureGetters(XRHandSubsystem subsystem, Handedness handedness)
        {
            var commonGestures =
                handedness == Handedness.Left ? subsystem.leftHandCommonGestures : subsystem.rightHandCommonGestures;

            var expectedGestures = TestCommonGestureData.GetCommonGestureData(handedness);

            Assert.That(TestHandUtils.InvokeTryGetFunc<Pose>(commonGestures.TryGetAimPose), Is.EqualTo((true, expectedGestures.aimPose)));
            Assert.That(TestHandUtils.InvokeTryGetFunc<Pose>(commonGestures.TryGetPokePose), Is.EqualTo((true, expectedGestures.pokePose)));
            Assert.That(TestHandUtils.InvokeTryGetFunc<Pose>(commonGestures.TryGetPinchPose), Is.EqualTo((true, expectedGestures.pinchPose)));
            Assert.That(TestHandUtils.InvokeTryGetFunc<Pose>(commonGestures.TryGetGripPose), Is.EqualTo((true, expectedGestures.gripPose)));

            Assert.That(TestHandUtils.InvokeTryGetFunc<float>(commonGestures.TryGetGraspValue), Is.EqualTo((false, 0.0f)));
            Assert.That(TestHandUtils.InvokeTryGetFunc<bool>(commonGestures.TryGetGraspFirmState), Is.EqualTo((false, false)));
            Assert.That(TestHandUtils.InvokeTryGetFunc<float>(commonGestures.TryGetAimActivateValue), Is.EqualTo((false, 0.0f)));
            Assert.That(TestHandUtils.InvokeTryGetFunc<bool>(commonGestures.TryGetAimActivatedState), Is.EqualTo((false, false)));
            Assert.That(TestHandUtils.InvokeTryGetFunc<float>(commonGestures.TryGetPinchValue), Is.EqualTo((false, 0.0f)));
            Assert.That(TestHandUtils.InvokeTryGetFunc<bool>(commonGestures.TryGetPinchTouchedState), Is.EqualTo((false, false)));
        }

        void CheckCommonGestures(XRHandSubsystem subsystem, bool checkGestures)
        {
            TestHandUtils.AssertSubsystemGestureSupport(expectedHandsSubsystemCinfo, subsystem.subsystemDescriptor);

            if (checkGestures)
            {
                CheckGestureGetters(subsystem, Handedness.Left);
                CheckGestureGetters(subsystem, Handedness.Right);
            }
        }

        var subsystem = TestHandUtils.CreateTestSubsystem(expectedHandsSubsystemCinfo);
        var updater = new XRHandProviderUtility.SubsystemUpdater(subsystem);
        var provider = (TestHandProvider)subsystem.GetProvider();

        provider.commonGestureBehavior = TestHandProvider.CommonGestureBehavior.CorePosesOnly;

        MockCommonGestureListener mockGestureListener = new MockCommonGestureListener();
        mockGestureListener.SubscribeToAllGestureUpdates(subsystem);

        mockGestureListener.leftHandMocks.aimPoseUpdated
            .WillBeCalled(1)
            .WithArgumentValidator(args => args.handedness == Handedness.Left)
            .Calls(args => TestHandUtils.AssertAimPoseUpdated(Handedness.Left, args));

        mockGestureListener.rightHandMocks.aimPoseUpdated
            .WillBeCalled(1)
            .WithArgumentValidator(args => args.handedness == Handedness.Right)
            .Calls(args => TestHandUtils.AssertAimPoseUpdated(Handedness.Right, args));

        mockGestureListener.leftHandMocks.gripPoseUpdated
            .WillBeCalled(1)
            .WithArgumentValidator(args => args.handedness == Handedness.Left)
            .Calls(args => TestHandUtils.AssertGripPoseUpdated(Handedness.Left, args));

        mockGestureListener.rightHandMocks.gripPoseUpdated
            .WillBeCalled(1)
            .WithArgumentValidator(args => args.handedness == Handedness.Right)
            .Calls(args => TestHandUtils.AssertGripPoseUpdated(Handedness.Right, args));

        mockGestureListener.leftHandMocks.pinchPoseUpdated
            .WillBeCalled(1)
            .WithArgumentValidator(args => args.handedness == Handedness.Left)
            .Calls(args => TestHandUtils.AssertPinchPoseUpdated(Handedness.Left, args));

        mockGestureListener.rightHandMocks.pinchPoseUpdated
            .WillBeCalled(1)
            .WithArgumentValidator(args => args.handedness == Handedness.Right)
            .Calls(args => TestHandUtils.AssertPinchPoseUpdated(Handedness.Right, args));

        mockGestureListener.leftHandMocks.pokePoseUpdated
            .WillBeCalled(1)
            .WithArgumentValidator(args => args.handedness == Handedness.Left)
            .Calls(args => TestHandUtils.AssertPokePoseUpdated(Handedness.Left, args));

        mockGestureListener.rightHandMocks.pokePoseUpdated
            .WillBeCalled(1)
            .WithArgumentValidator(args => args.handedness == Handedness.Right)
            .Calls(args => TestHandUtils.AssertPokePoseUpdated(Handedness.Right, args));

        mockGestureListener.leftHandMocks.aimActivateValueUpdated.WillNotBeCalled();
        mockGestureListener.rightHandMocks.aimActivateValueUpdated.WillNotBeCalled();

        mockGestureListener.leftHandMocks.graspValueUpdated.WillNotBeCalled();
        mockGestureListener.rightHandMocks.graspValueUpdated.WillNotBeCalled();

        mockGestureListener.leftHandMocks.pinchValueUpdated.WillNotBeCalled();
        mockGestureListener.rightHandMocks.pinchValueUpdated.WillNotBeCalled();

        try
        {
            subsystem.Start();
            updater.Start();
            yield return null;

            CheckCommonGestures(subsystem, true);
        }
        finally
        {
            updater.Stop();
            updater.Destroy();
            subsystem.Destroy();

            mockGestureListener.AssertAllConditions();
        }
    }
}
