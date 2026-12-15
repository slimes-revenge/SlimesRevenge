# Localization

All player-facing text goes through `I18n` and the keys in `TextKey`. The strings live in Unity Localization string tables (package `com.unity.localization`) under `Assets/Localization/Resources/`: `Shared.asset` holds the keys and their ids, `en.asset` the English text.

## Current state

- The game ships in **English only**. `I18n` loads the `en` table at boot; there is no language switch in the UI and no choice by system language.
- New text is written in English only. No other table is kept up to date while the game is being developed: translation is done once, later, for all strings at once.

## Rules for new text

- Add the key to `TextKey` (constant and `TextKey.All`), an entry to `Shared.asset` with the next free `m_Id`, and the English text with the same id to `en.asset`.
- `I18n.Get` throws on a missing key; `GetOr` / `FormatOr` take an English fallback for text that must never break the screen.
- A status name stands in "{0} gains {1}", so it is a noun and differs from the liquid that applies it (Poison → Poisoning, Acid → Corrosion; `StatusNamesTests`).

## Adding a language

1. Create a string table for the locale in the same table collection (`Game`), named by the locale code, under `Assets/Localization/Resources/` (for example `de.asset`), with the same ids as `en.asset`.
2. Translate every entry.
3. Decide how the language is chosen (a switch in the menu, or the system language) and call `I18n.Use(code)`.
