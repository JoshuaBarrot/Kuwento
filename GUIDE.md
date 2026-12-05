# Kuwento — Co-Developer & Content Creation Guide

Welcome to the **Kuwento** repository! **Kuwento** is a gamified C# Windows Forms desktop application backed by Microsoft Access (`Kuwento.accdb`) designed to build daily Filipino reading habits among youth.

This document covers the repository layout, local testing setup, content publishing workflow, and editorial guidelines for writing **5-slide Filipino stories** and **30-question tiered sets**.

---

## 1. Repository Structure & How Content Syncs

```text
Kuwento/
├── Models/
│   └── Entities.cs               # Data models (UserAccount, Story, QuizQuestion, etc.)
├── DataAccess/
│   ├── DatabaseHelper.cs         # Access OleDb queries, API dictionary cache & repo sync
│   └── DatabaseSeeder.cs         # Initializes empty tables on first launch
├── Forms/
│   ├── StoryReaderForm.cs        # Landing page (Guest Mode + 5-slide reader + hover dictionary)
│   ├── LoginForm.cs              # Modal login / account registration
│   ├── QuizGameForm.cs           # Timed 10-question quiz (5 Vocabulary + 5 Context)
│   ├── ResultForm.cs             # Score breakdown, daily streak & tier promotion
│   └── DeveloperContentForm.cs   # Hidden local publishing tool (Ctrl + Shift + D)
├── Kuwento.accdb                 # Local Microsoft Access database (ignored/template)
├── stories_feed.json             # Master JSON feed pulled by all deployed apps on startup
└── Program.cs                    # Application entry point
```

### How New Stories Reach Users
1. **Startup Sync:** Every time a user launches **Kuwento**, `DatabaseHelper.SyncStoriesFromRepositoryAsync()` fetches `stories_feed.json` from the `main` branch of this repository (4-second timeout; falls back silently to offline mode if no internet is available).
2. **Non-Destructive Inserts:** The app checks which `StoryID` values already exist in the user's local `Kuwento.accdb` and inserts **only new `StoryID`s** along with their 30 questions. Local student accounts, streaks, and tier progress are never overwritten.
3. **Daily Rotation:** All user clients receive the exact same story on any given day based on `daysElapsed % totalStories` starting from the project launch date. Adding a new `StoryID` queues it cleanly into the rotation without disrupting the active cycle.

---

## 2. Local Environment Setup (VS Code)

1. **Prerequisites:**
   * Windows 10 or 11
   * [.NET 8.0 SDK](https://dotnet.microsoft.com/download)
   * [Microsoft Access Database Engine 2016 Redistributable (64-bit)](https://www.microsoft.com/en-us/download/details.aspx?id=54920)
   * VS Code with the **C# Dev Kit** extension
2. **Database File:**
   * Ensure a blank Microsoft Access database named **`Kuwento.accdb`** exists in the root `Kuwento/` folder before running the project. On first launch, `DatabaseSeeder` automatically creates all 5 tables (`Users`, `Stories`, `DictionaryWords`, `Questions`, `GameHistory`).
3. **Run the Application:**
   ```powershell
   dotnet restore
   dotnet run
   ```

---

## 3. Story Creation Guide (5-Slide Format)

Each story in **Kuwento** is presented across **5 sequential slides** on `StoryReaderForm` before the player enters the 10-question challenge.

### Narrative Pacing Blueprint
Keep each slide concise (**2 to 4 sentences / ~35–60 words per slide**) so young readers can comfortably read without scrolling and easily click unfamiliar words:

| Slide | Narrative Purpose | Writing Focus |
| :--- | :--- | :--- |
| **Slide 1** | **Paninimula (Introduction)** | Introduce the main character(s), setting, and everyday situation. |
| **Slide 2** | **Suliranin (Inciting Incident)** | Present a problem, discovery, or challenge that requires action. |
| **Slide 3** | **Pagkilos (Rising Action)** | Show how the character responds using positive Filipino values (*bayanihan*, *katapatan*, *pagmamalasakit*). |
| **Slide 4** | **Kasukdulan (Climax / Outcome)** | Reveal the immediate result of the character's decision or effort. |
| **Slide 5** | **Aral at Wakas (Resolution & Moral)** | Close the story with a clear takeaway or reflection that supports Tier 3 (*Usisa*) comprehension questions. |

### Interactive Dictionary Compatibility Rules
When a child clicks any word in a slide, **Kuwento** looks up its English definition and synonyms via `FreeDictionaryAPI` (Wiktionary Tagalog dataset) and caches it in `Kuwento.accdb`. Keep these rules in mind when writing:
* **Include 5–8 rich target vocabulary words per story** (nouns, adjectives, and verbs) that will later be tested in the Vocabulary questions.
* **Prefer standard Filipino root words and common affixes:** The built-in stemmer automatically strips common prefixes (`nag-`, `mag-`, `ma-`, `na-`, `ka-`, `pa-`, `pinaka-`, `nakapag-`), suffixes (`-an`, `-han`, `-in`, `-hin`), and infixes (`-um-`, `-in-` such as *sumikat* → *sikat*, *kinuha* → *kuha*).
* **Avoid heavy slang, regional dialect terms, or SMS contractions** for key vocabulary words, as they may not resolve in standard Wiktionary entries.
* **Test every target word in-app:** Click your key vocabulary words inside `StoryReaderForm` to verify that clean English definitions and synonyms appear in the hover card.

---

## 4. Question Creation Guide (30 Questions per Story)

Every single story **must have exactly 30 multiple-choice questions**: **10 questions per tier** across all three difficulty tiers (**Sabik**, **Tuklas**, and **Usisa**).

### Tier Difficulty Rubric

| TierLevel | Tier Name | Target Reader | Vocabulary Questions (5 per tier) | Context Questions (5 per tier) |
| :---: | :--- | :--- | :--- | :--- |
| **`1`** | **Sabik** *(Beginner)* | New & guest players | Direct English or simple Filipino definitions of words from the story. | Literal recall (*Sino*, *Saan*, *Kailan*, *Ano ang nangyari*). |
| **`2`** | **Tuklas** *(Intermediate)* | Advancing readers | Contextual synonyms (*kasingkahulugan*) and how a word functions in a specific sentence. | Cause-and-effect (*Bakit nangyari*), character traits, and sequence of events. |
| **`3`** | **Usisa** *(Advanced)* | High-proficiency readers | Nuanced meaning, figurative/idiomatic usage (*matalinghagang kahulugan*), and word comparison. | Theme, symbolism, moral lesson (*aral*), and hypothetical inference (*Kung hindi ginawa ni X...*). |

### Strict Validation Rules
Both `DeveloperContentForm` and `SyncStoriesFromRepositoryAsync()` enforce these checks—**stories failing any rule will be rejected**:
1. **`StoryID`:** Must be a unique, sequential integer (`1, 2, 3, ...`). Check the last entry in `stories_feed.json` before assigning the next ID.
2. **`Slides`:** Must be a JSON array of **exact length `5`**. No empty strings.
3. **`Questions`:** Must be a JSON array of **exact length `30`**:
   * `TierLevel: 1` → 5 `"Vocabulary"` + 5 `"Context"`
   * `TierLevel: 2` → 5 `"Vocabulary"` + 5 `"Context"`
   * `TierLevel: 3` → 5 `"Vocabulary"` + 5 `"Context"`
4. **`QuestionType`:** Must be spelled exactly `"Talasalitaan"` or `"Kalamnan"` ( Vocabulary and context respectively, case-sensitive).
5. **`CorrectOption`:** Must be `"A"`, `"B"`, `"C"`, or `"D"`. Distribute correct answers evenly across A, B, C, and D rather than making `"A"` always correct.

---

## 5. JSON Schema Template (`stories_feed.json`)

Each entry in `stories_feed.json` follows this exact structure:

```json
{
  "StoryID": 1,
  "Title": "Pamagat ng Kuwento sa Filipino",
  "Slides": [
    "Unang bahagi ng kuwento (Slide 1)...",
    "Ikalawang bahagi ng kuwento (Slide 2)...",
    "Ikatlong bahagi ng kuwento (Slide 3)...",
    "Ikaapat na bahagi ng kuwento (Slide 4)...",
    "Ikalimang bahagi ng kuwento (Slide 5)..."
  ],
  "Questions": [
    {
      "TierLevel": 1,
      "QuestionType": "Vocabulary",
      "QuestionText": "[Sabik] Ano ang ibig sabihin ng salitang '...'?",
      "OptionA": "Tamang kahulugan",
      "OptionB": "Maling pagpipilian 1",
      "OptionC": "Maling pagpipilian 2",
      "OptionD": "Maling pagpipilian 3",
      "CorrectOption": "A"
    },
    {
      "TierLevel": 1,
      "QuestionType": "Context",
      "QuestionText": "[Sabik] Sino ang pangunahing tauhan sa kuwento?",
      "OptionA": "Maling tauhan",
      "OptionB": "Tamang tauhan",
      "OptionC": "Maling tauhan 2",
      "OptionD": "Maling tauhan 3",
      "CorrectOption": "B"
    }
  ]
}
```
*(Repeat the question objects until all 30 questions—10 per tier—are included in the `"Questions"` array.)*

---

## 6. Testing & Publishing Workflow

Follow these steps whenever you finish writing a new story:

1. **Test Locally via the Developer Portal:**
   * Launch **Kuwento** (`dotnet run`).
   * On the landing screen (`StoryReaderForm`), press **`Ctrl + Shift + D`** and enter the Developer Master Key.
   * Paste your Story Title, 5 Slides, and 30-question JSON array into `DeveloperContentForm` and click **Publish**. This immediately validates your tier counts and inserts the story into your local `Kuwento.accdb`.
2. **Verify Slides, Dictionary & Quiz:**
   * Read through all 5 slides, click key words to verify the English hover definitions, and test the quiz across Tiers 1, 2, and 3.
3. **Publish to GitHub (`stories_feed.json`):**
   * Append your validated story object (including `"StoryID"`, `"Title"`, `"Slides"`, and `"Questions"`) to **`stories_feed.json`** in the repository root.
   * Confirm the JSON file has no trailing commas or syntax errors.
   * Commit and push to `main`:
     ```bash
     git add stories_feed.json
     git commit -m "Add Story #<ID>: <Story Title>"
     git push origin main
     ```
4. **Do Not Commit Personal Test Databases:**
   * Never push a `Kuwento.accdb` containing personal test user accounts or dummy streaks to `main`. All live content updates must go exclusively through **`stories_feed.json`**.