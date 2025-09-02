v1.3.1
Fixes
- Fixed new quality option button missing collider on the Direct Tablet variant

v1.3.0
Additions
- A save screen now pops up on the tablet notifying about the video being done saving
- All tablet buttons now use the discreet audio API to not be included in recordings
- Added video quality options button to tablet, with SD/HD buttons on Standalone, and additional 2K and 4K option on Windows
- Exposed GetActiveCamera method and ActiveCameraSet callback in the LCKService API

Changes
- Default android audio bitrate set to 192kb
- Recordings are now saved to Movies Folder

Fixes
- Fixed Video and audio artifacts at the beginning of recordings

v1.2.4
Fixes
- Fixed crash when LckSettings asset could not be loaded
- Fixed record button state incorrect when disabling tablet immediately after stopping recording

Additions
- Added soft limiting function to mixed audio, reducing artifacts with loud audio. This can be disabled in LckSettings

v1.2.3
Fixes
- Fixed an EGL context creation issue which resulted in recordings failing with ERROR when using OpenGL

v1.2.2
Fixes
- Fixed memory leak that resulted in some memory not being freed after a recording on Android and Dx11 on Windows

v1.2.1
Changes
- Video samplerate now follows the output samplerate of Unity or the active third party audio engine, or a fallback set in LCK Settings

Fixes
- Fixes WWise audio capture issues

v1.2.0
Additions
- Audio pipeline now allows devs to implement ILckAudioSource to supply custom game audio to the capture
- Added Wwise audio engine support
- Added GL logging control in LCK settings
- Added SetPreviewEnabled to LckService for enabling and disabling capture while not recording

Changes
- Audio handling is completely revamped
- LCK Tablet prefab has been restructured to be input system agnostic, and LCK by default comes with variants for Meta XR and XRITK support
- XRTIK is no longer a dependency

Fixes
- Fixes various audio delay issues
- Fixes microphone capture issues

v1.1.6
Additions
- Added OpenGL support
- Added SetTrackDescriptor, SetTrackBitrate, SetTrackAudioBitrate, SetMicrophoneGain and SetGameAudioGain to LckService
- Added explicit game name field in LCK settings, separate from Unity Project name

Changes
- Moved sync point between the game and the LCK encoder to earlier in the frame, increasing performance on android
- LckServiceHelper now asks for microphone permissions on awake, on android. This can be disabled on the service helper.

Fixes
- Fixed issues with microphone toggle not behaving intuitively
- Fixed issues where the LCK Tablet preview would incorrectly interpret data in the alpha channel of the capture as transparency
- Fixed crash caused by spamming certain actions relating to microphone and starting/stopping recording
- Fixed the editor hanging when using an input device that does not provide samples
- Fixed shader issues on the tablet in Unity 2021
- Fixed slow encoding when using Vulkan on desktop, causing videos to take a long time to save
- Fixed issues building when using minified builds

v1.1.5
Fixes
- Fixed crash when muting/unmuting rapidly
- Fixed LCK Tablet not properly hiding in selfie mode
- Fixed recording telemetry being serialized wrong
- Fixed LCK Tablet orientation button misbehaving
- Fixed unsupported platforms not being excluded from NativeGallery and NativeAudio assembly defs

v1.1.4
Additions
- Added Unity 2020 support

Changes
- LCK Tablet hierarchy and transform cleanup
- Improved error handling and telemetry in the LckMixer

Fixes
- Fixed error spam related to RecordingTime in case the service is unavailable

v1.1.3
Fixes
- Fixed issue with SetTrackFramerate
- Fixed potential audio related crash on Windows

v1.1.2
Additions
- Added project settings for disabling location telemetry and device telemetry

Fixes
- Fixed NativeAudio error when playing in editor with Android build target
- Improved error reporting and error handling in LckServiceHelper and LckService
- Fixed discreet audio erroring if preloading the same clip multiple times
- Fixed error spam from LCK Tablet when service is not available

v1.1.1
Fixes
- Fixed conflict with UnityNativeGallery

v1.1.0
Additions
- Added discreet audio playback API to LckService, allowing playing AudioClips that is not picked up in recordings
- Added discreet audio cues for recording started / stopped to LCK Tablet
- Added OnRenderTextureSet event on LckMonitor, allowing easier output monitoring from custom scripts
- Added stencil support
- Added log filtering options to Project Settings
- Added SetTrackFramerate API to LckService
- Added error reporting in the case of unsupported graphics API or platform

Changes
- Changed LCK Tablet shaders to support built-in renderer
- Changed LCK Tablet design
- Changed LCK Tablet to manage render layers and culling masks automatically

Fixes
- Fixed number of LCK Tablet Using Direct issues
- Fixed crashes related to clashes with Unity render pass timing
- Fixed number of smaller general UI issues
- Fixed issues in editor relating to DontDestroyOnLoad
- Fixed off-main-thread unity call errors
- Improved error reporting and handling in various LckService execution paths

v1.0.0
- Initial launch
