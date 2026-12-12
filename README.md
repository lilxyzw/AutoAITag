# AutoAITag

An editor extension that pre-selects the **AI Usage** tags and fills in the **AI Usage Details** text in the
VRChat SDK Control Panel (`VRChat SDK ▸ Show Control Panel ▸ Content`), so you don't have to tick the same boxes
and retype the same text for every world.

It only fills the values in, once per world load. You can still change them by hand afterwards, and the SDK
itself draws the UI — no panel widgets are scraped or polled.

## Requirements

- VRChat Worlds SDK **3.10.7** or newer (`com.vrchat.base` + `com.vrchat.worlds`)
- **Unity 2022.3** — the SDK is still on Unity 2022.3
- Nothing to install: it uses the `0Harmony.dll` (2.0.5) that already ships inside `com.vrchat.base`

## Install

1. Download `jp.lilxyzw.autoaitag-x.x.x.unitypackage` (`x.x.x` is the release version).
2. In Unity, open `Assets ▸ Import Package ▸ Custom Package…`, pick the file and press **Import**
   (dragging the `.unitypackage` into the Project window works too).

The package contains no dependencies — it compiles against the VRChat SDK assemblies and Harmony that are
already in your project. Once the import has finished compiling, `Edit ▸ Preferences ▸ Auto AI Tag` shows up.

## Usage

1. `Edit ▸ Preferences ▸ Auto AI Tag` (under the **User** tab).
2. Tick the tags you want applied: **AI Assets**, **AI Code**, **Other AI**, or **No AI**. Optionally type the
   **AI Usage Details** text.
3. Open the Control Panel. The selection is applied as soon as the world's Content information has loaded.

Notes:

- Settings are stored per user in Unity's preferences folder and are therefore shared across all your projects:
  `<AppData>\Unity\Editor-5.x\Preferences\AutoAITag\Settings.asset`
- **No AI** is exclusive: when it is ticked it is applied on its own, matching the SDK's own behaviour.
- Untick all four boxes to switch the extension off; nothing is changed in that case.
- The selection is applied once per content load, so a manual change you make in the panel is left alone. This
  also covers the case where the world was uploaded by an older SDK: the extension then applies its settings and
  saves them, which unlocks the upload button.
- **Existing worlds:** uploading a new build does not change a world's tags. The tags have to be saved with
  **Save Changes** in the panel — the SDK will not upload until you do.
- **AI Usage Details:** type the text you want used into the *AI Usage Details* box in Preferences and it is
  filled in together with the tags. Leave it empty and the field is left untouched, so a description you wrote
  for an existing world survives. The text is trimmed, cut at 512 characters (the limit the panel itself allows)
  and put on a single line, because the panel's field is a single-line one. When **No AI** is applied the text is
  cleared, exactly as in the panel itself.

## Background: AI usage disclosure (SDK 3.10.7)

Since [SDK release 3.10.7](https://creators.vrchat.com/releases/release-3-10-7/), a world cannot be uploaded
from the SDK Control Panel without an AI usage selection. The options and tags, as defined by
[VRChat's AI Usage Disclosure](https://creators.vrchat.com/worlds/ai-usage-disclosure) page:

| Panel option | Tag | Meaning |
| --- | --- | --- |
| AI Assets | `ai_assets` | Visuals or audio made with generative AI: textures, models, skyboxes, thumbnails, music, voice |
| AI Code | `ai_code` | Scripts or shaders written with AI assistance |
| Other AI | `ai_other` | Anything else: translations, in-world text, testing, AI-made editor tools |
| No AI | `ai_none` | No generative AI was used. Cannot be combined with the others |

The optional **AI Usage Details** field (up to 512 characters) is shown on your world page next to the tags.
It is hidden and cleared when **No AI** is selected.

## Which tags should you pick?

In practice, most VRChat worlds should carry all three AI tags. Before unticking anything, consider:

- **AI Assets is almost always needed.** Lightmap baking runs a denoiser, and denoisers are AI-based:
  [Blender's Denoise node](https://docs.blender.org/manual/en/5.3/compositing/types/filter/denoise.html) and
  Unity's [denoiser used by the Progressive Lightmapper and the HDRP Path Tracer](https://docs.unity3d.com/Packages/com.unity.rendering.denoising@1.0/manual/index.html)
  (NVIDIA OptiX and Intel Open Image Denoise) are both neural-network based. On top of that, the image
  generation models that are mainstream today are diffusion models, and a diffusion model *is* a denoiser —
  it repeatedly denoises noise guided by a prompt — so a "denoised" image cannot be told apart from a
  "generated" one in the first place. And you cannot realistically guarantee that assets you bought or
  downloaded years ago contain no AI output: leaving `ai_assets` off amounts to claiming that every model,
  texture and sound in your world was made by you, from scratch.
- **AI Code is almost always needed.** Shaders and Udon/UdonSharp scripts are commonly written with AI
  assistance now. This tool itself was developed with AI assistance.
- **Other AI is almost always needed.** Helper tools used while building a world, translation of in-world text,
  testing, and AI-made editor tools all fall under this option — and AI was very likely involved in the
  development of Unity itself, which every project uses.
- **No AI** should only be picked if you are confident that none of the above applies to your world.

These tags are a disclosure shown on your world page, not a certification of your workflow. When in doubt,
disclose and use **AI Usage Details** to describe what you did. This README is not legal or policy advice —
read [VRChat's own documentation](https://creators.vrchat.com/worlds/ai-usage-disclosure).

## How it works

Two Harmony patches on `VRC.SDK3.Editor.VRCSdkControlPanelWorldBuilder`:

- `CreateContentInfoGUI` (prefix) — marks that a world's content information is being loaded.
- `RefreshAiUsageFields` (prefix) — once per load, replaces the `ai_*` entries of the private `_worldData.Tags`
  list with the configured tags and writes the configured details text to `_worldData.AiDisclosure`. The SDK then
  repaints the four toggles and the details field from that data. For a world that has not been uploaded yet the
  text is mirrored into `WorldBuilderSessionState`, which is where the panel keeps new worlds until they are built.

Settings live in a `ScriptableSingleton<T>` marked with `[FilePath(..., Location.PreferencesFolder)]`.

## Limitations

- **Worlds only.** The Avatar SDK has no AI usage section as of 3.10.7.
- **Scripted / CI uploads are not covered** (`BuildAndUpload`, `UploadLastBuild`). Set the tags yourself in
  `VRCWorld.Tags` and the details text in `VRCWorld.AiDisclosure`, or use `VRCApi.UpdateWorldInfo` for existing
  worlds. From SDK 3.11.0 onwards a missing selection fails those uploads with an `AiUsageException`.
- The patches rely on SDK internals (two method names and the private `_worldData` / `_isNewWorld` fields). If
  VRChat renames them, the extension logs an error when the editor starts and stops working — update
  `AutoAITagApplier.cs`.
- Tested against SDK 3.10.7 and Unity 2022.3.22.
