---
uid: xrhands-upgrade-guide-7-0
---
# Upgrade to XR Hands 7.0

Upgrade your project to XR Hands 7.0.

XR Hands 7.0 contains breaking changes which require action to successfully upgrade your project when you [upgrade the package](xref:um-upm-ui-update) from previous versions.

The following sections outline the changes you need to make to your project to use XR Hands 7.0.

## Hand shape assets that use a single tolerance value

XR Hands 7.0 no longer automatically upgrades hand shape assets created with version 1.4.0-pre.1, which use a single tolerance value. If you upgrade to 7.0 without upgrading these assets first, their finger shapes have upper and lower tolerances of 0. XR Hands is then unlikely to detect the hand shapes.

To upgrade these hand shape assets, do the following before you upgrade to XR Hands 7.0:

1. In your current Unity version, open your project with version 1.4 to 1.10 of the XR Hands package.
2. In the **Project** window, select each affected hand shape asset. To find affected assets, search your hand shape .asset files for a nonzero `m_Tolerance` value.
3. Upgrade your project to Unity 7000.0 or later, and then upgrade the XR Hands package to version 7.0.

When you select a hand shape asset in step 2, XR Hands sets its upper and lower tolerances to the single tolerance value and saves the asset.

If you already upgraded to 7.0, set the upper and lower tolerances again for each affected finger shape. For more information, refer to [Edit a hand shape](xref:xrhands-hand-shapes#edit-a-hand-shape).

## Obsolete APIs cause compiler errors

In XR Hands 7.0, APIs that earlier versions marked obsolete cause compiler errors instead of warnings, and the package no longer implements them. If your project's scripts use these APIs, your project doesn't compile. If code still calls an obsolete method or property setter, for example from a precompiled assembly, the call throws a `NotSupportedException`. XR Hands also no longer invokes `XRHandSubsystem.handsUpdated`, so precompiled code that subscribes to it doesn't receive updates.

To upgrade your scripts, use the replacement API for each obsolete API.

| Obsolete API | Replacement |
| :----------- | :---------- |
| `HandTracking.featureId` | [`HandTracking.featureId2`](xref:UnityEngine.XR.Hands.OpenXR.HandTracking.featureId2) |
| `MetaHandTrackingAim.AimFlags` | [`MetaAimFlags`](xref:UnityEngine.XR.Hands.MetaAimFlags) |
| `MetaAimHand.UpdateHand` overload without an `isHandRootTracked` parameter | The [`MetaAimHand.UpdateHand`](xref:UnityEngine.XR.Hands.MetaAimHand.UpdateHand*) overload with a first `isHandRootTracked` parameter |
| `XRHandProviderUtility.CreateJoint` overload without a `Handedness` parameter | The [`XRHandProviderUtility.CreateJoint`](xref:UnityEngine.XR.Hands.ProviderImplementation.XRHandProviderUtility.CreateJoint*) overload with a first `Handedness` parameter |
| `XRHandSkeletonDriver.m_HasRootTransform` | [`XRHandSkeletonDriver.hasRootTransform`](xref:UnityEngine.XR.Hands.XRHandSkeletonDriver.hasRootTransform) |
| `XRHandSubsystem.handsUpdated` | [`XRHandSubsystem.updatedHands`](xref:UnityEngine.XR.Hands.XRHandSubsystem.updatedHands) |
| `XRFingerShapeCondition.Target.tolerance` | [`XRFingerShapeCondition.Target.upperTolerance`](xref:UnityEngine.XR.Hands.Gestures.XRFingerShapeCondition.Target.upperTolerance) and [`XRFingerShapeCondition.Target.lowerTolerance`](xref:UnityEngine.XR.Hands.Gestures.XRFingerShapeCondition.Target.lowerTolerance) |

## Removed Meta Hand Tracking Aim APIs

XR Hands 7.0 removes the obsolete `MetaHandTrackingAim.leftHand`, `MetaHandTrackingAim.rightHand`, and `MetaHandTrackingAim.MetaAimHand` APIs. If your project's scripts use them, your project doesn't compile.

To upgrade your scripts, use [`MetaAimHand.left`](xref:UnityEngine.XR.Hands.MetaAimHand.left), [`MetaAimHand.right`](xref:UnityEngine.XR.Hands.MetaAimHand.right), and [`MetaAimHand`](xref:UnityEngine.XR.Hands.MetaAimHand) instead.

## Additional resources

- [What's new in version 7.0](xref:xrhands-whats-new)
- [Changelog](xref:xrhands-changelog)
- [Switch to another version of a UPM package](xref:um-upm-ui-update) (Unity Manual)
