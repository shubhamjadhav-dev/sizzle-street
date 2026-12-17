# Unity guide for complete beginners

This guide takes you from "never opened Unity" to **playing Sizzle Street on your computer** (and then on your Android phone).
It takes about 1–2 hours, mostly waiting for downloads. You don't need to write any code.

> **What you'll see:** the real game with its own art: a street kitchen, customers, coins, stars and upgrades. The first Play opens a short tutorial, and there is sound and music.

---

## Words you'll meet

| Word | What it means |
|---|---|
| **Unity Hub** | A launcher app. It installs Unity versions and opens your projects. |
| **Unity Editor** | The actual program where you build the game. |
| **Project** | A folder with everything for one game. Ours will be `sizzle-street/unity`. |
| **Package** | A bundle of code you add to a project. Our game code is a package in `sizzle-street/src`. |
| **Play mode** | Pressing ▶ runs the game *inside* the Editor so you can test it. Press ▶ again to stop. |
| **Console** | Unity's message window. **Red lines = errors.** If something breaks, look here first. |
| **Build** | Turning the project into a real app (`.apk`/`.aab` for Android) you can install on a phone. |

---

## Step 1 — Get the code onto your computer (GitHub Desktop)

1. Install **GitHub Desktop**: https://desktop.github.com and sign in with your GitHub account.
2. **File → Clone repository → GitHub.com** tab → pick `shubhamjadhav-dev/sizzle-street` → choose a folder you'll remember
   (e.g. `Documents/GitHub/sizzle-street`) → **Clone**.
3. Check the top bar says **Current branch: main**.

---

## Step 2 — Install Unity

1. Install **Unity Hub**: https://unity.com/download
2. Open Unity Hub and **sign in** (create a free Unity ID if needed).
   It will offer a **Unity Personal** license, which is free. Check Unity's current terms for the revenue limit; small studios are normally within it.
3. In Unity Hub go to **Installs → Install Editor**. Pick the newest version marked **LTS** (Long Term Support, e.g. *Unity 6 LTS*).
4. When it asks for **modules**, tick:
   - ✅ **Android Build Support** (and under it ✅ *OpenJDK* and ✅ *Android SDK & NDK Tools*)
   - ✅ **iOS Build Support**, *only if you're on a Mac* (iPhone builds need a Mac with Xcode)
   - ✅ **Visual Studio** (Windows) if offered. It's the code editor; nice to have.
5. Click **Install** and wait (it's several GB; 20–60 minutes is normal).

---

## Step 3 — Create the Unity project inside the repo

> **Already done:** the repo now contains `unity/` with the game package added (Steps 3 and 4).
> In Unity Hub choose **Projects → Add → Add project from disk**, pick `sizzle-street/unity`, then go to Step 5.

1. Unity Hub → **Projects → New project**.
2. Select the editor version you just installed (top of the window).
3. Pick the template **Universal 2D**. If you don't see it, pick any template with **2D** in its name.
4. On the right:
   - **Project name:** `unity`
   - **Location:** the `sizzle-street` folder you cloned in Step 1
5. Click **Create project**. The Editor opens (the first launch takes a few minutes).

You should now have `sizzle-street/unity/` next to `sizzle-street/src/`.

---

## Step 4 — Add the game package

1. In the Editor menu: **Window → Package Manager**.
2. Click the **+** button (top-left of the Package Manager window) → **Install package from disk...**
3. Go to `sizzle-street/src/` and open **`package.json`**.
4. Wait for the progress bar to finish. "Sizzle Street Game" now appears in the list.
5. Open **Window → General → Console**. There should be **no red lines**.
   (Yellow warnings are OK.) If you see red, copy the first red message and send it to me.

---

## Step 5 — Play!

1. Click the **Game** tab (next to *Scene*, above the big view).
2. In the Game tab's top bar, click the dropdown that says *Free Aspect* and choose **Full HD (1920x1080)** (landscape, like a phone on its side).
3. Press **▶ Play** (top-centre of the Editor).

### How to play

- **Start screen:** your coins and diamonds, your chef level and four upgrades. **Elite** shows four stronger ones that cost diamonds. **Menu** chooses what you sell. Tap **Open kitchen** to start a shift.
- **Customers** show the dish they want and its ingredients. The bar is their patience; watch their faces too.
- **Ingredients** (bottom row): tap **Patty** or **Sausage** to use a grill, **Potato** for the fryer. **Bun** and **Roll** go straight to a burger or hot dog tray.
- **Stations:** when it says **READY!**, tap the food. It goes to its own place by itself. Too late and it burns: tap to bin it.
- **Serve:** tap finished food and it goes to whoever needs it most, or tap a customer to give them everything that is ready. You can serve a big order one dish at a time. Faster serves give bigger tips, and serving in a row builds a **combo**.
- **Trays full?** Each dish has two places. If both are taken, serve one first, or the food on the grill will burn.
- After 90 seconds the shift is over and you keep everything you earned. Cooking raises your chef level, which unlocks new food.

Press **▶** again to stop. ⚠️ Changes you make in the Editor *while playing* are thrown away when you stop. That's normal Unity behaviour.

---

## Step 6 — Save your Unity project to GitHub

1. Open GitHub Desktop. It lists many new files (the `unity/` folder and some `.meta` files in `src/`). That's expected:
   Unity creates a `.meta` file next to every file it knows about, and **they must be committed**.
2. Top bar: **Current branch → New branch** → name it `add-unity-project` → **Create branch**.
3. Bottom-left: **Summary:** `Add Unity project` → **Commit to add-unity-project**.
4. Click **Publish branch**, then **Create Pull Request** (it opens GitHub in your browser) → **Create pull request**.
5. Wait for the green check from the **Tests** workflow, then **Merge pull request**.

Then tell me, and I'll check the project files (especially that `unity/Packages/manifest.json` points to `src` with a *relative*
path, so it works on any computer).

> The big `unity/Library/` folder is **not** uploaded. It's a cache Unity rebuilds by itself, and `.gitignore` already excludes it.

---

## Step 7 — Try it on your Android phone (optional)

1. On the phone: **Settings → About phone →** tap **Build number** 7 times (this unlocks *Developer options*).
   Then **Settings → Developer options → USB debugging: ON**.
2. Connect the phone with a USB cable and accept the "Allow USB debugging?" prompt on the phone.
3. In Unity's top menu: **Sizzle Street → Build Android test app**. The first build takes about 15 minutes; later ones are usually faster.
4. Copy `unity/Builds/SizzleStreet-test.apk` to the phone and open it there, or run `adb install -r unity/Builds/SizzleStreet-test.apk` from the repo folder.

> The app ID is `com.sizzlestreet.game` (in `unity/Assets/Editor/AndroidBuild.cs`). It can be changed until the first upload to Google Play, never after.

---

## If something goes wrong

| Problem | Fix |
|---|---|
| Red errors in the Console | Copy the **first** red message and send it to me. |
| Pressing ▶ shows only a blue/grey screen | Check Package Manager shows *Sizzle Street Game* under **In Project**; check the Console for errors; make sure you're on the **Game** tab. |
| Text is tiny or cut off | Set the Game view to **Full HD (1920x1080)**, not a portrait size. |
| "Install package from disk" is missing | You may be in an older Unity; use **+ → Add package from disk...** (same thing). |
| Android build fails about SDK/JDK | Unity Hub → Installs → ⚙ on your version → **Add modules** → make sure *OpenJDK* and *Android SDK & NDK Tools* are ticked. |

---

## What comes next (in order)

1. ~~**Real UI and art**~~ (done)
2. ~~**Saving progress**~~ (done: coins, diamonds, upgrades and your chef level are kept when you close the game)
3. ~~**Sound and tutorial**~~ Done. To change a sound, edit `audio/sounds.mjs` and run `node audio/build.mjs`.
4. **Money:** rewarded ads and diamond packs work with test ads and a test store. `DECISIONS.md` D-015 lists what real accounts need.
5. **Store accounts:** Google Play Console ($25 one-time), Apple Developer Program ($99/year), privacy policy.
