# Third-party notices — منابع و مجوز داده‌های زبانی

The source code in this repository is MIT licensed (see `LICENSE`). The embedded word lists in
`src/SuggestWords/Core/LanguageData.vb` are derived from third-party corpora with their own terms.

## English word list

* Source: [first20hours/google-10000-english](https://github.com/first20hours/google-10000-english),
  file `google-10000-english-usa-no-swears.txt` (the first 3000 entries are embedded).
* The list is derived from the *Google Web Trillion Word Corpus* (Brants & Franz, LDC2006T13),
  with subsets distributed by Peter Norvig (MIT license) and cleanup by Josh Kaufman.
* Quoting the upstream `LICENSE.md`: *"Educational and personal/research use of this data is
  permitted under the LDC license, Norvig's MIT license for his contributions, and US fair use
  doctrine. I do not recommend using this data for commercial purposes without licensing it from
  the Linguistic Data Consortium."*

➡️ **اگر می‌خواهید از این برنامه به‌صورت تجاری استفاده کنید**، فهرست انگلیسی را با یک فهرست
با مجوز آزاد (مثلاً wordfreq یا SCOWL) جایگزین کنید. روش جایگزینی در README توضیح داده شده است.

## Persian word list

* Source: [m3hrdadfi/persian-words-frequency](https://github.com/m3hrdadfi/persian-words-frequency),
  file `data/fa.tar.gz` → `word_count.json` (word → occurrence count, built from Persian corpora).
* License: **Apache License 2.0** (as declared by the upstream repository).
  A copy of the license: <https://www.apache.org/licenses/LICENSE-2.0>.
* The 3200 most frequent words were selected, filtered to Persian letters (plus ZWNJ),
  normalised and deduplicated. A small hand-written list of everyday conversational words was
  placed at the front of the ranking so that typing demos behave naturally.

## Hand-written data (MIT, part of this repository)

* The conversational boost words, the bigram phrase lists (`LanguageData.EnglishPhrases` /
  `PersianPhrases`) and the Persian keyboard layout in `UI/MainForm.Keyboard.vb` were written for
  this project and are covered by the repository's MIT license.
