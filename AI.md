# AI.md: 3d-unity-simui (for coding agents)

`com.itkamianets.3d-unity-simui`: namespace and assembly `ITKamianets.Engine.SimUi`. Unity 6000.7. No rules and no words of one game.

| File | Public API |
| --- | --- |
| `Runtime/UiKit.cs` | `UiKit` (instance: `Card`, `Text`, `Raw`, `Button`, `Input`, `Picture`, `Stripe`, `Crm`, `Program`; static: `Colours`, `Currency`, `Money`, `Signed`, `Whole`, `Clock`, `Stopwatch`, `Duration`, `SetState`, `Star`, `Arrow`) |
| `Runtime/UiColours.cs` | `UiColours`: the colours of the screens of the game |
| `Runtime/CrmLook.cs` | `CrmLook` (`Use`, colours, `Icon`, `AddIcon`, `Stat`, `Pill`, `Progress`, `Header`) |
| `Runtime/CrmTheme.cs` | `CrmTheme`, `IProgramLook` (`Name`, `Logo`, `Theme`) |
| `Runtime/HandDevice.cs` | `HandDevice`, `Tablet`, `Phone` |
| `Runtime/Floaters.cs` | `Floaters`, `NameTag` |
| `Runtime/CameraPad.cs`, `Runtime/TypingGuard.cs` | components |
| `Runtime/SimUiTexts.cs` | `SimUiTexts.Ukrainian`: give it to `Say.Begin` after the book of the game |

## Usage rules

- `Text` and `Button` translate what they get. Use `Raw` for names that a player typed.
- The colours of the game that a page uses must be those of `UiKit.Colours`: inside of a program `CrmLook` puts the colour of the program in the place of each one, and it finds them by their value.
- Set `UiKit.Colours` and `UiKit.Currency` before the first screen.

## Traps

- Buttons that belong to the game (`Put away`) never stand on the screen of a device.
- `Logo` is a path in `Resources`; without one no logo is drawn.
- Letters on `Primary` and `Danger` are white: both have to be dark enough.
