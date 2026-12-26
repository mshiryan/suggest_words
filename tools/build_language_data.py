#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""Build src/SuggestWords/Core/LanguageData.vb from public word-frequency lists.

Inputs (not stored in this repository, see README "داده‌های زبانی"):

  en.txt            english word list, one word per line, ordered by frequency
                    https://github.com/first20hours/google-10000-english
                    (google-10000-english-usa-no-swears.txt)

  word_count.json   {"کلمه": count, ...} Persian word frequencies
                    https://github.com/m3hrdadfi/persian-words-frequency
                    (data/fa.tar.gz -> word_count.json, Apache-2.0)

Usage:
  python3 tools/build_language_data.py --input /tmp/data --output src/SuggestWords/Core/LanguageData.vb
"""

import argparse
import io
import json
import os
import sys

ZWNJ = "\u200c"

# ---------------------------------------------------------------------------
# دستهٔ اول: واژه‌های پرکاربرد گفت‌وگویی که به ابتدای فهرست منتقل می‌شوند
# (رتبهٔ فراوانی کوچک‌تر = پیشنهاد قوی‌تر)
# ---------------------------------------------------------------------------

ENGLISH_BOOST = """
i you the to a and it is that in of me my we he she they what this have not for
on with do be at by from or an but if can will just get go got how are was were
when who why where all so up out about now time day today tomorrow yesterday
please thanks thank hello hi hey yes no okay sorry sure good great nice cool fine
well love need want know think see come take give make say tell ask help work
home phone call text message email meeting lunch coffee dinner breakfast morning
evening night wait later soon again every always never maybe really very too
also because there here something anything nothing everything someone anyone
people friend family mom dad bye welcome send check look feel keep let put find
try leave stop start open close buy pay read write walk talk live move turn show
hear play run eat drink sleep study learn happen change watch follow create speak
believe hold bring sit stand lose meet include continue set few many much more
most other another each both same different new old big small long short high low
right left next last first second third happy sad tired busy free ready ok dear
""".split()

PERSIAN_BOOST = """
سلام ممنون مرسی خوبی خوبم چطوری چطور حالت شما من تو ما اون این آن هست هستم هستی نیست
بود میشود میشه میکنم میکنی میخواهم میخوام میتوانم میتونم باید شاید حتما بله نه باشه
بسیار خیلی زیاد کم خوب بد عالی ممنونم لطفا ببخشید معذرت خواهش صبح ظهر عصر شب امروز
فردا دیروز هفته ماه سال ساعت دقیقه وقت کار خانه خونه مدرسه دانشگاه شهر تهران ایران
غذا آب چای قهوه نان دوست دوستان خانواده مادر پدر خواهر برادر بچه پیام تلفن تماس جلسه
ایمیل خداحافظ دیدار ملاقات منتظر آماده تمام شروع پایان سوال جواب مشکل خبر اطلاعات
درخواست ارسال دریافت بررسی انجام امکان نیاز کمک پیشنهاد نظر موافق مخالف درست اشتباه
واقعا همچنین البته بنابراین چون اگر وقتی تا که را به از در با برای روی زیر پیش بعد
قبل بین همه هیچ چند چه چرا کجا کی چگونه چقدر یکی دو سه چهار پنج شش هفت هشت نه ده
صد هزار میلیون ریال تومان پول خرید فروش قیمت بازار مغازه رستوران سفر سفرخوش تعطیلات
کتاب فیلم موسیقی بازی ورزش فوتبال درس کلاس معلم دانشجو پزشک بیمار بیمارستان دارو
سلامت درد سرما گرما باران برف هوا آفتاب زمستان تابستان بهار پاییز
منزل پذیرایی آشپزخانه اتاق ماشین اتوبوس مترو تاکسی بلیط فرودگاه قطار مسیر جاده
کجایی کجاست بیا بریم بیاید برو بگو بگم بگیر بده دیدم دیدی شنیدم گفت گفتم
خواندم نوشتم خریدم فروختم رفتم آمد آمدی برگشتم ماندم نشستم خوابیدم بیدار شدم
دوستم عزیزم جانم عزیز گرامی محبت لطف احترام سلامتی موفق موفقیت امیدوارم امید
""".split()

# نرمال‌سازی: «می‌شود» و مانند آن با نیم‌فاصله نوشته شود تا با تایپ کاربر یکی شود
PERSIAN_FIXUPS = {
    "میشود": "می" + ZWNJ + "شود",
    "میشه": "می" + ZWNJ + "شه",
    "میکنم": "می" + ZWNJ + "کنم",
    "میکنی": "می" + ZWNJ + "کنی",
    "میخواهم": "می" + ZWNJ + "خواهم",
    "میخوام": "می" + ZWNJ + "خوام",
    "میتوانم": "می" + ZWNJ + "توانم",
    "میتونم": "می" + ZWNJ + "تونم",
    "نمیشود": "نمی" + ZWNJ + "شود",
    "نمیکنم": "نمی" + ZWNJ + "کنم",
    "امکانپذیر": "امکان" + ZWNJ + "پذیر",
    "سفرخوش": "سفر خوش",
    "خداحافظ": "خدا حافظ",
}

ENGLISH_PHRASES = """
i am | i have | i will | i can | i think | i need | i want | i love | i know
i don't | i agree | i'm not | i'm going | i'm sorry | i'm fine | i'm on
do you | are you | can you | will you | did you | have you | would you
how are | how is | how much | how many | how long | how about
what is | what are | what time | what about | where are | where is | when is
who is | why not | thank you | thanks for | thanks a lot
good morning | good night | good luck | good idea | good evening | good afternoon
good job | well done | long time | see you | talk soon | take care | happy birthday
let me | let us | just a | just now | a lot | a bit | a few
at the | in the | on the | to the | for the | with the | of the | is the | at home
at work | in town | on my way | right now | right here | be right | next week
last night | this morning | this evening | every day | some time | the same
the best | best regards | of course | of course not | no problem | no thanks
yes please | you too | me too | same here | not sure | sounds good | that's great
that's right | be careful | don't worry | call me | text me | send me | tell me
help me | give me | ask me | let me know | please let | please send | sorry for
wait for | work with | meet at | come back | go back | get back | find out
check the | make sure | looking forward | nice to | meet you | talk to | one more
one of | as soon | as well | by the | do not | did not | was not | were not
have to | has to | need to | want to | going to | used to | able to | lots of
kind of | sort of | too much | very good | so much | so good | all right
all the | any time | the same | a little | i hope | i guess | i mean | i see
you know | by the way | after that | before that | on time | in fact
""".strip().splitlines()

PERSIAN_PHRASES = """
سلام خوبی | خوبی چه | چه خبر | خبر جدید | ممنون از | از لطف | لطف شما
خیلی ممنون | خیلی خوب | خیلی زیاد | بسیار خوب | خوب است | بد نیست
حال شما | شما چطور | چطور هستی | من هستم | من می | میرم به | به خانه | در خانه
سر کار | به کار | کار می | میخواهم به | میخواهم بروم | باید بروم | باید ببینم
نمیدانم چه | میدانم که | فکر میکنم | گمان میکنم | امروز صبح | دیشب | فردا صبح
ساعت چند | چه زمانی | کجا هستی | کجا میروی | چرا نه | ممکن است | شاید هم
البته که | بدون شک | با هم | با شما | برای من | برای شما | از من | از شما
به من | به شما | روز خوبی | شب بخیر | صبح بخیر | عصر بخیر | تولدت مبارک
سال نو | نوروز مبارک | خدا حافظ | تا فردا | تا بعد | به امید | امید دیدار
در خدمت | خدمت شما | سلامت باشید | مراقب خودت | خوب باشی | موفق باشی
لطفا صبر | صبر کنید | منتظر هستم | تماس بگیر | پیام بده | خبر بده | اطلاع بده
بررسی میکنم | انجام میدهم | ارسال میکنم | دریافت کردم | متوجه شدم
بی زحمت | دست شما | درد نکنه | چشم حتما | باشه پس | پس کی | کی میای
بیا پیش | بریم بیرون | بیرون غذا | غذا بخوریم | قهوه بخوریم | چای میخوری
نوش جان | دستت درد | خسته نباشی | خوش آمدی | صفا کردی | لطف داری
مسیر خوبی | پرواز خوبی | سفر خوش | وقت بخیر | روز بخیر | ظهر بخیر
حالا چه | بعدش چه | دیگه چه | چیز دیگه | هر چی | همه چی | هیچی نه
بلدم نه | میدونم | نمیدونم | یادم رفت | یادت نره | فراموش نکن
""".strip().splitlines()


def is_persian_word(word):
    if not word:
        return False
    if len(word) < 2 or len(word) > 14:
        return False
    allowed_extra = {ZWNJ}
    for ch in word:
        code = ord(ch)
        if ch in allowed_extra:
            continue
        if 0x0621 <= code <= 0x064A:
            continue
        if 0x066E <= code <= 0x06D3:
            continue
        if 0x06FA <= code <= 0x06FF:
            continue
        return False
    # اعراب و کشیده
    for ch in word:
        code = ord(ch)
        if 0x064B <= code <= 0x0652 or code == 0x0670 or code == 0x0640:
            return False
    return True


def is_english_word(word):
    if not word:
        return False
    if word in ("a", "i"):
        return True
    if len(word) < 2 or len(word) > 18:
        return False
    for ch in word:
        if not (ch.isalpha() and ord(ch) < 128) and ch not in "'":
            return False
    return True


def push(seen, ordered, word):
    key = word.replace(ZWNJ, "").lower()
    if key in seen:
        return
    seen.add(key)
    ordered.append(word)


def build_persian(path, limit):
    with io.open(path, encoding="utf-8") as handle:
        raw = json.load(handle)
    items = [(word, int(count)) for word, count in raw.items()]
    items.sort(key=lambda pair: pair[1], reverse=True)
    seen = set()
    ordered = []
    for word in PERSIAN_BOOST:
        fixed = PERSIAN_FIXUPS.get(word, word)
        for part in fixed.split():
            if is_persian_word(part):
                push(seen, ordered, part)
    for word, _count in items:
        if len(ordered) >= limit:
            break
        if is_persian_word(word):
            push(seen, ordered, word)
    return ordered[:limit]


def build_english(path, limit):
    seen = set()
    ordered = []
    for word in ENGLISH_BOOST:
        word = word.strip().lower()
        if is_english_word(word):
            push(seen, ordered, word)
    with io.open(path, encoding="utf-8") as handle:
        for line in handle:
            if len(ordered) >= limit:
                break
            word = line.strip().lower()
            if is_english_word(word):
                push(seen, ordered, word)
    return ordered[:limit]


def chunk_words(words, budget=100):
    chunks = []
    current = []
    length = 0
    for word in words:
        if length + len(word) + 1 > budget and current:
            chunks.append(" ".join(current))
            current = []
            length = 0
        current.append(word)
        length += len(word) + 1
    if current:
        chunks.append(" ".join(current))
    return chunks


def vb_string(value):
    return '"' + value.replace('"', '""') + '"'


def emit_array(name, chunks, indent="        "):
    lines = ["    Private Shared ReadOnly " + name + " As String() = New String() { _"]
    for index, chunk in enumerate(chunks):
        suffix = ", _" if index < len(chunks) - 1 else "}"
        lines.append(indent + vb_string(chunk) + suffix)
    return "\n".join(lines)


def emit_phrases(name, phrases):
    lines = ["    Private Shared ReadOnly " + name + " As String() = New String() { _"]
    for index, phrase in enumerate(phrases):
        suffix = ", _" if index < len(phrases) - 1 else "}"
        lines.append("        " + vb_string(phrase.strip()) + suffix)
    return "\n".join(lines)


HEADER = u'''Option Strict On
Option Explicit On

Imports System

\'\'\' <summary>
\'\'\' داده‌های زبانی برنامه: فهرست کلمات پرکاربرد (مرتب بر اساس فراوانی) و عبارت‌های پرکاربرد.
\'\'\' این فایل به‌صورت خودکار توسط tools/build_language_data.py ساخته می‌شود؛ دستی ویرایش نکنید.
\'\'\' Built-in language data: frequency ranked word lists and common phrases.
\'\'\' Sources: google-10000-english (English) and
\'\'\' m3hrdadfi/persian-words-frequency (Persian, Apache-2.0) — see README.
\'\'\' </summary>
Friend NotInheritable Class LanguageData

    Private Sub New()
    End Sub

    Private Shared _englishCache As String = Nothing
    Private Shared _persianCache As String = Nothing

    \'\'\' <summary>کلمات یک زبان به‌صورت یک رشتهٔ جداشده با فاصله، از پرتکرارترین شروع می‌شود.</summary>
    Friend Shared Function RankedWords(language As String) As String
        If Lang.IsPersian(language) Then
            If _persianCache Is Nothing Then _persianCache = String.Join(" ", PersianWordChunks)
            Return _persianCache
        End If
        If _englishCache Is Nothing Then _englishCache = String.Join(" ", EnglishWordChunks)
        Return _englishCache
    End Function

    \'\'\' <summary>عبارت‌های پرکاربرد برای ساخت مدل دوکلمه‌ای.</summary>
    Friend Shared Function Phrases(language As String) As String()
        If Lang.IsPersian(language) Then Return PersianPhrases
        Return EnglishPhrases
    End Function

'''


def main():
    parser = argparse.ArgumentParser()
    parser.add_argument("--input", default="/tmp/data", help="folder holding en.txt and word_count.json")
    parser.add_argument("--output", default="src/SuggestWords/Core/LanguageData.vb")
    parser.add_argument("--english", type=int, default=3000)
    parser.add_argument("--persian", type=int, default=3200)
    args = parser.parse_args()

    english_file = os.path.join(args.input, "en.txt")
    persian_file = os.path.join(args.input, "word_count.json")
    for path in (english_file, persian_file):
        if not os.path.exists(path):
            sys.stderr.write("input not found: %s (see header of this script)\n" % path)
            return 2

    english = build_english(english_file, args.english)
    persian = build_persian(persian_file, args.persian)

    parts = [HEADER, emit_array("EnglishWordChunks", chunk_words(english)), "",
             emit_array("PersianWordChunks", chunk_words(persian)), "",
             emit_phrases("EnglishPhrases", ENGLISH_PHRASES), "",
             emit_phrases("PersianPhrases", PERSIAN_PHRASES), "", "End Class", ""]
    data = "\n".join(parts)

    with io.open(args.output, "w", encoding="utf-8-sig", newline="\r\n") as handle:
        handle.write(data)

    print("english words: %d" % len(english))
    print("persian words: %d" % len(persian))
    print("english phrases: %d" % len(ENGLISH_PHRASES))
    print("persian phrases: %d" % len(PERSIAN_PHRASES))
    print("written: %s" % args.output)
    return 0


if __name__ == "__main__":
    sys.exit(main())
