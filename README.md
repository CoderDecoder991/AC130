# AC-130 Gunship - Unity Cloud Build Configuration

## Project Overview
A realistic AC-130 gunship simulation for Android (Mi Pad 8) with 11 cinematic missions.

## Unity Cloud Build Setup

### Unity Version: 2022.3 LTS
- **Target Platform:** Android
- **Architecture:** ARM64 (recommended), ARMv7
- **Target SDK:** 33
- **Minimum SDK:** 21

### Build Configuration
- **Build Type:** Development APK
- **Scripting Backend:** IL2CPP
- **Compression:** GZIP
- **Architecture:** ARM64

### Scenes Included
- Mission1_Intro.unity (Initial Takeoff)
- Mission2_Intro.unity through Mission11_AirSupport.unity

## Build Instructions

### 1. Repository Setup
```bash
git init
git add .
git commit -m "Initial commit"
```

### 2. Unity Cloud Build Setup
1. Go to https://build.unity3d.com
2. Sign in with Unity ID
3. Create new project
4. Connect to this repository (GitHub/GitLab/Bitbucket)
5. Configure build:
   - Platform: Android
   - Branch: main/master
   - Target API: 33
   - Architectures: ARM64
   - Package Name: com.ac130.gunship

### 3. Build Execution
- Click "Build" in Unity Cloud Build dashboard
- Download APK from build history
- Install via ADB: `adb install game.apk`

## APK Installation on Mi Pad 8

### Using ADB
1. Enable USB Debugging on Mi Pad 8
2. Connect device via USB
3. Run from project directory:
```bash
adb install -r path/to/build/game.apk
```

### Manual Installation
1. Download APK from Unity Cloud Build
2. Transfer to Mi Pad 8 via USB
3. Open file manager, navigate to download
4. Tap APK to install
5. Grant any permissions if prompted

## Notes
- Free Personal tier allows 1 concurrent build at a time
- No subscription fees
- APK signing not required for development builds