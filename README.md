# Helper Extensions for Unity

A collection of useful helper scripts designed to enhance your Unity projects.

> ⚠️ Before installing this package, please complete the following setup steps.

---

## 📦 Prerequisites

To use this package successfully, install and configure the following:

---

### 1. ✅ Install MyBox (GitHub)

This package depends on [MyBox](https://github.com/Deadcows/MyBox.git).

#### Steps:
1. In Unity, open **Window → Package Manager**.
2. Click the **+** button (top left).
3. Select **Add package from Git URL...**
4. Paste the following:
   ```
   https://github.com/Deadcows/MyBox.git
   ```

---

### 2. ✅ Install LeanTween (Asset Store)

This package uses [LeanTween](https://assetstore.unity.com/packages/tools/animation/leantween-3595) for animation.

#### Steps:
1. Open Unity.
2. Go to **Window → Asset Store**.
3. Search for **"LeanTween"**.
4. Download and import it into your project.

---

### 3. ✅ Create Assembly Definition for LeanTween

To make LeanTween usable with this package, create an Assembly Definition for LeanTween:

#### Steps:
1. Go to the folder where LeanTween was imported (e.g., `Assets/LeanTween`).
2. Right-click → **Create → Scripting → Assembly Definition**.
3. Name it:
   ```
   LeanTween.asmdef
   ```
4. Ensure the content looks like:
   ```json
   {
     "name": "LeanTween"
   }
   ```

---

## 📥 Installing This Package

Once the dependencies are ready:

1. Open **Window → Package Manager**.
2. Click **+** → **Add package from Git URL...**
3. Enter your GitHub URL:
   ```
   https://github.com/SamiBakhsh/HelperExtentions.git
   ```

> You will need a private access tokin found in Sami Bakhsh Drive

---

## ✅ You're All Set!

The Helper Extensions package should now work smoothly.

If you face issues:
- Confirm MyBox and LeanTween are correctly installed.
- Confirm LeanTween has a proper `.asmdef` file named **LeanTween**.
- Improted Text Mesh Pro Essentials.

Enjoy coding!
