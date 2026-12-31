# NEXUS CAST iPad Companion — 0.3 scaffold

This is the initial iOS source scaffold, not a completed USB mirroring client.

## Build on GitHub Actions

The workflow in `.github/workflows/ios-build.yml` runs XcodeGen on a GitHub-hosted macOS runner, generates the Xcode project, builds an unsigned iOS device app, and packages the app bundle as an unsigned IPA-shaped archive for inspection/signing.

The app includes a ReplayKit broadcast picker and an upload extension sample handler. The extension currently receives ReplayKit sample buffers but does not encode or transmit them yet.

## Signing with eSign

Download the unsigned IPA artifact from the Actions run and try importing it into eSign with your own personal certificate/profile. The bundle identifiers must be authorized by your provisioning profile. If your certificate/profile requires a specific App ID, update both bundle identifiers in `project.yml` to match your profile's App ID prefix and identifier rules.

Never commit .p12 files, private keys, provisioning profiles, passwords, or signing tokens to this repository.

## Important limitations

- This scaffold is not yet a functional USB streaming app.
- USB transport, H.264/AAC encoding, Windows receiver, pairing, and audio/video synchronization are not implemented.
- ReplayKit broadcast extension behavior and signing must be tested on a physical iPad.
- A successful CI build does not prove that eSign can install or launch the extension with the user's profile.
