# Unity Game Systems Collection

A modular collection of production-ready systems for Unity games including settings management, localization, audio control, UI animations, and Steam multiplayer integration via Mirror Networking.

## Badges

![Dissonance](https://img.shields.io/badge/Dissonance-Voice_Chat-orange.svg)
![Unity](https://img.shields.io/badge/Unity-6-black.svg)
![Mirror](https://img.shields.io/badge/Mirror-Networking-blue.svg)
![Steamworks](https://img.shields.io/badge/Steamworks-.NET-brightgreen.svg)
![License](https://img.shields.io/badge/License-MIT-green.svg)


## Authors

- [@Ne1t](https://github.com/WNe1t)

## Features

- Complete settings system with PlayerPrefs persistence
- JSON-based multi-language localization
- Multi-channel audio system with volume controls
- Steam lobby integration (create, join, filter)
- Mirror networking for multiplayer synchronization
- Animated UI panels with transitions
- Player movement and FPS camera controls
- Microphone detection and visualization
- Resolution and graphics settings management

## Installation

1. Import required dependencies
```
Mirror Networking
Steamworks.NET
TextMeshPro
Dissonance Voice
```

2. Copy all scripts to your `Assets/Scripts` folder

3. Create GameManager GameObject with components:
```
- GameManager
- SettingsSystem
- AudioSystem
- LocalizationSystem
```

4. Configure inspector references and you're ready to go

## Usage/Examples

```csharp
// Play audio
GameManager.Instance.audioSystem.PlaySFX("button_click");

// Change language
GameManager.Instance.localizationSystem.LoadLanguageByKey("en_US");

// Get settings
float volume = GameManager.Instance.settingsSystem.GetMusicVolumeNormalized();

// Create Steam lobby
SteamLobby.Instance.SetPublicLobby();
SteamLobby.Instance.ServerName("My Server");
SteamLobby.Instance.HostLobby();
```

## API Reference

#### GameManager

```csharp
GameManager.Instance.settingsSystem
GameManager.Instance.audioSystem
GameManager.Instance.localizationSystem
```

#### AudioSystem

```csharp
PlayMusic(int index)
PlaySFX(string name)
PlaySFXWithPitch(string name, float pitch)
UpdateMusicVolume()
```

#### LocalizationSystem

```csharp
LoadLanguageByKey(string languageKey)
GetText(string key)
IsReady()
```

#### SteamLobby

```csharp
SetPublicLobby()
SetPrivateLobby()
ServerName(string name)
HostLobby()
JoinLobby(CSteamID lobbyID)
GetLobbiesList()
```

## Documentation

### System Architecture
```
GameManager (Singleton)
├── SettingsSystem (Audio, Graphics, Controls)
├── AudioSystem (Music & SFX)
└── LocalizationSystem (JSON translations)
```

### Localization JSON Format
```json
{
  "language": "en_US",
  "language_name": "English",
  "entries": [
    {"Key": "settings.audio", "Value": "Audio Settings"}
  ]
}
```

## Dependencies

| Package | Version | Required |
| ------- | ------- | -------- |
| Unity | 2021.3+ | Yes |
| Mirror Networking | Latest | Yes |
| Steamworks.NET | Latest | Yes |
| Dissonance Voice Chat | Latest | Yes |
| TextMeshPro | Built-in | Yes |

## Component Reference

| Script | Purpose |
| ------ | ------- |
| GameManager | Core manager singleton |
| SettingsSystem | Settings with persistence |
| AudioSystem | Audio playback control |
| LocalizationSystem | Multi-language support |
| SteamLobby | Steam lobby management |
| CustomNetworkManager | Mirror networking |
| PlayerMovement | Character movement |
| RotationCamera | FPS camera control |

## Deployment

To build for Steam:

```bash
1. Set Steam App ID in steam_appid.txt
2. File > Build Settings > Platform: PC
3. Build and upload to Steam
```

## Contributing

Contributions are always welcome!

1. Fork the project
2. Create your feature branch
3. Commit your changes
4. Push to the branch
5. Open a Pull Request

Please ensure your code follows Unity C# conventions.

## Acknowledgements

- [Mirror Networking](https://github.com/vis2k/Mirror) - Network synchronization
- [Steamworks.NET](https://github.com/rlabrecque/Steamworks.NET) - Steam integration
- [Unity Technologies](https://unity.com/) - Game engine
- [Dissonance Voice](https://assetstore.unity.com/packages/tools/audio/dissonance-voice-chat-70078) - Voice Chat

## License

[MIT](https://choosealicense.com/licenses/mit/)

## Support

For issues or questions, please open an issue in the GitHub repository.

## Appendix

### Key Systems Overview

**Core Systems:** GameManager handles SettingsSystem, AudioSystem, and LocalizationSystem as a persistent singleton across scenes.

**Multiplayer:** SteamLobby integrates with CustomNetworkManager to provide Steam-based lobby creation, discovery, and player synchronization via Mirror.

**UI Animation:** PanelUIAnimator, ButtonTransitions, and DoubleClickTransitions provide complete panel management with fade-in effects and visual feedback.

**Settings:** Complete audio, graphics, and control settings with automatic saving to PlayerPrefs and event-driven updates.

### Known Limitations

- Requires Steam client for multiplayer
- Maximum 60 lobbies in list (Steam API limit)
- LocalizationSystem loads full language file to memory

# 

# __Thanks for reading__
