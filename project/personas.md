# Personas (https://docs.exegia.co/project/personas)

These personas describe the people Corpora is designed for. They are fictional composites, built from the audiences and user stories in the product design briefs. Each one stands in for a kind of reader, student, scholar, contributor or developer. None of them is a real person.

Use them to make product decisions. When a feature helps one persona but clutters another's experience, keep the reading surface calm for the reader and still give the scholar full access to the apparatus.

## At a glance [#at-a-glance]

| Persona | Who they are | Works in | Core need |
| --- | --- | --- | --- |
| Grace Mensah | Everyday reader | Web companion | A clean page and quick answers |
| Joel Park | Seminary student | Desktop app | The original language, the English and his notes on one screen |
| Dr. Hannah Lindqvist | Scholar and verified professional | Desktop app | Variants, citation rigor and attributed corrections |
| Amina Hassan | Qur'an and Arabic teacher | Desktop and web | Correct Arabic display and clear sourcing |
| Priya Raman | Comparative literature lecturer | Desktop app | Trustworthy imports and honest comparisons |
| Leo Brennan | Community writer | Web companion | A voice in discussion that is clearly labeled as opinion |
| Kenji Watanabe | Plugin developer | Desktop app | Clear extension points and transparent permissions |
| Rosa Delgado | Low-vision reader | Desktop app | Control over size, contrast and motion, with full keyboard use |

---

### Grace Mensah, the everyday reader [#grace-mensah-the-everyday-reader]

![Illustrated avatar of Grace Mensah](/images/personas/grace-mensah.png)

| | |
| --- | --- |
| **Age** | 52 |
| **Lives** | Manchester, UK |
| **Work** | Ward nurse, mostly nights |
| **Comfort with technology** | Practical. Email, a banking app, a tablet at home |
| **Reads** | One chapter of a Bible translation most mornings, plus the occasional novel |
| **Uses** | The web companion on her laptop. The desktop app feels like more than she needs |

Grace reads the translation she grew up with and opens a second one when a passage puzzles her. She has never opened a commentary and does not want to start with a wall of apparatus. Her reading happens in short bursts, often before a shift, so the text needs to open where she left off.

**Goals**

- Read comfortably at a size she can see without reaching for her glasses.
- Jump to a reference she remembers, such as "John 3:16", without hunting through menus.
- Understand a difficult word without leaving the page.

**Frustrations**

- Screens full of tabs, numbers and jargon she has to decode before she can read.
- Features that turn out to cost money halfway through a chapter.
- Losing her place when she closes the app.

> "I just want the page to be the page. If I want more, I'll go looking for it."

**User stories**

- As a reader, I want to open a translation and read it at a comfortable size and line length, so that I can read without straining.
- As a reader, I want to type a reference like "John 3:16" and land on it, so that I can find a verse I remember.
- As a reader, I want the app to remember where I stopped, so that I can pick up where I left off.
- As a reader, I want to tap a word and see a short gloss, so that I can understand it without leaving the page.
- As a reader, I want to see what is free before I am asked to pay, so that I am never surprised by a charge.

**A typical session:** Grace opens her usual translation on the laptop with her morning tea, reads Psalm 23, taps "shepherd" to see a short gloss, and closes the app. The next morning the same passage is still open.

**Success looks like:** the app never asks her to learn something before she can read.

---

### Joel Park, the seminary student [#joel-park-the-seminary-student]

![Illustrated avatar of Joel Park](/images/personas/joel-park.png)

| | |
| --- | --- |
| **Age** | 27 |
| **Lives** | Chicago, Illinois |
| **Work** | Master of Divinity student. Part-time youth group leader |
| **Comfort with technology** | High. Keyboard-first, keeps everything in plain text |
| **Studies** | Hebrew and Greek alongside exegesis |
| **Uses** | The desktop app, with a saved study layout for each book |

Joel is in his second year of seminary. He writes weekly sermon notes for a youth group and needs to see the original word, its root and the way translators handled it, all in one place. He keeps a notebook for every book he studies, and he is tired of copying references by hand.

**Goals**

- See the Hebrew or Greek behind an English verse at a glance.
- Compare three translations of the same passage side by side.
- Keep notes tied to exact verses so they still make sense after the text changes.

**Frustrations**

- Lexicon entries that open in a separate window and lose the passage.
- Notes that drift away from the words they describe after an update.
- Keyboard shortcuts that are missing or inconsistent.

> "I need the original word, the English and my own notes on one screen. Nothing else."

**User stories**

- As a student, I want a study layout with text, commentary and notes side by side, so that I can work through a passage in one place.
- As a student, I want to click a Hebrew or Greek word and see its lemma, root, morphology and glosses, so that I can check a translation.
- As a student, I want an interlinear view, so that I can read the original line by line with the English beneath it.
- As a student, I want a note anchored to a verse to be flagged, not silently moved, if the text changes, so that my study does not break.
- As a student, I want every primary action on a keyboard shortcut, so that I can keep my hands on the keys.

**A typical session:** Joel opens his Romans 8 study layout, looks up the Greek word for "hope" in verse 24, writes a note anchored to that verse, and switches to interlinear view to check the tense.

**Success looks like:** the original, the translation and his notes stay together, and nothing is lost when he returns a week later.

---

### Dr. Hannah Lindqvist, the scholar [#dr-hannah-lindqvist-the-scholar]

![Illustrated avatar of Dr. Hannah Lindqvist](/images/personas/hannah-lindqvist.png)

| | |
| --- | --- |
| **Age** | 46 |
| **Lives** | Uppsala, Sweden |
| **Work** | Professor of Hebrew Bible. Supervises doctoral students |
| **Status on Corpora** | Verified scholar, so she can moderate discussion and add corrections |
| **Comfort with technology** | Expert. Writes TEI XML and small scripts. Wary of AI summaries |
| **Uses** | The desktop app, with saved workspaces for her seminars |

Hannah is writing a monograph on variant readings across the Masoretic and Septuagint traditions. She has encoded her own edition in TEI and wants to import it, compare it against published editions, and cite it with exact references. Her doctoral students use the app too, and she wants her corrections to stay visible and attributed.

**Goals**

- Import her own TEI edition and check that it converted cleanly against the source file.
- Compare two editions aligned by verse, including where the versification differs.
- Keep the full apparatus and citation detail on screen while reading.
- Moderate discussions and add attributed corrections when a factual claim is wrong.

**Frustrations**

- Tools that flatten variant readings into one "best" text.
- AI summaries with no visible sources.
- Corrections that overwrite the original instead of sitting beside it.

> "Show me the variants and where each one comes from. I will decide what they mean."

**User stories**

- As a scholar, I want to import my TEI edition and see whether it converted cleanly, so that I can trust the corpus before I cite it.
- As a scholar, I want to compare two editions side by side, aligned by verse with word-level differences marked, so that I can see every variant.
- As a scholar, I want every reference to be stable and citable, so that my students can find the same passage I cite.
- As a verified scholar, I want to add an attributed correction to a factual claim while the original stays visible, so that readers see the change and where it came from.
- As a scholar, I want to see which claims are factual and which are interpretive, so that I know which ones are checked and which are presented as a range of views.
- As a scholar, I want AI features to show their sources and let me dismiss them, so that I can judge them for myself.

**A typical session:** Hannah sets up a two-up workspace with two editions of Isaiah 53, reads the differences, then saves the layout as a named workspace for her Thursday seminar.

**Success looks like:** her edition, its variants and its citations are all exact, and no tool has rewritten her text.

---

### Amina Hassan, the Qur'an and Arabic teacher [#amina-hassan-the-quran-and-arabic-teacher]

![Illustrated avatar of Amina Hassan](/images/personas/amina-hassan.png)

| | |
| --- | --- |
| **Age** | 33 |
| **Lives** | Birmingham, UK |
| **Work** | Teaches Arabic and Qur'an at a weekend community school. Works as a data analyst during the week |
| **Comfort with technology** | Good. Uses a phone for quick checks and a laptop for lesson prep |
| **Teaches** | Adults learning Arabic from the beginning, and children memorizing surahs |
| **Uses** | The desktop app for lessons, and the web companion on her phone |

Amina needs Surah and Ayah navigation, correct Arabic typography, and right-to-left layouts that still work when a line of English appears inside an Arabic sentence. She wants her students to have reading and notes she can point them to. She is careful about how texts are presented and does not want community opinion mixed in with scholarship.

**Goals**

- Navigate by Surah and Ayah and read Arabic with correct letter shapes and direction.
- Show students the Arabic word, its root and its grammar in an interlinear view.
- Keep a list of notes for each lesson.

**Frustrations**

- Arabic that renders with broken letter joins, or runs the wrong way when mixed with English.
- Commentary shown with no tradition or era attached, so students cannot tell whose view they are reading.
- Apps that put the basics behind a subscription.

> "My students need to see the word clearly, and they need to know which scholar is speaking."

**User stories**

- As a teacher, I want to jump to "Surah 2:255" from anywhere, so that a lesson starts without hunting.
- As a teacher, I want Arabic text to render with correct letter shapes and direction, so that students read what the text actually says.
- As a teacher, I want a line of English inside an Arabic passage to keep both directions correct, so that a quotation reads naturally.
- As a teacher, I want each commentary card to show its tradition and era, so that students know whose view they are reading.
- As a teacher, I want a notes list for each lesson, so that I can return to it the following week.
- As a teacher, I want to see what is free before I buy anything, so that the basics stay free for my students.

**A typical session:** Amina opens Surah Al-Baqarah at Ayah 255 in interlinear mode, shows the class the root of a key word, and saves a notes list for Thursday's lesson.

**Success looks like:** the Arabic is always correct on the screen, and every explanation shows whose it is.

---

### Priya Raman, the comparative literature lecturer [#priya-raman-the-comparative-literature-lecturer]

![Illustrated avatar of Priya Raman](/images/personas/priya-raman.png)

| | |
| --- | --- |
| **Age** | 38 |
| **Lives** | Toronto, Canada |
| **Work** | Lecturer. Teaches comparative literature and religious studies |
| **Comfort with technology** | Moderate. Works mainly from scanned PDFs and reading lists |
| **Attitude to AI** | Skeptical until a result shows its sources |
| **Uses** | The desktop app, with one saved workspace for each week's reading |

Priya's course sets secular epics beside religious texts, such as the Epic of Gilgamesh beside Genesis, and asks students to compare translations. Much of her material is in PDFs, including scanned critical editions. She needs to know whether a converted PDF can be trusted before she assigns it.

**Goals**

- Import a scanned PDF and see a clear quality report before using it in class.
- Compare two translations of the same passage, with uncertain alignments marked.
- Restore each week's layout in one step during class.

**Frustrations**

- Silent OCR errors that look like real text.
- Comparison tools that match lines with nothing in common.
- Search results with no source.

> "If a text came from a scan, I want to see that before a student quotes it."

**User stories**

- As a lecturer, I want to import a PDF and see which pages scored poorly and why, so that I can decide whether to use it.
- As a lecturer, I want the original file kept next to the extracted text, so that I can check a quotation against the page.
- As a lecturer, I want to compare two translations and see where the alignment is uncertain, so that I do not teach a false correspondence.
- As a lecturer, I want to save a workspace for each week's reading and restore it in one step, so that I lose no time in class.
- As a lecturer, I want AI search results to cite their sources, so that I can check them before I trust them.

**A typical session:** Priya imports a scanned edition of the Epic of Gilgamesh the evening before a lecture, reviews the quality report, flags two pages to check against the scan, and restores her week-four workspace.

**Success looks like:** she never quotes a passage she has not checked against its source.

---

### Leo Brennan, the community writer [#leo-brennan-the-community-writer]

![Illustrated avatar of Leo Brennan](/images/personas/leo-brennan.png)

| | |
| --- | --- |
| **Age** | 24 |
| **Lives** | Glasgow, UK |
| **Work** | Writes a newsletter on the history of English Bible translation. Part-time editor at a small publisher |
| **Comfort with technology** | Very high |
| **Role on Corpora** | Writer. Claimed, not verified, so it shows as a badge only |
| **Uses** | The web companion, mostly on a laptop |

Leo's newsletter readers keep asking why translations differ, and he answers them in writing. He wants to post his observations on passages, take part in threads with other readers, and be recognized as a writer without implying scholarly authority. He cares about the line between his opinions and what the sources say.

**Goals**

- Comment on passages and reply in threads.
- Show his writer role without it looking like a verified credential.
- Keep drafts private until he chooses to publish.

**Frustrations**

- Discussion feeds that mix opinion and scholarship together.
- Moderation decisions that vanish with no explanation.
- Having to pay to take part in discussion.

> "I want my opinion labeled as mine, and I want to see why a comment was removed."

**User stories**

- As a reader, I want community comments off by default and turned on only when I choose, so that I can decide when to join the conversation.
- As a writer, I want to add my role to my profile, so that readers know what I write about, without the badge being mistaken for a verified credential.
- As a reader, I want community content to look clearly different from scholarship, so that I never mistake an opinion for a source.
- As a contributor, I want to start a thread on a verse and reply to others, so that I can discuss a passage in context.
- As a contributor, I want a clear message when a comment is under review or removed, so that I understand what happened.
- As a contributor, I want my private notes to stay private, so that I can draft before I publish.

**A typical session:** Leo writes a note on the longer ending of Mark 16, posts a comment on the passage, and sees that a reply from another reader is under review, with the reason shown.

**Success looks like:** every opinion on the page is clearly his or another reader's, and every removal is explained.

---

### Kenji Watanabe, the plugin developer [#kenji-watanabe-the-plugin-developer]

![Illustrated avatar of Kenji Watanabe](/images/personas/kenji-watanabe.png)

| | |
| --- | --- |
| **Age** | 33 |
| **Lives** | Osaka, Japan |
| **Work** | Independent developer, building mapping and data tools |
| **Comfort with technology** | Expert. Works in Rust and TypeScript |
| **Plans** | A paid plugin that shows places named in a passage on a map, with a timeline of events |
| **Uses** | The desktop app, and the documentation for extension points |

Kenji wants his plugin to add a new pane type that sits beside the text. He needs clear extension points, a way to declare what his plugin accesses, and a way to be paid for his work. He does not want his plugin to change the look of the app or slow down reading.

**Goals**

- Build a new pane type using only documented extension points.
- Declare exactly the permissions the plugin needs, so users can trust it.
- Sell the plugin and let owners reinstall it on any device.

**Frustrations**

- Undocumented hooks that break between app updates.
- Permission models so vague that users hesitate to install.
- Plugins that crash the reader and leave the user with a broken app.

> "Give me clear places to plug in, and I will stay inside them."

**User stories**

- As a developer, I want a documented pane extension point, so that my map pane appears in the pane picker.
- As a developer, I want to declare the permissions my plugin needs, so that users see them before they install.
- As a developer, I want my plugin's content to show my name and label it as a plugin, so that users know where it came from.
- As a developer, I want a crashing plugin to be isolated and disabled without affecting reading, so that one bug does not spoil the whole app.
- As a developer, I want to sell my plugin, so that I can earn from the work.

**A typical session:** Kenji opens the plugin documentation, builds a map pane against the pane extension point, declares its permissions, and tests that a crash in the pane leaves the reader running.

**Success looks like:** users trust the permission list, and his plugin never takes the reader down with it.

---

### Rosa Delgado, the low-vision reader [#rosa-delgado-the-low-vision-reader]

![Illustrated avatar of Rosa Delgado](/images/personas/rosa-delgado.png)

| | |
| --- | --- |
| **Age** | 58 |
| **Lives** | Austin, Texas |
| **Work** | Retired high school Spanish teacher |
| **Reads** | Spanish and English poetry and scripture, mostly at home |
| **Comfort with technology** | Moderate. A Mac with VoiceOver and screen magnification at 200% |
| **Condition** | Macular degeneration. Reads with large text and a screen reader |
| **Uses** | The desktop app, almost entirely from the keyboard |

Rosa reads for long stretches and needs to control size, spacing and contrast. Small targets are hard to hit, so she relies on the keyboard, and she needs every control to have a clear label that a screen reader can announce.

**Goals**

- Increase text size and contrast without the layout breaking.
- Reach every feature from the keyboard, with focus always visible.
- Hear clear labels for controls, passages and states.

**Frustrations**

- Icon-only buttons with no label.
- Motion that moves the page while she is reading.
- Tiny targets and menus that open only on hover.

> "If I cannot reach it with the keyboard, it may as well not exist."

**User stories**

- As a reader with low vision, I want to set text size, spacing and contrast, so that long reading sessions stay comfortable.
- As a reader with low vision, I want every primary action to have a keyboard shortcut, so that I do not need a mouse.
- As a reader using a screen reader, I want every control and passage to have a clear label, so that I know what I am about to activate.
- As a reader, I want motion reduced when I choose, so that the page stays still while I read.
- As a reader of Spanish, I want accented characters and mixed English text to render correctly, so that nothing is misread.
- As a reader, I want to be told when content is unavailable, rather than have a control quietly disappear, so that I know what is happening.

**A typical session:** Rosa opens a Spanish poem at 200% text size, moves between passages with the keyboard, and uses a screen reader to check the label on each control before she changes the theme.

**Success looks like:** she can read, search and change every setting without touching the mouse.

---

## Coverage [#coverage]

Which personas each feature area serves. ● is a primary user, ○ an occasional one.

| Feature area | Grace | Joel | Hannah | Amina | Priya | Leo | Kenji | Rosa |
| --- | --- | --- | --- | --- | --- | --- | --- | --- |
| Reading and browsing | ● | ● | ● | ● | ● | ○ | ○ | ● |
| Reference jump | ● | ● | ○ | ● | ○ | ○ | ○ | ○ |
| Study layout (panes) | ○ | ● | ● | ○ | ● | ○ | ○ | ○ |
| Contextual lookup | ○ | ● | ● | ● | ○ | ○ | ○ | ○ |
| Interlinear and original language | | ● | ● | ● | ○ | | | |
| Notes and lists | ○ | ● | ● | ● | ○ | ● | ○ | ○ |
| Library and import | ● | ○ | ● | ○ | ● | ○ | ● | ○ |
| Version compare | | ○ | ● | | ● | | | |
| Community and moderation | ○ | | ● | | | ● | | |
| AI assistance | | ○ | ○ | ○ | ○ | | | |
| Plugins | | | | | | | ● | |
| Accessibility and typography | ○ | ○ | ○ | ○ | ○ | ○ | ○ | ● |

Use the personas in this order when you test a feature: Grace (is it simple?), then Rosa (is it accessible?), then whichever persona owns the feature area.