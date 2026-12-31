# 3d-unity-simui

The screens of a business simulator, built in code on `3d-unity-ui`. Everything is placed from the top left corner in units of a screen that is 1080 units high.

### Install

In Unity open Window > Package Manager > + > Add package from git URL and enter the URL with the version tag:

```text
https://github.com/IT-Kamianets/3d-unity-simui.git#v<version>
```

or add it to `Packages/manifest.json` of the game (pin a tag, never a branch):

```json
{
  "dependencies": {
    "com.itkamianets.3d-unity-simui": "https://github.com/IT-Kamianets/3d-unity-simui.git#v0.1.0"
  }
}
```

The versions are listed on the [releases page](https://github.com/IT-Kamianets/3d-unity-simui/releases) with their changelog. Unity needs 6000.7 or newer.

### Logic

- `UiKit`: cards, buttons, texts, one line to type in, stars, and money, clock and durations as text. `UiKit.Colours` are the colours of the game, `UiKit.Currency` its money.
- `CrmLook`, `CrmTheme`, `IProgramLook`: inside `kit.Crm(true, ...)` the same kit draws in the colours of a program that the business uses, with its logo and thin icons.
- `Tablet` and `Phone`: a device in the hand with a status bar and apps. An app is a name (`"Rooms"`); its icon comes from `CrmLook.AddIcon`.
- `Floaters`: money that rises, names above people, and the banner at the end of a day.
- `CameraPad`: drag and pinch for the overhead camera. `TypingGuard`: letters go into the field, not to the camera.

### Status

Used by Coffee Shop Business Simulator.
