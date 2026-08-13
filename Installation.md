# Installation

Return to the [Helper Extensions reference](README.md).

## Prerequisites

Install these dependencies before adding the package.

### 1. MyBox

1. In Unity, open **Window > Package Manager**.
2. Select **+ > Add package from Git URL...**.
3. Enter `https://github.com/Deadcows/MyBox.git`.

### 2. LeanTween

1. Install [LeanTween](https://assetstore.unity.com/packages/tools/animation/leantween-3595) from the Unity Asset Store.
2. In LeanTween's imported folder, create an Assembly Definition named `LeanTween.asmdef`.
3. Its minimal content must be:

```json
{
  "name": "LeanTween"
}
```

### 3. TextMesh Pro Essentials

Import TextMesh Pro Essentials when Unity asks, or use **Window > TextMeshPro > Import TMP Essential Resources**.

## Install Helper Extensions

1. Open **Window > Package Manager**.
2. Select **+ > Add package from Git URL...**.
3. Enter the package Git URL:

```text
https://github.com/SamiBakhsh/HelperExtentions.git
```

The repository is private, so Git must have access to the required credentials or personal access token.

## Verify setup

- Confirm MyBox and LeanTween are installed.
- Confirm LeanTween has an assembly definition named `LeanTween`.
- Confirm TextMesh Pro Essentials are imported.
- Open the Unity **Tools** menu and verify the Helper Extensions and Versioning Tool entries appear.
