# Helper Extensions for Unity

Helper Extensions is a Unity package of runtime helpers, UI components, diagnostics, versioning support, and editor utilities.

## Contents

- [Installation](Installation.md)
- [Tools at a glance](#tools-at-a-glance)
- [Runtime and UI tools](#runtime-and-ui-tools)
- [Utilities and diagnostics](#utilities-and-diagnostics)
- [Versioning](#versioning)
- [Editor tools](#editor-tools)
- [Namespaces and dependencies](#namespaces-and-dependencies)

## Tools at a glance

| Area | Tool | What it does |
| --- | --- | --- |
| UI | [ButtonFeedback](#buttonfeedback) | Adds hover, click, toggle, sprite, and scale feedback to a UI Button. |
| UI | [LoadingCircleAnimation](#loadingcircleanimation) | Rotates a UI loading indicator. |
| UI | [TextScroller](#textscroller) | Seamlessly scrolls overflowing TextMeshPro UI text. |
| UI | [UIPanelBackerCube](#uipanelbackercube) | Adds a synchronized 3D backing cube to a world-space UI panel. |
| UI | [ScrollRectController](#scrollrectcontroller) | Scrolls a `ScrollRect` to reveal or center a target item. |
| Runtime | [DelayedCallUtility](#delayedcallutility) | Runs a cancellable callback after seconds or frames. |
| Runtime | [LatestOnlyAsyncGate](#latestonlyasyncgate) | Serializes async work and drops superseded pending requests. |
| Runtime | [Main-thread dispatchers](#main-thread-dispatchers) | Queues work from background threads to Unity's main thread. |
| Runtime | [MyGameObjectPool](#mygameobjectpool) | Reuses prefab instances with Unity's object pool. |
| Runtime | [Singleton](#singletont) | Base class for scene-aware MonoBehaviour singletons. |
| Runtime | [SpriteCombiner](#spritecombiner) | Merges sprites into a newly created sprite. |
| Utility | [ExtensionMethods](#extensionmethods) | Common numeric, geometry, text, time, and Unity extensions. |
| Utility | [ObjectComparer](#objectcomparer) | Returns shallow or deep field-level differences between objects. |
| Utility | [ProfilerMark](#profilermark) | Creates cached Unity profiler markers with timing logs. |
| Utility | [GLDraw](#gldraw) | Draws immediate-mode debug lines, cubes, and spheres. |
| Versioning | [Versioning Tool](#versioning-tool) | Manages alpha, beta, RC, and release bundle versions in the editor. |
| Versioning | [VersionSettings and VersionChecker](#versionsettings-and-versionchecker) | Stores version policy and validates build compatibility. |
| Versioning | [SemVer](#semver) | Parses and compares the supported semantic-version format. |
| Editor | [Component Comparer](#component-comparer) | Compares serialized component values on two GameObjects. |
| Editor | [Ground Objects](#ground-objects) | Grounds selected objects using scene raycasts. |
| Editor | [Random Transform](#random-transform) | Randomizes selected objects' transform values. |
| Editor | [Set Children Rendering Layer Mask](#set-children-rendering-layer-mask) | Applies a rendering layer mask to child MeshRenderers. |

## Runtime and UI tools

---

### ButtonFeedback

`ButtonFeedback` is an Inspector-driven replacement for a button's usual visual state handling. Attach it to a GameObject with a `UnityEngine.UI.Button`; it requires a default sprite and automatically uses that Button's Image. Add the script early in **Project Settings > Script Execution Order** (the source recommends `-20`) so its click-listener ordering is established before normal use.

#### Inspector setup

1. Add `ButtonFeedback` to the Button GameObject and assign **Default Sprite**.
2. Choose sprite swapping or an additive GameObject for hover and click feedback.
3. Enable **Is Toggle** only for buttons that should retain their clicked state. Give related toggle buttons the same **Group ID**.
4. Optionally enable the **Animation** foldout and configure scale feedback.

The component reorders the Button's `onClick` listeners at runtime so its own state update runs first. Existing callbacks still run, but Unity does not display those reordered callbacks in the Inspector during Play mode.

| Inspector field | Use it for |
| --- | --- |
| **Group ID** | A non-empty matching value makes toggle buttons mutually exclusive. Leave empty for independent buttons. |
| **Alpha Hit Test Minimum Threshold** | Pixel-accurate Image raycasts. A higher value requires more opaque pixels. The source sprite needs Read/Write enabled and must not be atlased. |
| **Default Sprite** | The normal Button image; required. |
| **Is Hover Additive** | Select whether hover swaps to **Hovered Sprite** or activates **Hovered Additive**—typically an outline child object. |
| **Hovered Sprite / Hovered Additive** | The visual used while the pointer is over the button. The relevant field depends on **Is Hover Additive**. |
| **Vibrate On Hover** | Intended hook for controller vibration on hover; the current `Vibrate` implementation has no behavior. |
| **Alternate Hover Text** | Temporarily replaces a child `TextMeshProUGUI` value while hovered. Leave empty to keep the original text. |
| **Is Clicked Additive** | Select whether clicked/selected state swaps to **Clicked Sprite** or activates **Clicked Additive**. |
| **Clicked Sprite / Clicked Additive** | The visual used for the clicked state. |
| **Is Toggle** | Keeps the clicked state until toggled off or changed by another button in its group. |
| **Selected By Default** | Starts a toggle button selected. |
| **Disable Deselect** | Prevents a selected toggle from deselecting itself; another button in the same group must replace it. |
| **Animation > Scale On Hover** | Enables LeanTween scale animation. Set duration, delay, scale amount, enter/exit easing, additive-object scaling, and child objects to exclude. |

#### Group ID: toggle groups

**Group ID** turns related toggle buttons into a radio-button-style group. Every `ButtonFeedback` with the same non-empty value belongs to the same group: when one is selected, the component automatically returns every other member of that group to its default state. Group IDs are exact text matches, so `Difficulty`, `difficulty`, and `Difficulty ` are separate groups.

Example: create three difficulty buttons, enable **Is Toggle** on each, and set their **Group ID** to `Difficulty`. Clicking **Normal** selects it and deselects **Easy** and **Hard**. If **Disable Deselect** is off, clicking **Normal** again deselects it; turn it on when one option must always remain selected. Use **Selected By Default** on exactly one member to choose the initial option.

Leave **Group ID** empty for an independent button. This is appropriate for a standalone toggle such as “Mute”, or for a normal click button that should not influence any other button.

#### Optional code interaction

```csharp
using HelperExtensions;

var feedback = playButton.GetComponent<ButtonFeedback>();
feedback.ButtonClicked += StartGame;
feedback.SetButtonClicked();       // Select it programmatically.
feedback.SetButtonInteractableTo(false);
ButtonFeedback.ResetGroupID(feedback); // Reset its toggle group.
```

---

### LoadingCircleAnimation

Attach this to the filled child Image of a radial loading-circle UI. It rotates the object's `RectTransform` every frame; set `Rotate Speed` in the Inspector.

**Editor setup:** Create an Image for the background, add a child Image for the progress ring, set the child Image Type to **Filled** with **Radial 360**, then add `LoadingCircleAnimation` to that child. **Rotate Speed** controls degrees per second; use a negative value for the opposite direction.

---

### TextScroller

Attach to a `TextMeshProUGUI` under a viewport `RectTransform`. The component turns wrapping off, duplicates the text when necessary, and scrolls the two copies continuously. Use an Image and Mask on the parent viewport, then set speed, padding, and optional maximum container width in the Inspector.

**Editor setup:** Create an Image as the viewport, disable its Raycast Target, add a `Mask` and disable **Show Mask Graphic**. Add a child with `TextMeshProUGUI` and `TextScroller`. Set **Scroll Speed** and **Padding**. Enable **Override Container Width** only when the actual viewport width changes and provide its maximum width. It automatically starts and stops scrolling as the text becomes too wide or fits.

---

### UIPanelBackerCube

Use this on a world-space UI object with both `RectTransform` and `Image`. It creates or reuses a `_PanelThicknessCube` child, keeps it behind the panel, and syncs its dimensions, color, and selected material controls in edit and play mode.

**Editor setup:** Add the component to the panel, then set **Thickness Z** and **Back Gap** for depth placement. Optionally assign **Cube Material Override**, enable **Match Image Alpha**, and tune metallic/specular values if the material supports them. The generated child name can be changed under **Child Settings**. It normally resynchronizes itself; call `ForceResync()` from code only after changing related UI properties at runtime.

---

### ScrollRectController

`ScrollRectController` scrolls vertically or horizontally to make a target `RectTransform` visible or centered. It can animate the move with an optional curve. Call `ValidateScrollRect` during setup to log anchor and pivot warnings.

```csharp
using SAMI.ARMissionPlanning.Helpers;

ScrollRectController.ValidateScrollRect(scrollRect, selectedItem);
ScrollRectController.ScrollToButton(scrollRect, selectedItem,
    centerItem: true, animated: true, speed: 10f);
```

## Utilities and diagnostics

---

### DelayedCallUtility

Schedules a callback through a persistent runner object. The returned handle can cancel the callback before it executes; the callback is not tied to the lifecycle of the requesting component.

```csharp
using HelperExtensions;

var handle = DelayedCallUtility.DelayCall(ShowTooltip, 0.5f);
DelayedCallUtility.DelayCallByFrame(RefreshLayout, 2);
handle.Cancel();
```

---

### LatestOnlyAsyncGate

Use this for expensive async work where stale queued requests should never run—such as a search field. It does not cancel a request that is already executing. `SingleLatest` retains one latest request globally; `OnePerCaller` retains one latest request per key.

```csharp
using HelperExtensions;

var gate = new LatestOnlyAsyncGate<string, string, string>(
    async (_, query) => await SearchAsync(query), PendingMode.SingleLatest);
string result = await gate.Request("search", input.text);
```

---

### Main-thread dispatchers

Both dispatchers execute queued actions on Unity's next `Update`. Prefer `MainThreadDispatcher` for new code; it is initialized automatically through its singleton base. `UnityMainThreadDispatcher` remains available when you want an explicitly created persistent dispatcher.

```csharp
using HelperExtensions;

MainThreadDispatcher.Instance.RunOnMainThread(() => label.text = "Complete");
UnityMainThreadDispatcher.Instance().Enqueue(() => Debug.Log("On Unity thread"));
```

---

### MyGameObjectPool

Wraps `UnityEngine.Pool.ObjectPool<GameObject>` for a prefab and parent transform. Taken objects are activated; released objects are deactivated. It also provides queries and bulk release methods for the objects it created.

```csharp
using HelperExtensions;

var pool = new MyGameObjectPool(bulletPrefab, bulletParent);
GameObject bullet = pool.GetObject(MyGameObjectPool.SiblingSort.SetAsLastSibling);
bullet.transform.position = muzzle.position;
pool.ReleaseObject(bullet);
```

---

### Singleton<T>

Derive a MonoBehaviour from `Singleton<T>` to expose a single `Instance`. The base first finds an existing instance, then creates one unless `AllowAutoCreation` is overridden to return `false`. Call `InitializeSingleton` in the derived class lifecycle method.

```csharp
using HelperExtensions;

public sealed class AudioService : Singleton<AudioService>
{
    protected override bool AllowAutoCreation => false;
    private void Awake() => InitializeSingleton(persistent: true);
}
```

---

### SpriteCombiner

Combines an ordered array of sprites into a new runtime `Sprite`. Source textures must be readable. Pass `forceColorToWhite: true` to preserve alpha while whitening source color.

```csharp
using HelperExtensions;

Sprite composite = SpriteCombiner.CombineSprites(new[] { background, icon });
image.sprite = composite;
```

---

### ExtensionMethods

`HelperExtensions.ExtensionMethods` supplies concise helpers. The full API is grouped here so it remains easy to discover:

| Group | Methods |
| --- | --- |
| Numbers | `Remap`; `IsNumberInRange` for `float`, `int`, and `double`. |
| Unity objects | `MonoBehaviour.Invoke`; `GameObject.SetLayerRecursively`; `Transform.SetLocalEulerAnglesY`; `Vector3ToString`. |
| Vectors and paths | `CalculateLineLength`; `DistanceXZ`; `DirectionInXZ`; `PerpendicularDirectionXZ`; `RotateDirection`; `GetCenterPosition`; `OffsetLine`; `GetRotationAround`. |
| Strings and colors | `ParseEnum<T>`; `AddSpaceBeforeCapitals`; `HexToColor`; `InsertBreaks`; `ToSafeFileName`. |
| Miscellaneous | `Guid.IsEmpty`; `SetPrivateField`; `DateTime.IsWithinSecondsFrom`; `DateTime.IsWithinSecondsFromNow`. |

`SetPrivateField` is a reflection escape hatch and should be used sparingly.

> **Current implementation note:** `HexToColor` is intended to parse `#RRGGBB`/`#RRGGBBAA` values, but the current implementation removes two characters after `#` before parsing. Verify its output with your required palette before relying on it.

```csharp
using HelperExtensions;

float health01 = health.Remap(0f, 100f, 0f, 1f);
bool nearby = player.position.DistanceXZ(target.position) < 5f;
root.SetLayerRecursively("UI");
Color accent = ExtensionMethods.HexToColor("#32B8FF");
string fileName = title.ToSafeFileName();
```

---

### ObjectComparer

Compares two non-null instances of the same type. `GetDifferences` compares top-level fields, while `GetDifferencesDeep` recursively reports field paths through nested objects and collections. Serialized private fields are always considered; `comparePrivate` includes all private fields. Results map a field path to old and new values.

```csharp
using HelperExtensions;

var differences = ObjectComparer.GetDifferencesDeep(before, after, comparePrivate: false);
foreach (var (path, values) in differences)
    Debug.Log($"{path}: {values.oldValue} -> {values.newValue}");
```

---

### ProfilerMark

Creates and caches Unity profiler markers by name, while also logging elapsed milliseconds when a marker ends. Choose one of the following matching patterns; do not leave a `Begin` without its corresponding `End`.

| Pattern | When to use it |
| --- | --- |
| `Begin` / `End` | A sample spans several statements, branches, or callbacks that make a `using` scope inconvenient. |
| `Scope` | The normal choice for a contiguous code block; disposal always closes the marker. |

```csharp
using HelperExtensions;

// Explicit begin/end.
ProfilerMark.Begin("Load player inventory");
LoadInventory();
ProfilerMark.End("Load player inventory");

// Scoped form.
using (ProfilerMark.Scope("Rebuild navigation"))
    RebuildNavigation();
```

---

### GLDraw

`GLDraw` is a runtime, world-space visualization helper. It uses Unity's immediate-mode GL API to render outlines, so it is useful for diagnostics such as connections, bounds, radii, target areas, and navigation paths. It is not a replacement for Gizmos or regular scene geometry.

Call it from a rendering callback such as `OnRenderObject` or `OnPostRender`; calls made only from `Update` have no visible result. Every shape supports a color, opacity, and optional pulsing alpha. Sphere segment count controls smoothness.

| Shape | Direct method | Batched method | Description |
| --- | --- | --- | --- |
| Line | `DrawLine` | `AddLineToBatch` | A world-space segment between two positions. |
| Wire cube | `DrawCube` | `AddCubeToBatch` | An outlined box from a center and size. |
| Wire sphere | `DrawSphere` | `AddSphereToBatch` | A latitude/longitude wire sphere from a center and radius. |

Use direct methods for a few shapes. For many shapes in one callback, call `BeginBatch`, add any combination of lines, cubes, and spheres, then call `EndBatch` once.

```csharp
using HelperExtensions;

void OnPostRender()
{
    // One direct shape.
    GLDraw.DrawCube(transform.position, new Vector3(2f, 1f, 2f), Color.cyan);

    // Many shapes in one batch.
    GLDraw.BeginBatch();
    GLDraw.AddLineToBatch(transform.position, target.position, Color.cyan, pulse: true);
    GLDraw.AddCubeToBatch(target.position, Vector3.one, Color.magenta, opacity: 0.5f);
    GLDraw.AddSphereToBatch(target.position, 0.5f, Color.yellow);
    GLDraw.EndBatch();
}
```

## Versioning

---

### Versioning Tool

The editor tool manages `PlayerSettings.bundleVersion` in the format `Major.Minor.Patch[-alpha.N|-beta.N|-rc.N]`.

1. Set the base version in **Project Settings > Player > Version** (for example, `1.4.0`).
2. Enable **Tools > Versioning Tool > Enable Versioning Tool**. The tool creates `Assets/Resources/VersionSettings.asset` if it does not exist.
3. Select **Alpha Version**, **Beta Version**, **Release Candidate Version**, or **Release Version** from the same menu. Re-selecting a prerelease command increments that stream's counter.
4. Change the base version when beginning a new release line; the tool detects it and resets prerelease counters.

Selecting alpha, beta, or RC writes `1.4.0-alpha.1`, `1.4.0-beta.1`, or `1.4.0-rc.1` respectively, and resets the other prerelease counters. Release restores the bare base version and resets all counters. The counters and enabled states are stored in Unity `EditorPrefs`, so they are editor-local.

**Product name option.** After enabling the tool, use **Enable Rename Product Name** to opt in to automatic product-name changes. The name becomes the `Base Product Name` from `VersionSettings` followed by the version with dots replaced by underscores, such as `My Game(1_4_0-beta_1)`. Do not manually include a version in the base product name.

The public API is editor-only and can be used by custom build tooling:

```csharp
#if UNITY_EDITOR
using HelperExtensions;

string version = VersioningTool.SetBetaVersion();
#endif
```

---

### VersionSettings and VersionChecker

`VersionSettings` is a Resources-loaded ScriptableObject used by the versioning tool. Its `minimumRequiredVersion` is checked against `Application.version`; `buildVersion` is synchronized to `PlayerSettings.bundleVersion` in the editor. Use `VersionChecker` to validate a format or current build compatibility.

```csharp
using HelperExtensions;

if (!VersionChecker.IsValidVersion(candidateVersion))
    throw new System.ArgumentException("Use Major.Minor.Patch[-Label.Number]");

bool compatible = VersionChecker.IsBuildValid();
```

---

### SemVer

`SemVer` is a global (no-namespace) class that parses the format used by the versioning system and orders alpha < beta < rc < release.

```csharp
var released = new SemVer("1.4.0");
var candidate = new SemVer("1.4.0-rc.2");
bool isNewer = released.CompareTo(candidate) > 0;
```

## Editor tools

---

### Component Comparer

Open **Tools > Helper Extensions > Component Comparer**, assign two GameObjects, then select **Compare Components**. It compares components of matching types and reports different serializable fields, properties, and collection values. This is an inspection tool only; it does not modify either object.

---

### Ground Objects

Open **Tools > Helper Extensions > Transform Manipulation > Ground Objects**. Add the objects to ground, choose the ground layers and raycast settings, then run the operation. Use it to place objects against colliders below them while preserving the rest of their transform.

---

### Random Transform

Open **Tools > Helper Extensions > Transform Manipulation > Random Transform**. Select objects, enable the position, rotation, and/or scale axes you want randomized, set each range, then apply. This is designed for scattering scene objects; review the selected targets and ranges before applying the change.

---

### Set Children Rendering Layer Mask

Open **Tools > Set Children Rendering Layer Mask**. Assign a root GameObject, select the desired Rendering Layer Mask, and apply it. Every child `MeshRenderer` receives the selected rendering layer mask.

## Namespaces and dependencies

Most runtime APIs use `HelperExtensions`. Current source exceptions are `SemVer` (global namespace), `ScrollRectController` (`SAMI.ARMissionPlanning.Helpers`), and several editor-window source files under the legacy `HelperExtentions` namespace. See [Installation](Installation.md) for setup.

The package targets Unity 6000.1 and references UGUI, MyBox, TextMesh Pro, and LeanTween. `ButtonFeedback` uses MyBox attributes, TextMesh Pro, and LeanTween; `TextScroller` uses MyBox and TextMesh Pro.
