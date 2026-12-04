# LocalDrop verification plan

This document separates automated checks from tests that require real Windows PCs, Android phones, and a Wi-Fi router.

## Automated checks

Run on Windows with the .NET 8 SDK:

```powershell
dotnet test tests/HADOC.LocalDrop.Tests/HADOC.LocalDrop.Tests.csproj --configuration Release
dotnet publish src/HADOC.LocalDrop/HADOC.LocalDrop.csproj --configuration Release
```

The Windows GitHub Actions workflow runs the unit-test project before publishing the installer.

For Android, run from the Android repository with JDK 17 and the configured Gradle version:

```powershell
gradle --no-daemon testDebugUnitTest assembleDebug
```

The Android unit tests cover valid and invalid v1 hotspot QR payloads and v2 same-Wi-Fi QR payloads. The Android GitHub Actions workflow runs these tests on pull requests before building the debug APK.

## Real-device test matrix

These checks cannot be completed by a source-code-only CI runner. Test with two physical Android phones and a Windows PC before merging/releasing.

| Scenario | Expected result |
| --- | --- |
| Android ↔ PC, both on the same Wi-Fi | QR scan connects directly without asking Android to change Wi-Fi |
| Android ↔ PC, same router with internet disconnected | Local connection still works over Wi-Fi; mobile data is not required |
| Android ↔ PC, phone initially on another Wi-Fi | Android displays the system Wi-Fi approval; after approval it connects to the router details in the PC QR |
| Android ↔ Android, both on the same Wi-Fi | Show QR uses the host phone's LAN address; scanning phone connects without a Wi-Fi join prompt |
| Android ↔ Android, host has no normal Wi-Fi connection | Host creates a temporary Local-Only Hotspot; scanning phone approves the Android Wi-Fi request and connects |
| Android ↔ Android, both phones on mobile data (4G/5G) with no shared Wi-Fi | On the host choose **Show QR → Hotspot**; the host starts a temporary Local-Only Hotspot. The scanner approves Android's Wi-Fi join prompt, joins that hotspot, then pairs over the local network |
| Android ↔ Android, router guest/AP isolation enabled | Connection may be blocked by the router; verify with client isolation disabled |
| Chat and file transfer in both directions | Messages arrive and files complete with correct names and sizes |
| Disconnect and reconnect same phone | Pairing remains valid and reconnect works |
| Old paired phone is offline; a new phone scans | New phone can pair |
| Connection fails or QR expires | Loading indicator stops, app returns to home, and a useful error is shown |
| Windows Firewall | Installer creates the LocalDrop inbound rule scoped to the local subnet |
| Restart Android app | Device ID remains stable; reinstall/data-clear behavior is checked separately |

## Release gate

Do not mark the release as fully tested until:
- Both GitHub Actions workflows pass.
- The real-device scenarios above are run and recorded.
- The installer is installed on a clean Windows machine and PC ↔ Android transfer is verified.
