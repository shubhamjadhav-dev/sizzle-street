# Unity guide for complete beginners

This guide takes you from "never opened Unity" to **playing Sizzle Street on your computer** (and then on your Android phone).
It takes about 1–2 hours, mostly waiting for downloads. You don't need to write any code.

> **What you'll see:** a *grey-box prototype*: plain buttons and boxes, no art yet. All the real rules work:
> cooking, burning, customers, coins, combos, stars and upgrades. Art and polish come later.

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

- **Shop screen:** shows your coins and upgrades. Tap **Start level 1**.
- **Customers** (top row) each want a dish, e.g. *Burger = bun + patty*. The bar is their patience: green is happy, red is about to leave.
- **Pantry** (lower buttons): put a *patty* or *sausage* on a grill, or a *potato* in the fryer. Tap **Add bun to plate** for buns.
- **Stations** turn **yellow** while cooking and **green** when ready. Tap a green station to move the food to your plate.
  Wait too long and it turns **dark grey (burnt)**: tap it to throw it away.
- When your **plate** matches a customer's order, tap their **Serve plate** button. Faster serves give bigger tips, and serving in a row builds a **combo**.
- Wrong dish? The customer refuses it and your combo resets. Use **Trash plate** to start over.
- When the 90-second timer ends: reach the coin goal to win 1–3 stars. Coins go to your wallet; spend them in the shop on upgrades.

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
3. In Unity: **File → Build Profiles** (older Unity: **File → Build Settings**) → select **Android** → **Switch Platform** (takes a while the first time).
4. Click **Build And Run**, choose a file name (e.g. `sizzle.apk`), and wait. The game opens on your phone.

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

1. **Real UI and art:** replace the grey boxes with sprites and Unity UI (the rules don't change, only the drawing).
2. **Saving progress:** keep coins and upgrades between sessions.
3. **Sound and juice:** sizzle sounds, coin pops, animations.
4. **Money:** in-app purchases and ads, once you've chosen the model (see the open question in our chat / `DECISIONS.md`).
5. **Store accounts:** Google Play Console ($25 one-time), Apple Developer Program ($99/year), privacy policy.
