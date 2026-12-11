# TUI (https://docs.exegia.co/cli/tui)

```bash
corpora tui
```

![The terminal app converts an EPUB from Import, then opens the result from Completed and shows a chapter's reading text.](/images/cli/corpora-tui.gif)

Use **1** for Import, **2** for Queue and **3** for Completed. Tab moves between controls, Enter activates the focused control and Ctrl+C quits. Press **t** to switch the palette and **?** for every key. The first launch builds the app with [Cargo](https://doc.rust-lang.org/cargo/) into your user cache. Set `CORPORA_RATATUI_BIN` to an existing binary to skip that build.

In **Import**, select files with Space, press **o** to browse folders or **p** to type a path, and **c** to convert the selection in order. **Queue** shows the current file and its stages; **l** toggles the log and **r** retries a failed file.

**Completed** keeps the attempts made by the TUI on this computer across restarts. It also recognizes older terminal EPUB handoff receipts beside outputs in the launch directory. Select an attempt to inspect its conversion outcome, source and available error details. **Retry** uses a failed attempt’s original local inputs and settings and creates another history entry.

Press Enter on a successful conversion’s row or choose **Open dataset**. Local Core EPUB v2 bundles show their exported document and element hierarchy with TF node IDs. Use ↑/↓ to select a node, ←/→ to collapse or expand a branch, or click a branch. **Show more…** continues a long list. Other datasets open Core’s section and passage browser.

The selected node’s reading text and feature values come from Core. **HTML** (**h**) displays the retained original or repaired XHTML for a document or element that has a source location. **Features** (**f**) lists the feature names and values, and **Reading** (**r**) returns to the text. On macOS, **WebKit** (**w**) opens the selected EPUB document in a window. Previews show up to 4,000 characters. The node reader requires `corpora-validate` on PATH or its Python interpreter in `CORPORA_CORE_PYTHON`.

**← Completed** returns to the selected attempt. **Validate dataset** in the selected conversion’s details runs Core’s checks and records the verdict separately from the conversion outcome. Click **Validate a corpus…** in the footer or press **F4** to choose a bundle directory, TF ZIP or `.corpus` archive, or paste its path. **Back** returns to your previous selection. If Core’s validator is missing, press **I** or **Enter**, or click **Install validator**. Corpora installs the validator for your user account and retries the same dataset. Convert source EPUB, TEI and PDF files before running these dataset checks.

To reopen an account-saved EPUB job, start the TUI with your signed-in user’s `CORPORA_USER_TOKEN`. Enter the job ID at the bottom of Completed and press **Enter**. A terminal job joins the history. **Open dataset** can retrieve its verified bundle when there is no local copy. The API requires a known job ID and does not supply historical failure messages or the original local input for retry.
