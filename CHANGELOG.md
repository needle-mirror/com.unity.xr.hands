---
uid: xrhands-changelog
---
# Changelog

All notable changes to this package will be documented in this file.

The format is based on [Keep a Changelog](http://keepachangelog.com/en/1.0.0/)
and this project adheres to [Semantic Versioning](http://semver.org/spec/v2.0.0.html).

<!-- Headers should be listed in this order: Added, Changed, Deprecated, Removed, Fixed, Security -->

## [7.0.0-pre.2] - 2026-12-10

### Changed

- Changed the `<XRHandDevice>` input device to update the gesture values ([`graspValue`](xref:UnityEngine.XR.Hands.XRHandDevice.graspValue), [`pinchValue`](xref:UnityEngine.XR.Hands.XRHandDevice.pinchValue), [`aimActivateValue`](xref:UnityEngine.XR.Hands.XRHandDevice.aimActivateValue), and their ready and state controls) from the hand provider in both Legacy and Common Gestures modes. If the provider doesn't supply gesture values, the controls keep their default values. Refer to [XR Hand Device: Gesture values](xref:xrhands-hand-device#gesture-values).

### Fixed

- Fixed the `<XRHandDevice>` input device keeping its last gesture values ([`graspValue`](xref:UnityEngine.XR.Hands.XRHandDevice.graspValue), [`pinchValue`](xref:UnityEngine.XR.Hands.XRHandDevice.pinchValue), [`aimActivateValue`](xref:UnityEngine.XR.Hands.XRHandDevice.aimActivateValue), and their ready and state controls) after the hand loses tracking. The device now reports the values the provider supplies, whether or not the hand is tracked.
- Fixed missing font asset warnings in the Gestures and Hand Capture samples.

## [7.0.0-pre.1] - 2026-11-14

### Added

- Added microgesture support to XR Hands:
  - Added [`XRHandMicrogesture`](xref:UnityEngine.XR.Hands.XRHandMicrogesture) to identify a microgesture tap or swipe.
  - Added [`XRHandSubsystemDescriptor.supportsMicrogestures`](xref:UnityEngine.XR.Hands.XRHandSubsystemDescriptor.supportsMicrogestures) so providers can advertise whether they support microgestures.
  - Added [`XRHandSubsystemProvider.IsMicrogestureActive`](xref:UnityEngine.XR.Hands.ProviderImplementation.XRHandSubsystemProvider.IsMicrogestureActive*) so providers can report whether a microgesture is active.
  - Added [`XRCommonHandGestures.IsMicrogestureActive`](xref:UnityEngine.XR.Hands.XRCommonHandGestures.IsMicrogestureActive*), [`WasMicrogesturePerformedThisFrame`](xref:UnityEngine.XR.Hands.XRCommonHandGestures.WasMicrogesturePerformedThisFrame*), and [`WasMicrogestureCompletedThisFrame`](xref:UnityEngine.XR.Hands.XRCommonHandGestures.WasMicrogestureCompletedThisFrame*) to query whether a microgesture is active, or became active or inactive, in the latest dynamic update.
  - Added the [`XRCommonHandGestures.microgestureUpdated`](xref:UnityEngine.XR.Hands.XRCommonHandGestures.microgestureUpdated) event, raised when a microgesture becomes active or inactive.
  - Updated [`OpenXRHandProvider`](xref:UnityEngine.XR.Hands.OpenXR.OpenXRHandProvider) to report microgestures when the **Hand Interaction Profile Microgestures** feature is enabled.

### Changed

- Changed the package version from 1.10.1 to 7.0.0-pre.1 to align the package major version with Unity 7.
- Changed the minimum Unity version from 6000.0 to 7000.0.
- Changed the `<XRHandDevice>` input device to update the aim pose ([`aimPosition`](xref:UnityEngine.XR.Hands.XRHandDevice.aimPosition), [`aimRotation`](xref:UnityEngine.XR.Hands.XRHandDevice.aimRotation), [`aimIsTracked`](xref:UnityEngine.XR.Hands.XRHandDevice.aimIsTracked), and [`aimTrackingState`](xref:UnityEngine.XR.Hands.XRHandDevice.aimTrackingState)) in Legacy mode, not just Common Gestures mode. For more information about hand subsystem configuration mode, see [XR Hand Device: Configuration](xref:xrhands-hand-device#configuration).
- Changed aim pose data provided to [`XRCommonHandGestures`](xref:UnityEngine.XR.Hands.XRCommonHandGestures) by the [`OpenXRHandProvider`](xref:UnityEngine.XR.Hands.OpenXR.OpenXRHandProvider) to be populated based on the Meta Hand Tracking Aim pose if the Hand Interaction Profile is not enabled. This allows the `<XRHandDevice>` aim pose to use this new source.
- Upgraded the Android NDK versions used to build the native plug-in from r16b (arm64) and r21d (x64) to r25b. This upgrade has no effect on your app's behavior.
- Changed the sample descriptions in the Package Manager to use one short summary followed by a list of each sample's dependencies, matching the other XR packages.
- All samples have been updated to only support the Universal Render Pipeline (URP) and reserialized for Unity 7000.0.
- Changed the minimum and recommended installation version of XR Interaction Toolkit to `7.0.0-pre.1` for the Hand Capture sample.

### Deprecated

- Changed the following obsolete APIs to report a compiler error instead of a warning. Where an obsolete method or property setter is still called, for example from a precompiled assembly, it throws a `NotSupportedException`. For more information, refer to [Upgrade to XR Hands 7.0](xref:xrhands-upgrade-guide-7-0).
  - `HandTracking.featureId`: Use [`HandTracking.featureId2`](xref:UnityEngine.XR.Hands.OpenXR.HandTracking.featureId2) instead.
  - `MetaHandTrackingAim.AimFlags`: Use [`MetaAimFlags`](xref:UnityEngine.XR.Hands.MetaAimFlags) instead.
  - `MetaAimHand.UpdateHand` overload without an `isHandRootTracked` parameter: Use the overload with a first `isHandRootTracked` parameter instead.
  - `XRHandProviderUtility.CreateJoint` overload without a `Handedness` parameter: Use the overload with a first `Handedness` parameter instead.
  - `XRHandSkeletonDriver.m_HasRootTransform`: Use `XRHandSkeletonDriver.hasRootTransform` instead.
  - `XRHandSubsystem.handsUpdated`: Use [`XRHandSubsystem.updatedHands`](xref:UnityEngine.XR.Hands.XRHandSubsystem.updatedHands) instead. The package no longer invokes `handsUpdated`.
  - `XRFingerShapeCondition.Target.tolerance`: Use `upperTolerance` and `lowerTolerance` instead. The package no longer automatically upgrades hand shape assets that use the single serialized tolerance value. Refer to [Upgrade to XR Hands 7.0](xref:xrhands-upgrade-guide-7-0).

### Removed

- Removed the obsolete `MetaHandTrackingAim.leftHand`, `MetaHandTrackingAim.rightHand`, and `MetaHandTrackingAim.MetaAimHand` APIs. Use [`MetaAimHand.left`](xref:UnityEngine.XR.Hands.MetaAimHand.left), [`MetaAimHand.right`](xref:UnityEngine.XR.Hands.MetaAimHand.right), and [`MetaAimHand`](xref:UnityEngine.XR.Hands.MetaAimHand) instead. For more information, refer to [Upgrade to XR Hands 7.0](xref:xrhands-upgrade-guide-7-0).

### Fixed

- Fixed `UAC2017` compiler warnings in newer versions of the Unity Editor caused by `[BurstCompile]` static methods being private. These methods are now `internal` so Burst can generate direct calls for them.

## [1.10.0] - 2026-10-16

### Changed

- The hand and joint prefab fields in the XR Hand Capture window no longer accept scene objects. Assigning one shows a warning and keeps the previous value.
- Changed the recommended installation version of XR Interaction Toolkit to `3.6.1` for the Hand Capture sample.
- Upgraded the VS version used to compile native libraries from 2017 to 2022. As a result, ARMv7 libraries are no longer available.

### Fixed

- Fixed an issue where clearing the recording field in the XR Hand Capture window left the spawned hand visuals in the scene.
- Fixed project validation checks in Gestures and HandCapture samples so they do not pop up the Project Validation window unless the check returns as an error, and never open it when the Editor runs in batch mode. [UUM-150025](https://issuetracker.unity3d.com/product/unity/issues/guid/UUM-150025)

## [1.10.0-pre.2] - 2026-09-30

### Added

- Added [Meta Hand Tracking Unextrapolated Poses](xref:xrhands-meta-unextrapolated-poses-feature) OpenXR feature, which enables the `XR_META_hand_tracking_unextrapolated_poses` extension to surface hand joint poses without runtime extrapolation, along with the time at which they were captured.

### Fixed

- Fixed an issue where importing package samples into Unity 7 alpha versions caused a compiler error.

## [1.10.0-pre.1] - 2026-09-03

### Added

- Added "Is Tracked" input controls for the four poses in `<XRHandDevice>` ([`gripIsTracked`](xref:UnityEngine.XR.Hands.XRHandDevice.gripIsTracked), [`pokeIsTracked`](xref:UnityEngine.XR.Hands.XRHandDevice.pokeIsTracked), [`pinchIsTracked`](xref:UnityEngine.XR.Hands.XRHandDevice.pinchIsTracked), and [`aimIsTracked`](xref:UnityEngine.XR.Hands.XRHandDevice.aimIsTracked)).
- Added explicit wrist pose input controls in `<XRHandDevice>` ([`wristPosition`](xref:UnityEngine.XR.Hands.XRHandDevice.wristPosition), [`wristRotation`](xref:UnityEngine.XR.Hands.XRHandDevice.wristRotation), [`wristIsTracked`](xref:UnityEngine.XR.Hands.XRHandDevice.wristIsTracked), and [`wristTrackingState`](xref:UnityEngine.XR.Hands.XRHandDevice.wristTrackingState)). This can be used instead of the device input controls (`devicePosition`, `deviceRotation`, `isTracked`, and `trackingState`) which either maps to the wrist or grip pose depending on the hand subsystem configuration, see [XR Hand Device: Available controls](xref:xrhands-hand-device#available-controls).
- Added [Meta Hand Tracking Frequency Hint](xref:xrhands-meta-frequency-hint-feature) OpenXR feature, which enables the `XR_META_hand_tracking_frequency_hint` extension to request higher frequency hand tracking updates. Requires the OpenXR Plugin (com.unity.xr.openxr) package version 1.19.0 or newer.
- Added [Meta Hand Tracking Wide Motion Mode](xref:xrhands-meta-wide-motion-feature) OpenXR feature, which enables the `XR_META_hand_tracking_wide_motion_mode2` extension to estimate hand poses when hands are outside the camera tracking volume. Requires the OpenXR Plugin (com.unity.xr.openxr) package version 1.19.0 or newer.

### Fixed

- Fixed pose data provided to [`XRCommonHandGestures`](xref:UnityEngine.XR.Hands.XRCommonHandGestures) by the [`OpenXRHandProvider`](xref:UnityEngine.XR.Hands.OpenXR.OpenXRHandProvider) to use the "Tracking State" flags instead of the "Is Tracked" boolean data for validity. This affects the return value of `TryGetAimPose`, `TryGetGripPose`, `TryGetPinchPose`, and `TryGetPokePose` which now return `true` when the pose is valid even if it is not actively being tracked, such as during a brief occlusion, on runtimes that support this distinction.
- Fixed [`XRCommonHandGestures`](xref:UnityEngine.XR.Hands.XRCommonHandGestures) methods `TryGetAimActivatedState`, `TryGetGraspFirmState`, and `TryGetPinchTouchedState` always returning false state values when using hand playback. This also fixes the associated events (`aimActivatedStateUpdated`, `graspFirmStateUpdated`, and `pinchTouchedStateUpdated`) when using hand playback.
- Fixed the [`OpenXRHandSubsystemManager`](xref:UnityEngine.XR.Hands.OpenXR.OpenXRHandSubsystemManager) component showing as a missing script in the HandVisualizer sample or in any scene using the `Hand Debug Visualizer` prefab when the OpenXR package was not installed.
- Fixed an initialization issue with `HandTrackingDataSourceFeature.OnInstanceCreate` where the preferred source lists were not created if an OpenXR instance is not created.
- Fixed static-cleanup analyzer warnings when importing samples in Unity 6.5 or newer by adding the `[NoAutoStaticsCleanup]` attribute to sample types that hold static fields.
- Fixed potential false positives reported by internal `OnInstanceCreate`, `ToggleMetaAim`, and `TryInitialize` P/Invoke declarations so the native bool return marshals as a single byte.

## [1.9.0] - 2026-08-06

### Added

- Added advanced skeletal data properties to `XRHandMeshData` (`bonesPerVertex`, `boneWeights`, and `jointBindPoseMatricesRaw`) to support GPU-skinned hand rendering through supporting OpenXR features (such as Meta Quest: Hand Mesh Data).
- Added `XRHandMeshData.TryGetJointBindPoseMatrix` and `XRHandMeshData.TryGetJointRadius` for safe, per-joint access to runtime-supplied mesh bind poses and radii.
- Added [OpenXRHandTrackingFeature](xref:UnityEngine.XR.Hands.OpenXR.OpenXRHandTrackingFeature) to support OpenXR extensions that augment `XR_EXT_Hand_Tracking`.
- Added support for the [Hand Tracking Data Source](xref:xrhands-openxr-data-source-feature) OpenXR feature.
- Added support for the [Hand Joints Motion Range](xref:xrhands-openxr-motion-range-feature) OpenXR feature.

### Changed

- Changed minimum supported version of the Unity Editor from 2022.3 to 6000.0 (LTS).
- Re-serialized sample assets with Unity `6000.0.23f1`.
- Changed some conditional define guards to not unnecessarily wrap the entire class, affecting [`MetaAimFlags`](xref:UnityEngine.XR.Hands.MetaAimFlags), [`MetaAimHand`](xref:UnityEngine.XR.Hands.MetaAimHand), and [`XRHandDevice`](xref:UnityEngine.XR.Hands.XRHandDevice).

### Fixed

- Fixed an issue where burst compilation of `XRHandProcessingUtility.cs` would yield an invalid boxing operation error.
- Fixed compiler warning due to serializing the 64-bit enum for `MetaAimFlags` required by the playback feature.
- Fixed scripts to properly reset static fields to support fast-enter play mode settings when domain reload is disabled in Project Settings.
- Fixed [`XRHandRecordingMetadata.GetSavedRecordingMetadata`](xref:UnityEngine.XR.Hands.Capture.Recording.XRHandRecordingMetadata.GetSavedRecordingMetadata) to clear the output list before populating it.
- Fixed some scripts in Gestures package sample to retry finding a running `XRHandSubsystem` and skip updating if one is not found.
- Fixed the Meta Hand Tracking Aim feature not updating the pose correctly when using the OpenXR Plugin (com.unity.xr.openxr) package version 1.16.0 or newer.
- Fixed the `MetaAimHand` input device not updating to clear tracking data when hand tracking was not actively tracking.
- Fixed [`MetaAimHandState`](xref:UnityEngine.XR.Hands.MetaAimHandState) and [`XRHandAimState`](xref:UnityEngine.XR.Hands.XRHandAimState) `isTracked` properties not getting set when using OpenXR.
- Fixed Console warning (`Missing Poke Follow Transform assignment`) in the XR Hand Capture sample by removing unused `XRPokeFollowAffordance` components.
- Fixed a false Console warning when importing recordings in the XR Hand Capture window, caused by newer `adb` versions (36+) writing success status to stderr. ADB command success is now determined solely by the process exit code.
- Fixed `<XRHandDevice>/trackingState` not updating correctly when changing the configuration with [`UpdateHandsConfiguration`](xref:UnityEngine.XR.Hands.XRHandSubsystem.UpdateHandsConfiguration) during runtime.
- Fixed some fields of the [`XRHandDevice`](xref:UnityEngine.XR.Hands.XRHandDevice) input device not getting reset when changing back to the legacy configuration.
- Fixed (removed) runtime hand mesh objects with pink textures in the HandVisualizer sample.
- Fixed hand material override in the Hand Visualizer component in the Hand Capture scene causing rendering issues when using the XR Interaction Toolkit XR Origin sample prefab.
- Fixed `MetaAimHand` and `XRHandDevice` input devices so they report that they are capable of delivering input while the application is running in the background. This allows them to continue to report input data even when the game window is not in focus on PC.

## [1.8.0] - 2026-04-21

### Fixed

- Fixed an issue caused when an `XRHandSubsystemProvider` attempts to register more than once with the `SubsystemDescriptorStore`. This caused a warning when using fast-enter play mode. [UUM-135026](https://issuetracker.unity3d.com/product/unity/issues/guid/UUM-135026)
- Fixed XRHandCapture slider resets when switching recordings

## [1.8.0-pre.1] - 2026-03-16

### Added

- Added additional controls to `XRHandDevice` (`graspFirm`, `pinchTouched`, `aimActivated`) and corresponding `XRCommonHandGestures` APIs and events for parity with the OpenXR Hand Interaction Profile.
- Added `OpenXRHandSubsystemManager` component that manages the lifecycle of the `XRHandSubsystem` and updater created by the `HandTracking` OpenXR feature. Refer to the [OpenXR Hand Subsystem Manager manual](xref:xrhands-openxr-subsystem-manager) for more information.
- Added `Hand Debug Visualizer` prefab to the **HandVisualizer** sample for easier scene setup.

### Changed

- Reserialized all sample assets with Unity `2022.3`.

### Deprecated

- Deprecated [HandTracking.featureId](xref:UnityEngine.XR.Hands.OpenXR.HandTracking.featureId) due to a feature ID conflict with Microsoft Hand Interaction Profile in OpenXR. Use [HandTracking.featureId2](xref:UnityEngine.XR.Hands.OpenXR.HandTracking.featureId2) instead (id now changed from `com.unity.openxr.feature.input.handtracking` to `com.unity.openxr.feature.input.handtrackingsubsystem`).

### Fixed

- Fixed `MaterialPipelineHandler` sample script causing error "Calls to AssetDatabase.SaveAssets are restricted during asset importing." upon initial import.

## [1.7.3] - 2026-01-15

### Added

- Added a project validation rule to Gestures sample to detect missing TMP and provide fix actions.

### Fixed

- Fixed high frame times when rendering the Joints in the `HandVisualizer`.
- Fixed the `OpenXRHandProvider` constructor being stripped when the Managed Stripping Level is set to High.
- Mitigated UI flicker in the XR Hand Capture sample scene.
- Fixed the name of the Material Pipeline Handler object type when using the Create menu.
- Guarded TMP usages in Gestures sample to prevent compilation errors when TMP is not installed.
- Fixed MaterialPipelineHandler script to properly convert and save materials.

### Changed

- Changed the minimum supported editor version to `2022.3`.

## [1.7.2] - 2025-11-26

### Changed

- Signed MacOS binaries for Apple notarization.

## [1.7.1] - 2025-10-24

### Fixed
- Fixed compiler issue with Editor analytics when using some platforms.
- Fixed the XRHandShape Editor UI not updating the Hand Shape correctly in Play Mode using Link.
- Fixed XRFingerShapeCondition throwing an error when using `XRFingerShapeType.Unspecified`.
- Fixed XR Hand Capture issue where recording imports failed due to non-empty error stream.

## [1.7.0] - 2025-10-16

### Added

- Added subsystem APIs and data types for configuring the behavior of `XRHandDevice`:
    - Added `XRHandSubsystemConfiguration` and `XRHandSubsystem.UpdateHandsConfiguration` to enable subsystem configuration.
    - Added `XRHandSubsystemConfiguration.XRHandDevicePoseSource` to enable configuration of the `XRHandDevice` pose data, allowing `XRHandDevice` to report OpenXR compliant poses for existing controls.
- Added additional controls to the `XRHandDevice` for parity with the OpenXR Hand Interaction Profile.
- Added **XR Hand Capture** feature for recording and replaying hand data. Refer to the [XR Hand Capture manual](xref:xrhands-xrhandcapture). Also added a new sample [Hand Capture](xref:xrhands-xrhandcapture-recording) for recording the hand data from XR devices.

### Fixed

- Deprecated `XRHandSkeletonDriver.m_HasRootTransform` in favor of `XRHandSkeletonDriver.hasRootTransform`.
- Fixed missing Tracking State reference in the HandVisualizer and Input Action configuration in HandGestures sample scenes.
- Fixed the Hand Tracking feature so that if you deinitialize the OpenXR Loader and re-initialize it while your app is running, `XRHandProviderUtility` no longer throws a `NullReferenceException`.
- Fixed an issue with the build tooling where the native libraries were not getting correctly compiled with support for [16 KB page sizes](https://developer.android.com/guide/practices/page-sizes).
- Updated Android XR hand meshes and hand rigs in order to address visual feedback.

### Changed

- Marked `XRHand.GetJoint(XRHandJointID id)` as `readonly`.
- Made `XRHandJoint` serializable and its fields serialized.

### Known Issues

- **Hand Capture** sample scene: Quest Link is not currently supported.
- **Gestures** sample scene: Exiting Play Mode will emit `ObjectDisposedException` errors and related error output.

## [1.6.1] - 2025-07-23

### Fixed

- Fixed some deformations in the authored hand mesh provided for Android XR development that is a part of the Hand Visualizer sample. Note: A firmware update on the Android XR devices may be required for the meshes to appear correctly since they depend on an updated hand tracking data model.

## [1.6.0] - 2025-06-24

### Added

- Added new custom editor inspector for hand shapes.
- Added `XRHandSubsystem.TryGetMeshData` to attempt retrieval of runtime-supplied hand mesh data, if it's supported on that platform and enabled.
- Added ability to switch between hand meshes depending on the underlying runtime and vendor. The initial support provides a mesh for OpenXR conformant devices such as Android XR and a mesh to support Meta Quest devices by way of OpenXR.
- Added project validation rules to the Gestures sample to check if the HandVisualizer sample is missing and needs to be imported, and to verify whether the package version needs to be updated.
- Added `XRHandProviderUtility.CreateHand` for manually creating and initializing an `XRHand` instance. This is intended for advanced scenarios where `XRHand` is used independently of the `XRHandSubsystem`.
- Added `XRHandProviderUtility.DisposeHand` to release allocated resources for `XRHand` instances created manually via `XRHandProviderUtility.CreateHand`. This should not be used for `XRHand` managed by the `XRHandSubsystem`.
- Added `CalculateFingerShapeUncached`, which always calculates the requested `XRFingerShape` values without any attempt to save on performance by using previously requested results.

### Fixed

- Fixed the help documentation links in the OpenXR Project Settings where hands features were exposed in the Feature Groups editor window.
- Recompiled the native plug-in with support for [16 KB page sizes](https://developer.android.com/guide/practices/page-sizes) on Android 15 or newer.
- Fixed meta file collision with PolySpatial.
- Fixed URP material importing by adding a `MaterialPipelineHandler` script along with the corresponding asset to detect and reassign material shaders for the HandVisualizer Sample. [XRHB-78](https://issuetracker.unity3d.com/product/unity/issues/guid/XRHB-78)
- Fixed hand model references for the Hand Visualizer in the HandGesture scene of the Gestures sample.

## [1.5.0] - 2024-09-23

### Added

- Added `XRCommonHandGestures` and surfaced related data from the OpenXR Hand Interaction Profile extension.
- Added public `subsystem` property to `XRHandTrackingEvents` to let users get the `XRHandSubsystem` that is the source of the hand tracking data. Also added public `subsystem` property to `XRHandJointsUpdatedEventArgs` so it is available in the `XRHandTrackingEvents.jointsUpdated` event callback.
- Added support for a new `XRHandJointTrackingState.HighFidelityPose` flag to the XR Hands Subsystem.
    - Added support for the HighFidelityPose tracking flag to the OpenXRHandProvider.
    - Updated hand visualization sample to color debug joint cubes based on tracking fidelity: opaque white for joints which have a pose and are high fidelity; translucent red for joints which have a pose and are not high fidelity.
- Added OpenXR callbacks `HandTracking.subsystemCreated` and `HandTracking.destroyingSubsystem` for lifecycle response.
- Added OpenXR APIs `HandTracking.automaticallyInitializeSubsystem` and `HandTracking.EnsureSubsystemInitialized` to allow for delayed initialization of the `XRHandSubsystem`. To disable automatic creation in time, set `HandTracking.automaticallyInitializeSubsystem` to `false` in a `static` method decorated with `[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]`, then call `HandTracking.EnsureSubsystemInitialized` when ready.

### Changed

- Allows for ignoring tip-most knuckle when calculating full curl when the `XRFingerShapeConfiguration`'s `minimumFullCurlDegrees3` or `maximumFullCurlDegrees3` is non-positive.

### Fixed

- Fixed reference direction when using `XRHandUserRelativeDirection.NoseDirection` for gesture detection.
- Fixed runtime invalidation, which resulted in crashes on some OpenXR runtimes. Runtime is invalidated when the `XrInstance` is destroyed.
- Fixed threshold-checking on gesture conditions to allow for the full range in `XRFingerShapeCondition`.
- `XRCommonHandGestures` data retrieval no longer GC.Allocs.
- Updated app space change behavior for XR provider to no longer destroy hand trackers only to recreate them the next update.
- Fixed issue where XrHands would try to update hand joints with an uninitialized XrTime value of XR_INFINITE_DURATION.
- Fixed an issue with packaging that prevented MacOS compatible libraries from being included as part of the package.

## [1.4.0] - 2024-02-27

### Changed

- Changed gesture detection to allow both upper and lower threshold for more finely-tuned configuration of the finger shapes.
- Added partial-grab gesture detection to the Gestures sample.
- Changed hand and gesture tracking debug UI to support upper threshold, lower threshold, and partial-grab gesture.
- Updated visuals for hand and gesture tracking debug UI in the Gestures sample.

### Fixed

- Fixed compilation errors on tvOS platform where `ENABLE_VR` is not defined.

## [1.4.0-pre.1] - 2023-11-27

### Added

- Added support for custom gestures. For additional information, refer to the [manual documentation](xref:xrhands-custom-gestures).

### Fixed

- OpenXR implementation now correctly responds to feature lifecycle callbacks.

## [1.3.0] - 2023-08-14

### Added

- Added a root pose offset to the `XRHandSkeletonDriver` that allows an additional offset to the root pose (typically the wrist). This is useful for situations where you want the visual hand representation to stop while interacting with objects in a scene.
- Added missing sample script API documentation to make it easier to understand and build from.

### Fixed

- Fixed documentation links for OpenXR features to point at latest documentation version.

## [1.2.1] - 2023-05-30

### Fixed

- Fixed build pipeline that caused `UnityOpenXRHands` assembly to get skipped.

## [1.2.0] - 2023-05-25

### Added

- Added `IXRHandProcessor` interface that intercepts and allows post-processing joint data before being used by other scripts. More information can be found on the [XR Hands Joint Processing](xref:xrhands-process-joints) manual page.
- Added two samples to the Hand Visualizer sample for how to use the new Joint Processing feature to change the visual output of hand tracking.
- `XRHand` and `XRHandJoint` both now implement `IEquatable`, and have `Equals`, `GetHashCode`, and the `==` and `!=` operators overloaded.
- Added `XRHandTrackingEvents` component that subscribes to hand tracking events for a specific hand and surfaces Unity Events when the hand updates or tracking state changes.
- Added `XRHandMeshController` component that subscribes to events from a `XRHandTrackingEvents` and can optionally show or hide a mesh.
- Added `XRHandSkeletonDriver` component that subscribes to events from a `XRHandTrackingEvents` and updates a hierarchy of Transforms for each `XRHandJoint`.

### Changed

- Minimum supported Unity Editor version has changed to 2021.3.

### Fixed

- Fixed Hand Visualizer component so it will use another running `XRHandSubsystem` if the first is stopped.
- Fixed exception in Hand Visualizer component when a joint is invalid.
- Fixed rendering of lines that connect joints in `HandVisualizer` sample when used with the device simulator. Also removed the Origin property from the component since it was no longer used.

## [1.1.0] - 2023-03-16

### Added

- Added `isTracked` to `XRHand`.
- Added `trackingAcquired` and `trackingLost` to `XRHandSubsystem`.
- Added `XRHandDevice` and automatic managing of it if the Input System is enabled and hand-tracking is enabled in the target platform's build settings.
- The `HandVisualizer` sample now opts into using optimized controls in the Input System if you enable the **Use Optimized Controls** option. You must be on at least version 1.5.0 of the Input System package for this to have an effect.
- Added `handedness` getter property to `XRHandJoint`.
- Added `updateSuccessFlags` property to `XRHandSubsystem` to allow the most recent `UpdateSuccessFlags` to be polled. This value matches the argument to the `updatedHands` callback.

The OpenXR package must be installed and enabled for these to work:
- Added OpenXR support through `HandTracking` and `OpenXRHandProvider` types.
- Added support for Meta Hand Tracking Aim extension in OpenXR through `MetaHandTrackingAim`.

### Changed

- `MetaAimHand` and `MetaAimFlags` have been moved outside of the `MetaHandTrackingAim` type and moved from the `UnityEngine.XR.Hands.OpenXR` namespace to `UnityEngine.XR.Hands`. The same input bindings will work the same as before.
- The HandVisualizer sample meshes has been updated.
- Changed Hand Visualizer component so it skips setting the shared material on the instantiated hand mesh prefabs when the Hand Mesh Material property is not set.
- Providers must now create joints with a known `Handedness` during `TryUpdateHands` when calling `XRHandProviderUtility.CreateJoint`.
- Changed Meta Aim Hand input devices that are added to the Input System to continue updating the `devicePosition` and `deviceRotation` controls even when the `MetaAimFlags.Valid` bit flag is not set. Instead it uses whether the hand root is valid. In practice, the `MetaAimFlags.Valid` flag currently does not necessarily indicate whether the pose is valid but instead is based on whether the user is in a natural orientation for distant UI panel selection.
- Changed HandVisualizer sample by adding an Assembly Definition file (`.asmdef`).

### Fixed

- Fixed issue where OpenXR would incorrectly report joints as having updated when they weren't actually tracked that frame. `XRHandSubsystem`'s `trackingAcquired` and `trackingLost`, as well as `XRHand.isTracked`, will now work as expected.
- Fixed issue where `<XRHandDevice>/isTracked` and `<XRHandDevice>/trackingState` controls would never clear.
- Fixed `XRHandDevice` and `MetaAimHand` to also include `InputDeviceCharacteristics.TrackedDevice` in the `XRDeviceDescriptor`.
- Fixed lifetime of GameObjects in `HandVisualizer` sample.
- Fixed `HandVisualizer` so it uses the `XROrigin.Origin` property instead of the Transform of the `XROrigin` itself when transforming joints.
- Reinstated the validation rule that the Meta Touch Interaction Profile is required in the OpenXR Interaction Profiles list.
- OpenXR hand root poses now match the wrist, not the palm.

## [1.0.0-pre.2] - 2022-10-26

### Added

Added subsystem for cross-platform hand-tracking and accompanying types.

Types you might care about as a user:
- `XRHandSubsystemDescriptor`, which you can retrieve a `List` of with `SubsystemManager.GetSubsystemDescriptors`.
- `XRHandSubsystem`, which can be created with a call to `Create` on the above descriptor type.
- `XRHand`, which you can retrieve from `XRHandSubsystem` with its `leftHand` and `rightHand` properties. These contain joints and `rootPose` data, as well as its `Handedness`.
- `XRHandJoint`, which you can retrieve from each `XRHand` using `GetJoint` to query for joint tracking state, pose, radius, and velocity data on a per-joint basis.
- `XRHandJointIDUtility`, which contains extension methods for certain `enum`s listed below and also houses `FromIndex`, which you can use when looping over an array to get the corresponding `XRHandJointID` (useful when calling `XRHand.GetJoint`).

As well as these `enum`s:
- `XRHandJointTrackingState`, a flags-`enum` used to denote which fields are valid and can be retrieved via their `TryGet...` methods on `XRHandJoint`.
- `XRHandJointID`, used to identify each joint, and required when accessing joint data using `XRHand.GetJoint`. If looping over an array of joint data, use `XRHandJointIDUtility.FromIndex` to convert your index to `XRHandJointID`, which is required for `XRHand.GetJoint`.
- `Handedness`, used to identify which hand is referred to by an `XRHand` using its `handedness` property.
- `XRHandFingerID`, not used anywhere else in the API surfaced in this package besides its extension methods in `XRHandJointIDUtility`: `GetFrontJointID` and `GetBackJointID`, which together provider an inclusive range for `XRHandJointID`s spanned by the finger represented by `XRHandFingerID`.

Additional types you may need to interact with if writing a provider (not a common use case):
- `XRHandSubsystemProvider`, which the subsystem asks for data whenever its `TryUpdateHands` is called (built-in Unity setup calls this each frame) and is also queried when the subsystem and provider are created for which common joints are in the provider's layout using `GetHandLayout`.
- `XRHandProviderUtility`, which providers should call into using `CreateJoint` during the `TryUpdateHands` per-frame call to fill out the left- and right-hand joint arrays. This same type also has a nested `SubsystemUpdater` type to be used for automatically updating the subsystem each frame. Users can respond to updates by subscribing to the subsystem's `handsUpdated` callback.

Also added a visualizer sample, which demonstrates drawing using both meshes and per-joint prefabs. You can add this sample to your project through the Samples tab of this package's view in the Package Manager window. This sample has a mesh and script that assume OpenXR layout, so it is recommended you either use that plug-in or another one that conforms to the OpenXR hand joint layout.
