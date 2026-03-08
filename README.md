# Inspector Headers

Globally styles all Inspector component headers with custom background colors and font styling.

## Installation

**Via Git URL (recommended):**

Add this line to your project's `Packages/manifest.json`:
```json
"com.finalnailstudio.inspectorheaders": "https://github.com/Final-Nail-Studio/inspector-headers.git"
```

Or in Unity: **Window > Package Manager > + > Add package from git URL** and enter:
```
https://github.com/Final-Nail-Studio/inspector-headers.git
```

**Manual:**

Copy or clone this package into your project's `Packages/` directory so the path is `Packages/com.finalnailstudio.inspectorheaders/`.

## Usage

Open **Tools > Inspector Headers > Settings** to configure:

| Setting | Description |
|---------|-------------|
| **Enabled** | Toggle the header styling on/off |
| **Header Tint** | Color overlay applied to all component headers (use alpha to control intensity) |
| **Font Style** | Normal, Bold, Italic, or Bold+Italic |
| **Font Size** | Custom font size (0 = Unity's default) |

Changes apply immediately to all component headers in the Inspector — Transform, Rigidbody, custom scripts, everything.

## Settings Storage

Settings are stored in `ProjectSettings/InspectorHeadersSettings.json`. Commit this file to version control so the team shares the same styling.

## Compatibility

- Unity 2021.3 and later
- Dark and light editor themes
- Compatible with other Inspector plugins (Odin, etc.)

## License

MIT — see [LICENSE.md](LICENSE.md)
