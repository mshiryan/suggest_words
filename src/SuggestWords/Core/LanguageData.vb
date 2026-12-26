Option Strict On
Option Explicit On

Imports System

''' <summary>
''' داده‌های زبانی برنامه: فهرست کلمات پرکاربرد (مرتب بر اساس فراوانی) و عبارت‌های پرکاربرد.
''' این فایل به‌صورت خودکار توسط tools/build_language_data.py ساخته می‌شود؛ دستی ویرایش نکنید.
''' Built-in language data: frequency ranked word lists and common phrases.
''' Sources: google-10000-english (English) and
''' m3hrdadfi/persian-words-frequency (Persian, Apache-2.0) — see README.
''' </summary>
Friend NotInheritable Class LanguageData

    Private Sub New()
    End Sub

    Private Shared _englishCache As String = Nothing
    Private Shared _persianCache As String = Nothing

    ''' <summary>کلمات یک زبان به‌صورت یک رشتهٔ جداشده با فاصله، از پرتکرارترین شروع می‌شود.</summary>
    Friend Shared Function RankedWords(language As String) As String
        If Lang.IsPersian(language) Then
            If _persianCache Is Nothing Then _persianCache = String.Join(" ", PersianWordChunks)
            Return _persianCache
        End If
        If _englishCache Is Nothing Then _englishCache = String.Join(" ", EnglishWordChunks)
        Return _englishCache
    End Function

    ''' <summary>عبارت‌های پرکاربرد برای ساخت مدل دوکلمه‌ای.</summary>
    Friend Shared Function Phrases(language As String) As String()
        If Lang.IsPersian(language) Then Return PersianPhrases
        Return EnglishPhrases
    End Function


    Private Shared ReadOnly EnglishWordChunks As String() = New String() { _
        "i you the to a and it is that in of me my we he she they what this have not for on with do be at by", _
        "from or an but if can will just get go got how are was were when who why where all so up out about", _
        "now time day today tomorrow yesterday please thanks thank hello hi hey yes no okay sorry sure good", _
        "great nice cool fine well love need want know think see come take give make say tell ask help work", _
        "home phone call text message email meeting lunch coffee dinner breakfast morning evening night wait", _
        "later soon again every always never maybe really very too also because there here something", _
        "anything nothing everything someone anyone people friend family mom dad bye welcome send check look", _
        "feel keep let put find try leave stop start open close buy pay read write walk talk live move turn", _
        "show hear play run eat drink sleep study learn happen change watch follow create speak believe hold", _
        "bring sit stand lose meet include continue set few many much more most other another each both same", _
        "different new old big small long short high low right left next last first second third happy sad", _
        "tired busy free ready ok dear as your us page has search our one information site may which their", _
        "news use any only his contact business web pm view online am been would services some these click", _
        "its like service than price date back top had list name over state year into two health world re", _
        "used products music data them should product system post her city add policy number such available", _
        "copyright support after best software then jan video info rights public books school through links", _
        "review years order privacy book items company group user said de does under general research", _
        "university january mail full map reviews program life games way days management part could united", _
        "hotel real item international center ebay must store travel comments made development report off", _
        "member details line terms before hotels did type local those using results office education", _
        "national car design posted internet address community within states area dvd shipping reserved", _
        "subject between forum based code even black special prices website index being women sign file link", _
        "technology south case project pages uk version section own found sports house related security", _
        "county american photo game members power while care network down computer systems three total place", _
        "end following download him without per access north resources current posts media law control water", _
        "history pictures size art personal since including guide shop directory board location white rating", _
        "rate government children during usa return students shopping account times sites level digital", _
        "profile previous form events john main hours image department title description non insurance shall", _
        "property class cd still money quality listing content country private little visit save tools reply", _
        "customer december compare movies college value article york man card jobs provide food source", _
        "author press sale around print course job canada process teen room stock training credit point join", _
        "science men categories advanced west sales english team estate box conditions select windows photos", _
        "gay thread week category note large gallery table register however june october november market", _
        "library action series model features air industry plan human provided tv required hot accessories", _
        "cost movie forums march la september better questions july yahoo going medical test dec server pc", _
        "application cart staff articles san feedback looking issues april users complete street topic", _
        "comment financial things working against standard tax person below mobile less blog party payment", _
        "equipment login student programs offers legal above recent park stores side act problem red memory", _
        "performance social august quote language story sell options experience rates key body young america", _
        "important field east paper single ii age activities club example girls additional password latest", _
        "road gift question changes ca hard texas oct four poker status browse issue range building seller", _
        "court february result audio light war nov offer blue groups al easy given files event release", _
        "analysis request fax china making picture needs possible might professional yet month major star", _
        "areas future space committee hand sun cards problems london washington rss become interest id child", _
        "enter california share similar garden schools million added reference companies listed baby", _
        "learning energy delivery net popular term film stories computers journal reports co central images", _
        "president notice original head radio until cell color self council away includes track australia", _
        "discussion archive once others entertainment agreement format least society months log safety", _
        "friends faq trade edition cars messages marketing further updated association able having provides", _
        "david fun already green studies common drive specific several gold feb living sep collection called", _
        "arts lot display limited powered solutions means director daily beach past natural whether due et", _
        "electronics five upon period planning database says official weather mar land average done", _
        "technical window france pro region island record direct microsoft conference environment records st", _
        "district calendar costs style url front statement update parts aug ever downloads early miles sound", _
        "resource present applications either ago document word works material bill apr written federal", _
        "hosting rules final adult tickets thing centre requirements via cheap kids finance true minutes", _
        "else mark rock gifts europe reading topics bad individual tips plus auto cover usually edit", _
        "together videos percent fast function fact unit getting global tech far economic en player projects", _
        "lyrics often subscribe submit germany amount included though bank risk deals various words linux", _
        "jul production commercial james weight town heart advertising received choose treatment newsletter", _
        "archives points knowledge magazine error camera jun girl currently construction toys registered", _
        "clear golf receive domain methods chapter makes protection policies loan wide beauty manager india", _
        "position taken sort listings models michael known half cases step engineering florida simple quick", _
        "none wireless license paul friday lake whole annual published basic sony shows corporate google", _
        "church method purchase customers active response practice hardware figure materials fire holiday", _
        "chat enough designed along among death writing speed html countries loss face brand discount higher", _
        "effects created remember standards oil bit yellow political increase advertise kingdom base near", _
        "environmental thought stuff french storage oh japan doing loans shoes entry stay nature orders", _
        "availability africa summary mean growth notes agency king monday european activity copy although", _
        "drug pics western income force cash employment overall bay river commission ad package contents", _
        "seen players engine port album regional supplies started administration bar institute views plans", _
        "double dog build screen exchange types sponsored lines electronic across benefits needed season", _
        "apply held ny printer condition effective organization effect asked eur mind sunday selection", _
        "casino pdf lost tour menu volume cross mortgage hope silver corporation wish inside solution mature", _
        "role rather weeks addition came supply certain usr executive running lower necessary union jewelry", _
        "according dc clothing mon com particular names robert homepage hour gas skills six bush islands", _
        "advice career military rental decision british teens pre huge sat woman facilities zip bid kind", _
        "sellers middle cable opportunities taking values division coming tuesday object lesbian appropriate", _
        "machine logo length actually score statistics client returns capital sample investment sent shown", _
        "saturday christmas england culture band flash ms lead george choice went starting registration fri", _
        "thursday courses consumer airport foreign artist outside furniture levels channel letter mode", _
        "phones ideas wednesday structure fund summer allow degree contract button releases wed homes super", _
        "male matter custom virginia almost took located multiple asian distribution editor inn industrial", _
        "cause potential song cnet ltd los hp focus late fall featured idea rooms female responsible inc", _
        "communications win associated thomas primary cancer numbers reason tool browser spring foundation", _
        "answer voice eg friendly schedule documents communication purpose feature bed comes police everyone", _
        "independent ip approach cameras brown physical operating hill maps medicine deal ratings chicago", _
        "forms glass tue smith wanted developed safe unique survey prior telephone sport feed animal sources", _
        "mexico population pa regular secure navigation operations therefore simply evidence station", _
        "christian round paypal favorite understand option master valley recently probably thu rentals sea", _
        "built publications blood cut worldwide improve connection publisher hall larger anti networks earth", _
        "parents nokia impact transfer introduction kitchen strong tel carolina wedding properties hospital", _
        "ground overview ship accommodation owners disease tx excellent paid italy perfect hair opportunity", _
        "kit classic basis command cities william express award distance tree peter assessment ensure thus", _
        "wall ie involved el extra especially interface partners budget rated guides success maximum ma", _
        "operation existing quite selected boy amazon patients restaurants beautiful warning wine locations", _
        "horse vote forward flowers stars significant lists technologies owner retail animals useful", _
        "directly manufacturer ways est son providing rule mac housing takes iii gmt catalog searches max", _
        "trying mother authority considered told xml traffic programme joined input strategy feet agent", _
        "valid bin modern senior ireland teaching door grand testing trial charge units instead canadian", _
        "normal wrote enterprise ships entire educational md leading metal positive fl fitness chinese", _
        "opinion mb asia football abstract uses output funds mr greater likely develop employees artists", _
        "alternative processing responsibility resolution java guest seems publication pass relations trust", _
        "van contains session multi photography republic fees components vacation century academic", _
        "assistance completed skin graphics indian prev ads mary il expected ring grade dating pacific", _
        "mountain organizations pop filter mailing vehicle longer consider int northern behind panel floor", _
        "german buying match proposed default require iraq boys outdoor deep otherwise allows rest protein", _
        "plant reported hit transportation mm pool mini politics partner disclaimer authors boards faculty", _
        "parties fish membership mission eye string sense modified pack released stage internal goods", _
        "recommended born unless richard detailed japanese race approved background target except character", _
        "usb maintenance ability functions ed moving brands places php pretty trademarks phentermine spain", _
        "southern yourself etc winter battery youth pressure submitted boston debt keywords medium", _
        "television interested core break purposes throughout sets dance wood msn itself defined papers", _
        "playing awards fee studio reader virtual device established answers rent las remote dark", _
        "programming external apple le regarding instructions min offered theory enjoy remove aid surface", _
        "minimum visual host variety teachers isbn martin manual block subjects agents increased repair fair", _
        "civil steel understanding songs fixed wrong beginning hands associates finally az updates desktop", _
        "classes paris ohio gets sector capacity requires jersey un fat fully father electric saw", _
        "instruments quotes officer driver businesses dead respect unknown specified restaurant mike trip", _
        "pst worth mi procedures poor teacher eyes relationship workers farm georgia peace traditional", _
        "campus tom showing creative coast benefit progress funding devices lord grant sub agree fiction", _
        "sometimes watches careers beyond goes families led museum themselves fan transport interesting", _
        "blogs wife evaluation accepted former implementation ten hits zone complex th cat galleries", _
        "references die presented jack flat flow agencies literature respective parent spanish michigan", _
        "columbia setting dr scale economy highest helpful monthly critical frame musical definition", _
        "secretary angeles networking path australian employee chief gives kb bottom magazines packages", _
        "detail francisco laws changed pet heard begin individuals colorado royal clean switch russian", _
        "largest african guy titles relevant guidelines justice connect bible dev cup basket applied weekly", _
        "vol installation described demand pp suite vegas na square chris attention advance skip diet army", _
        "auction gear lee os difference allowed correct charles nation selling lots piece sheet firm seven", _
        "older illinois regulations elements species jump cells module resort facility random pricing dvds", _
        "certificate minister motion looks fashion directions visitors documentation monitor trading forest", _
        "calls whose coverage couple giving chance vision ball ending clients actions listen discuss accept", _
        "automotive naked goal successful sold wind communities clinical situation sciences markets lowest", _
        "highly publishing appear emergency developing lives currency leather determine temperature palm", _
        "announcements patient actual historical stone bob commerce ringtones perhaps persons difficult", _
        "scientific satellite fit tests village accounts amateur ex met pain xbox particularly factors www", _
        "settings buyer cultural steve easily oral ford poster edge functional root au fi closed holidays", _
        "ice pink zealand balance monitoring graduate replies shot nc architecture initial label thinking", _
        "scott llc sec recommend canon league waste minute bus provider optional dictionary cold accounting", _
        "manufacturing sections chair fishing effort phase fields bag fantasy po letters motor va professor", _
        "context install shirt apparel generally continued foot mass crime count breast techniques ibm rd", _
        "johnson sc quickly dollars websites religion claim driving permission surgery patch heat wild", _
        "measures generation kansas miss chemical doctor task reduce brought himself nor component enable", _
        "exercise bug santa mid guarantee leader diamond israel se processes soft servers alone meetings", _
        "seconds jones arizona keyword interests flight congress fuel username produced italian paperback", _
        "classifieds supported pocket saint rose freedom argument competition creating jim drugs joint", _
        "premium providers fresh characters attorney upgrade di factor growing thousands km stream", _
        "apartments pick hearing eastern auctions therapy entries dates generated signed upper", _
        "administrative serious prime samsung limit began louis steps errors shops del efforts informed ga", _
        "ac thoughts creek ft worked quantity urban practices sorted reporting essential myself tours", _
        "platform load affiliate labor immediately admin nursing defense machines designated tags heavy", _
        "covered recovery joe guys integrated configuration merchant comprehensive expert universal protect", _
        "drop solid cds presentation languages became orange compliance vehicles prevent theme rich im", _
        "campaign marine improvement vs guitar finding pennsylvania examples ipod saying spirit ar claims", _
        "challenge motorola acceptance strategies mo seem affairs touch intended towards sa goals hire", _
        "election suggest branch charges serve affiliates reasons magic mount smart talking gave ones latin", _
        "multimedia xp avoid certified manage corner rank computing oregon element birth virus abuse", _
        "interactive requests separate quarter procedure leadership tables define racing religious facts", _
        "kong column plants faith chain developer identify avenue missing died approximately domestic", _
        "sitemap recommendations moved houston reach comparison mental viewed moment extended sequence inch", _
        "attack centers opening damage lab reserve recipes cvs gamma plastic produce snow placed truth", _
        "counter failure follows eu weekend dollar camp ontario automatically des minnesota films bridge", _
        "native fill williams movement printing baseball owned approval draft chart played contacts cc jesus", _
        "readers clubs lcd wa jackson equal adventure matching offering shirts profit leaders posters", _
        "institutions assistant variable ave dj advertisement expect parking headlines compared determined", _
        "wholesale workshop russia gone codes kinds extension seattle statements golden completely teams", _
        "fort cm wi lighting senate forces funny brother gene turned portable tried electrical applicable", _
        "disc returned pattern ct boat named theatre laser earlier manufacturers sponsor classical icon", _
        "warranty dedicated indiana direction harry basketball objects ends delete assembly nuclear taxes", _
        "mouse signal criminal issued brain sexual wisconsin powerful dream obtained false da cast flower", _
        "felt personnel passed supplied identified falls pic soul aids opinions promote stated stats hawaii", _
        "professionals appears carry flag decided nj covers hr em advantage designs maintain tourism", _
        "priority newsletters adults clips savings iv graphic atom payments rw estimated binding brief ended", _
        "winning eight anonymous iron straight script served wants miscellaneous prepared void dining alert", _
        "integration atlanta dakota tag interview mix framework disk installed queen vhs credits clearly fix", _
        "handle sweet desk criteria pubmed dave massachusetts diego hong vice associate ne truck behavior", _
        "enlarge ray frequently revenue measure changing votes du duty looked discussions bear gain festival", _
        "laboratory ocean flights experts signs lack depth iowa whatever logged laptop vintage train exactly", _
        "dry explore maryland spa concept nearly eligible checkout reality forgot handling origin knew", _
        "gaming feeds billion destination scotland faster intelligence dallas bought con ups nations route", _
        "followed specifications broken tripadvisor frank alaska zoom blow battle residential anime", _
        "decisions industries protocol query clip partnership editorial nt expression es equity provisions", _
        "speech wire principles suggestions rural shared sounds replacement tape strategic judge spam", _
        "economics acid bytes cent forced compatible fight apartment height null zero speaker filed gb", _
        "netherlands obtain bc consulting recreation offices designer remain managed pr failed marriage roll", _
        "korea banks fr participants secret bath aa kelly leads negative austin favorites toronto theater", _
        "springs missouri andrew var perform healthy translation estimates font assets injury mt joseph", _
        "ministry drivers lawyer figures married protected proposal sharing philadelphia portal waiting", _
        "birthday beta fail gratis banking officials brian toward won slightly assist conduct contained", _
        "lingerie legislation calling parameters jazz serving bags profiles miami comics matters houses doc", _
        "postal relationships tennessee wear controls breaking combined ultimate wales representative", _
        "frequency introduced minor finish departments residents noted displayed reduced physics rare spent", _
        "performed extreme samples davis daniel bars reviewed row oz forecast removed helps singles", _
        "administrator cycle amounts contain accuracy dual rise usd mg bird pharmacy brazil creation static", _
        "scene hunter addresses lady crystal famous writer chairman violence fans oklahoma speakers academy", _
        "dynamic gender permanent agriculture dell cleaning constitutes portfolio practical delivered", _
        "collectibles infrastructure exclusive seat concerns vendor originally intel utilities philosophy", _
        "regulation officers reduction aim bids referred supports nutrition recording regions junior toll", _
        "les cape ann rings meaning tip secondary wonderful mine ladies henry ticket announced guess agreed", _
        "prevention whom ski soccer math import posting presence instant mentioned automatic healthcare", _
        "viewing maintained ch increasing majority connected christ dan dogs sd directors aspects austria", _
        "ahead moon participation scheme utility preview fly manner matrix containing combination devel", _
        "amendment despite strength guaranteed turkey libraries proper distributed degrees singapore", _
        "enterprises delta fear seeking inches phoenix rs convention shares principal daughter standing", _
        "comfort colors wars cisco ordering kept alpha appeal cruise bonus certification previously bookmark", _
        "buildings specials beat disney household batteries adobe smoking bbc becomes drives arms alabama", _
        "tea improved trees avg achieve positions dress subscription dealer contemporary sky utah nearby rom", _
        "carried exposure panasonic hide permalink signature gambling refer miller provision outdoors", _
        "clothes caused luxury babes frames certainly indeed newspaper toy circuit layer printed slow", _
        "removal easier src liability trademark hip printers faqs nine adding kentucky mostly eric spot", _
        "taylor trackback prints spend factory interior revised grow americans optical promotion relative", _
        "amazing clock dot hiv identity suites conversion feeling hidden reasonable victoria serial relief", _
        "revision broadband influence ratio pda importance rain onto dsl planet webmaster copies recipe zum", _
        "permit seeing proof dna diff tennis bass prescription bedroom empty instance hole pets ride", _
        "licensed orlando specifically tim bureau maine sql represent conservation pair ideal specs recorded", _
        "don pieces finished parks lawyers sydney stress cream ss runs trends yeah discover ap patterns", _
        "boxes louisiana hills javascript fourth nm advisor mn marketplace nd evil aware wilson shape", _
        "evolution irish certificates objectives stations suggested gps op remains acc greatest firms", _
        "concerned euro operator structures generic encyclopedia usage cap ink charts continuing mixed", _
        "census interracial peak"}

    Private Shared ReadOnly PersianWordChunks As String() = New String() { _
        "سلام ممنون مرسی خوبی خوبم چطوری چطور حالت شما من تو ما اون این آن هست هستم هستی نیست بود می‌شود", _
        "می‌شه می‌کنم می‌کنی می‌خواهم می‌خوام می‌توانم می‌تونم باید شاید حتما بله نه باشه بسیار خیلی زیاد کم", _
        "خوب بد عالی ممنونم لطفا ببخشید معذرت خواهش صبح ظهر عصر شب امروز فردا دیروز هفته ماه سال ساعت دقیقه", _
        "وقت کار خانه خونه مدرسه دانشگاه شهر تهران ایران غذا آب چای قهوه نان دوست دوستان خانواده مادر پدر", _
        "خواهر برادر بچه پیام تلفن تماس جلسه ایمیل خدا حافظ دیدار ملاقات منتظر آماده تمام شروع پایان سوال", _
        "جواب مشکل خبر اطلاعات درخواست ارسال دریافت بررسی انجام امکان نیاز کمک پیشنهاد نظر موافق مخالف درست", _
        "اشتباه واقعا همچنین البته بنابراین چون اگر وقتی تا که را به از در با برای روی زیر پیش بعد قبل بین", _
        "همه هیچ چند چه چرا کجا کی چگونه چقدر یکی دو سه چهار پنج شش هفت هشت ده صد هزار میلیون ریال تومان پول", _
        "خرید فروش قیمت بازار مغازه رستوران سفر خوش تعطیلات کتاب فیلم موسیقی بازی ورزش فوتبال درس کلاس معلم", _
        "دانشجو پزشک بیمار بیمارستان دارو سلامت درد سرما گرما باران برف هوا آفتاب زمستان تابستان بهار پاییز", _
        "منزل پذیرایی آشپزخانه اتاق ماشین اتوبوس مترو تاکسی بلیط فرودگاه قطار مسیر جاده کجایی کجاست بیا بریم", _
        "بیاید برو بگو بگم بگیر بده دیدم دیدی شنیدم گفت گفتم خواندم نوشتم خریدم فروختم رفتم آمد آمدی برگشتم", _
        "ماندم نشستم خوابیدم بیدار شدم دوستم عزیزم جانم عزیز گرامی محبت لطف احترام سلامتی موفق موفقیت", _
        "امیدوارم امید است یک خود یا هم دارد بر کرد نیز استفاده اما شده شد قرار کنید می‌کند او هر دیگر شرکت", _
        "مورد کند هستند وجود پس عنوان صورت آن‌ها روز جدید حال نام کشور شود دست بیشتر می‌کنند رو باشد دارند", _
        "زمان کردن تولید کنند توسط وی می‌تواند می‌دهد همین اینکه آمریکا افزایش بخش کرده توجه شدن تنها", _
        "می‌توان زیادی می‌توانید داد ایجاد همراه نشان اعلام برخی مانند مختلف حتی افراد دلیل بسیاری باعث", _
        "ادامه کاهش زندگی سیستم ولی گوشی داشت درصد پیدا اصلی طراحی اشاره ممکن راه ارائه انتخاب گذشته مردم", _
        "کاربران بار می‌شوند بیش گزارش نسبت بدون میان بزرگ سازمان دارای نفر برنامه اول اولین منتشر تغییر", _
        "معرفی قابل تیم جهان دلار موضوع وارد اپل کنیم بهترین ملی مدل دولت زمانی دیگری حدود نوع ساخت بالا", _
        "عرضه می‌باشد دستگاه کردند جمله محصولات هوشمند طریق همان سر توسعه بوده محصول کنار شکل منطقه فقط یعنی", _
        "گروه آغاز واقع زبان خودرو شامل تعداد ندارد می‌توانند کسب گوگل دوم میزان تاریخ اساس دوربین مثل", _
        "شده‌اند چنین بهتر باز نفت حضور طول هنوز نمایش بیشتری سطح جهانی شرایط دهد تبدیل می‌رسد مصرف ثبت سایت", _
        "شده‌است جای طور جمهوری برابر گرفت سرعت مهم بودن اجتماعی طی مدت هایی هدف داده مربوط آینده نتیجه رئیس", _
        "سامسونگ فعالیت مشخص زمینه حاضر لازم میلادی علاوه دنبال مناسب گرفته کرده‌اند بهره استان موجود اثر", _
        "روش تحت سوی چیزی دوره طرح درباره بی نقش اسلامی کاری می‌دهند رشد کامل سایر سمت خدمات مواد مرکز رنگ", _
        "مدیریت فناوری صفحه زمین می‌گیرد دور پرداخت فکر می‌گوید شدند نسخه حالا سپس اضافه دنیا کنترل دارید", _
        "معمولا دهید داخلی تلاش قدرت قابلیت غیر انرژی بودند یه جنگ می‌رود مثال چین شوند تصمیم تشکیل عمل", _
        "آیفون کرونا قسمت سری فضای تجربه نزدیک کمی جهت موارد یاد اختیار تصویر اقتصادی کیفیت موبایل مشاهده", _
        "قصد شبکه ارتباط فرد دادن کاملا کمتر وزارت ایرانی کوچک همکاری آیا حالی هنگام مجموعه مشکلات آموزش", _
        "عملکرد میلیارد برگزار وزیر مالی کل بدن انواع اقدام همیشه کشورهای اپلیکیشن خاطر شرکت‌های باشید گلکسی", _
        "صنعت بیماری گاز احتمالا انتظار خارج بیان عمومی سازی کمپانی می‌کنیم پی متحده محل حوزه کاربر حرکت", _
        "پشتیبانی گوشی‌های می‌کنید خاص دوران کسی اجرای طبق ایالات نخستین دسترسی تمامی رسمی بعدی نمایشگر گفته", _
        "داخل رسید کلی اکنون به‌طور وضعیت جریان فراهم محیط اخیر بلکه طبیعی ابتدا خودش فعال بخشی جدیدی پر", _
        "داشتن قانون منابع اندروید طرف اینترنت نسل عامل تهیه احتمال ویژه می‌کرد اجرا انتقال پروژه نهایت", _
        "بهبود می‌آید زیرا کافی کننده هزینه ارزش نصب شورای اروپا انسان مجلس خط تصاویر شخصی فصل مایکروسافت", _
        "تقریبا گرفتن متفاوت محسوب آخرین مدیر باشند داستان پایین اهمیت حساب سرمایه یافت سعی حد ویروس عراق", _
        "دهند مرحله ورود ترتیب انتشار سال‌های افرادی خارجی مجهز پشت هستید سوم مقابل باتری داشته نقل می‌شد", _
        "سخت اندازه رابطه سرویس پاسخ مناطق داریم درآمد اجازه چندین شاهد سیاسی حفظ مرکزی ساده حل به‌عنوان اس", _
        "مشتریان تشخیص اتفاق مشابه منظور نرم آثار پخش جامعه روسیه امنیت تعیین نیروهای چشم زنان حمایت دنیای", _
        "بالای موجب خصوص امور فشار مطرح اعضای حقوق درمان احساس متر نگاه امسال اولیه حمله بعضی عدم مقایسه", _
        "صحبت سبک مجازی شوید تغییرات آقای ویندوز مقاله جلوگیری روند همچون عضو کیلومتر همچنان ساخته نکته وب", _
        "دوباره آمریکایی نور می‌برد مرگ تجاری واحد مختلفی عکس جان بین‌المللی جنوبی تامین جایی تاریخی جنوب", _
        "مثلا موتور ویژگی‌های فاصله بازی‌های آنلاین توی مقدار گاهی حداقل علی براساس شمال داشتند رفت کنم", _
        "رسیدن منجر نیروی آزاد مطالعه آنجا تکنولوژی کودکان رونمایی نتایج آلمان قبلی حذف علت شکست انگلیسی", _
        "باقی علمی فرانسه شمار قادر آنچه برند بحث محمد تاثیر متوجه برنامه‌های درون خاصی واقعی وزن دچار", _
        "دیگران اغلب مهم‌ترین دانش جذب جمعیت جاری کاربری هستیم اینجا بگیرید خودروهای سفید راحتی دهه آمار", _
        "امکانات ندارند نبود نخست غذایی بانک چیز پزشکی کارت فرهنگی نهایی علیه انتخابات کودک یکدیگر حافظه", _
        "نظامی نمود کدام تاکنون تن گذاری صدای گرم نظیر بسته کره شهرستان فنی مقامات درجه تعریف جالب پوست", _
        "مواجه محلی بیرون جمع معروف به‌صورت افزود رخ شبیه مسابقات بنا دسته تازه گل قدیمی کردم شهری آشنا", _
        "جایزه برخوردار سریع کوتاه اصفهان عملیات فعالیت‌های دید نرخ واقعیت مسئله گردشگری ساله مشغول تنظیم", _
        "محدود می‌گویند سی کارهای نوعی پیشرفت زن ترکیب ظاهر اینچی شمالی شبکه‌های بگیرد امنیتی مطلب نمونه", _
        "گسترش گیگابایت شناسایی اقتصاد مراجعه توانایی می‌کردند ویژگی فرهنگ حرفه‌ای امر مرتبط دستور نباید", _
        "کسانی رشته شارژ تمرکز پایه حمل دیجیتال جا درک مراسم علوم زیبا نسخه‌ی خون ماده ذکر بالایی شماره", _
        "مشتری دقت برد آورد ظرفیت بزرگی بتواند ضمن تحقیقات مشترک روابط امروزه قرن حجم برگزاری تفاوت بوده‌است", _
        "سن هند صورتی مستقیم حاصل گیری میدان شدت تاکید روشن روش‌های رقابت دولتی نمایشگاه خودروی می ترکیه حس", _
        "صنایع کشف اکثر خودتان مصنوعی خبری ابزار سراسر آزمایش ثیر یادگیری معنی دادند دقیق توضیح استاندارد", _
        "غربی اعمال اختصاص ساختمان اینترنتی کد هواوی حق پلیس حزب رایگان مدتی رفتن رم فارسی بلند آخر متن", _
        "نیستند سبب ثانیه علاقه دستگاه‌های گونه چیست خواب نقاط اظهار ناشی خصوصی می‌گیرند شدید فردی قوانین", _
        "زاده محتوای روزانه پلاس نمی‌شود می‌گردد آسیب ارتش باشگاه پوشش خطر پرو مکان معماری ذخیره برق مدل‌های", _
        "اطراف چندان لذت عبور بخش‌های جذاب دسترس طولانی جدا عهده رفتار فوق آموزشی هتل لحاظ فضایی لیست شاه", _
        "بروز افغانستان سنتی نوشته آنکه حرف صنعتی بالاتر هوش حکومت ال ثابت اینستاگرام عمر معاون انقلاب سود", _
        "مدیران راهی مخصوص رفته ریاست همه‌ی توافق روستا چینی روزهای بیشترین تجهیزات مسائل هسته‌ای شنبه بن", _
        "نقطه اساسی دیدن برسد قالب آنان جی اداره دی ذهن اطلاعاتی جایگاه آبی مرد بازگشت غرب منتقل مثبت انسانی", _
        "سوخت داره شهرهای اعتماد ای هنر جدی شخص تلویزیون بریتانیا وسیله بزرگترین کامپیوتر اگرچه شرقی سهم", _
        "مهمی چاپ ترک اهداف تصور ژاپن گوش اهل تقویت رقم خریداری فرایند تجارت صرف پرواز بدانید بندی مراکز جز", _
        "ساختار ترامپ قابلیت‌های هوایی داده‌اند فهرست آمده مشخصات اصلا منبع مغز هرچند فرصت صدا عدد منفی", _
        "قرارداد افزار سهام شرکت‌ها سونی تعدادی ازدواج مقام ضد کردیم کرده‌است زنده زدن مفید بازدید مدیرعامل", _
        "توصیه خودم مهر گزینه همزمان ارتباطات برخورد سیاه تبلیغات زیبایی خارجه پست مراحل پارک بازاریابی عقب", _
        "رفع توان رعایت مناسبی نکنید دکتر تقسیم اسرائیل اشتراک نگه شخصیت فعلی دیگه متصل رد مذکور خاک اجرایی", _
        "ایمنی جلب اصل توانست اوایل مجبور هنری ایده جایگزین ارشد بدین بتوانند تایید تست همانند همواره", _
        "اتحادیه سریال نیمه حقیقت عبارت دانلود هنگامی المللی مبتنی معنای سیستم‌های نفتی سبز امتیاز مجموع", _
        "واکنش گردید ملل گروهی خودکار لباس درباره‌ی قانونی عوامل دومین مگاپیکسلی صوتی ارز فروشگاه بینی", _
        "بهداشت تبلت نمی‌کند تحلیل اقدامات اطمینان دارم مسابقه نوشتن باور بودجه موقعیت بهتری نوت درصدی خیر", _
        "جلو تحصیل هوای برتر سرمایه‌گذاری عادی نحوه اواخر پا تحقیق موزه قرمز نویسنده یافته عکاسی خبرگزاری", _
        "نگهداری نزدیکی لیگ می‌خواهید همانطور محتوا سامانه دفتر چهارم شیوع اتصال بگذارید دلایل شرق پردازنده", _
        "دقیقا وسایل جزئیات نظام مدرن خانگی پیش‌بینی مهندسی قطعات آزادی نشده ترجمه دفاع محققان جام دختر", _
        "نماید رویداد بیمه پلتفرم الکتریکی جزیره مواردی مشهور پیکسل آتش خیابان گسترده روزنامه ابتدای معمولی", _
        "ابعاد باشیم نماینده مین تحویل نمایید ورزشی فایل رژیم نظارت توزیع دل مبتلا اطلاع می‌یابد دستی", _
        "می‌خواهد صرفا سالگی ارتفاع کاربرد هزینه‌های زیست قطعا کلیک فیلم‌های کارشناسان حداکثر کنفرانس روغن", _
        "بورس داده‌های ایالت علم مقاومت نرم‌افزار اسم توجهی متوسط سیس پسر اخبار ارزیابی گیرد شهرداری مستقل", _
        "نشست سنگ روستای ورودی ببینید اختصاصی نامه خدمت دریایی می‌توانیم بدنه کانادا مبارزه انجمن", _
        "اپلیکیشن‌های اخیرا دلاری آلبوم دادگاه خودشان متوقف جشنواره کنونی قلب تصویب بدست سپتامبر نباشد پلی", _
        "جوان هواپیما هیئت برنده کشاورزی ام پای شیر کاربردی کارکنان عین معادل سیاست اتمی جستجو فرزند نیازی", _
        "کمیسیون آسیا ایتالیا سراغ فضا مقابله نمایندگان لحظه پیشین استاد گذشت دانست بشر خواندن ضروری تک", _
        "رهبری رتبه متحد کنندگان اصلاح سنسور پیروزی سابق بقیه مطمئن بیت روبرو دهنده کمتری نمی‌توان اش زد قطع", _
        "صادر زندان خلق تلویزیونی فیزیکی استقلال اینتل کالا دانشمندان درمانی فراموش خطوط وان اکتبر بزنید", _
        "درگیر کشورها نداشت جمعه خوردن نیویورک خشک غذاهای آذربایجان قبلا مخاطب برقرار قدرتمند دمای مبلغ کلید", _
        "ساز رهبر هدایت جلوی عربستان راحت گروه‌های قدم سالم بازیکن سنگین حسین جنس خالی مارس دار قهرمانی", _
        "استقبال پایتخت تکرار رای خورشید لوازم طوری گرافیکی ظاهرا تخصصی جزو شاخص رزولوشن سوریه مشارکت", _
        "الکترونیکی روزها مک رانندگی عرضه‌ی طبیعت رابط الان اوقات خروجی برنامه‌ریزی گرفته‌اند می‌آورد محبوب", _
        "سال‌ها معمول تمایل روزی بتوانید سازنده تصویری بگیرند های انگشت راست فارس بحران کلمه ابزارهای", _
        "بوده‌اند نمی‌تواند حین عمده مطالعات خانم ناحیه حاوی صفر پیاده بردن اگه کشتی کیلومتری ماسک بهداشتی", _
        "مهاجرت مسجد متعلق قوی شیائومی انگلستان ادعا شهروندان قبول حملات فرض نسبتا لینک سرد دانشجویان توصیف", _
        "حسن آمازون هرگز صادرات سرانجام کارمندان عجیب جدیدترین فیسبوک مردان مفهوم ان وظیفه جنسی نوشت خروج", _
        "یافتن عوض وب‌سایت اپ نوامبر اعتبار نفوذ دهیم عربی متولد کارگردانی یید دعوت خب خورشیدی تکمیل اندازی", _
        "راه‌اندازی ضبط ارتباطی وابسته یابد ایستگاه معتبر کاخ اسلام ژوئن برقی مرز سفارش کارها صلح ژانویه", _
        "می‌گذارد نو مرور کمیته اروپایی برخلاف ستاره بیماران اقامت باره عشق هرچه دوشنبه کوه صاحب معرض مسئول", _
        "سینما بارها متعددی بروید سرطان نکات گونه‌ای شرایطی می‌دانند بدهد حکم آوریل میانگین نگاهی خان آرام", _
        "پاک معتقد نیم آلمانی سختی مشکلی ایکس حافظه‌ی می‌برند سرویس‌های ترافیک تنظیمات مجدد جانبی فرآیند", _
        "بیست رده احتمالی سخنگوی شرح مسئولیت سید متفاوتی اختلاف شیمیایی قلعه بدهید گردشگران مبنی می‌باشند", _
        "شان بازداشت خام تان استرالیا تلفن‌های ظاهری پردازش کلیدی بارداری اندکی سالانه نگرانی لوله می‌داد", _
        "دسامبر نیازمند اسب قیمتی چهارشنبه بیماری‌های متخصص کنه لیتر چی نویسی تازگی پل آدرس تبلیغاتی ال‌جی", _
        "فرمان کن پایگاه پنل رییس ببرید سنت بازارهای مطالب شیوه ماهه سقوط بازسازی رود مجوز طبقه درگذشت", _
        "پاکستان تور صحیح حفاظت رسانی لندن گذاشت شغل پتروشیمی ابتلا خبرنگار فرانسوی پرورش نفس انسان‌ها ماهی", _
        "ادبیات راننده نشود علائم شهرت جدول سیم پرونده داشته‌اند نسخه‌های کلمات ترکیبی گیاه رسیده حقوقی مقصد", _
        "باغ اصول استراتژی ویدیو آزمون بازیگر آشنایی بخار ساختن چالش موقع هشدار شناخته اندرویدی گرفتند", _
        "پردازنده‌ی مجموعه‌ای راستای بشکه سیستم‌عامل گوناگون تولیدی کشته پروژه‌های رنگ‌های مسافران", _
        "پردازنده‌های دیوار رمز مانع نظرات نگران گوشت قطعه پذیرش خلاصه طرفداران سابقه ترس آگاهی نبرد آبان", _
        "هویت پنجم مسکن مخاطبان می‌روند سلول‌های نمایند نقشه کلیه لایه کمبود آرامش سقف پرزیدنت چپ برداری", _
        "جامع نجات دوربین‌های جو ریزی همسر طلا گرافیک دیده مذهبی کنسول پیشرفته چهره تمرین استخدام بند بودم", _
        "نیازهای کوین متهم آوردن گام بشه فوریه جستجوی محافظت برطرف محکوم دریا داده‌ها درستی هم‌اکنون استرس", _
        "رسانه‌های اسنپدراگون عرض صندوق مهارت اسپانیا می‌داند سینمایی مه پاریس تماشای گردد صحنه مد تعویض", _
        "پژوهش تهدید حیوانات صفحات بافت بعدها شایعات آدم کتاب‌های بنزین سپاه تخت طرح‌های مزایای کانال قتل", _
        "بانکی کرده‌اید محور پیرامون نشد افزاری کارایی شوروی بهینه امام قلم رضایت واژه محیطی برداشت حسگر", _
        "رودخانه تنوع شهریور زبان‌های لنز خواستار میزبان متاسفانه رنگی نمونه‌های جرم مصر فراوانی ترجیح", _
        "قهرمان مرورگر اختلال آژانس مطابق پیگیری اعتراض سریع‌تر پیشگیری حادثه توییتر همگی می‌افتد سرزمین", _
        "فرار اتفاقی دستیابی ایمنا متعدد محاسبه حاشیه چک آیپد بصورت آهن پدرش بهمن مجله آسان آمدن زودی گیاهان", _
        "برایتان تعامل نقاشی شک دانشکده میراث شغلی موثر ابراز نوری ثر وقوع ها آهنگ داشتم امروزی ایشان احمد", _
        "رایج مذاکرات مساله متنوع راه‌های کشوری اعتقاد حیات رهبران نوکیا تنهایی برقراری نموده سومین ویژه‌ای", _
        "خلاف عملی کارشناسی انتهای پرتاب یکشنبه ارزان دشوار پادشاه پیشتر سرور روستایی می‌شوید اداری رقیب", _
        "درخت سادگی محدوده پرچمدار ستاد بومی می‌آیند شانا نظریه شعر اصطلاح دیدگاه برود مانده خواست موسوم", _
        "امتحان عملیاتی چراکه ساکن اینچ کارخانه تولد فراوان دیجیاتو دریای فاز تصریح هزاران گفتگو یورو", _
        "بازی‌ها لغو ندارید غذای صدور ظرف محصولی هرگونه زمینی جراحی بزرگ‌تر بستگی خلیج مذاکره رها بگوییم", _
        "مسئولان کلاسیک انتقاد عصبی برساند ژاپنی برجسته ساحل امضا گرد فراتر بگذارد بالاترین رویکرد تسلا", _
        "ژوئیه کنون نام‌های احداث طرفی اوت نمی‌کنند منطقه‌ای افت افتاد اردیبهشت تی مایع مشکلاتی پشتی نوار", _
        "بتوان اسفند این‌ها تبریز تغذیه اسناد ریشه توسعه‌ی سایت‌های تعبیه خراسان مو بوش می‌کشد ابتدایی سخن", _
        "اتمام پژوهشگران کوچکی گزارشی فرم ضعیف شناخت المپیک کیلوگرم کوالکام مشهد پذیر قطر ویتامین عکس‌های", _
        "ضربه خرداد حاکم واحدهای محدودیت وجه آسمان شیرین تیر برج می‌خواهند داری متمرکز آلودگی توانسته", _
        "جمع‌آوری به‌شمار منحصر زده منطقی میکنه میلی مصاحبه رکورد می‌سازد واردات دکمه خودمان تحقیقاتی موج", _
        "معامله شکلی هسته جشن مشاور زمینه‌ی مشاوره رساند بازیکنان می‌خورد خواننده وظایف تیم‌های محبوبیت ضعف", _
        "روایت روحانی عمق فروردین مدعی معاملات عوارض اوپک بابت رمان مدار تلگرام باد اهالی خریداران لپ‌تاپ", _
        "قسمت‌های عمیق چگونگی پیچیده دین فعلا گیر تمیز میز نهاد جوانان بالاخره مکانی احساسات الکترونیک", _
        "چندانی استخراج آگاه کابل شیراز الی خودروها ناسا می‌دانید دهم مدارس موضوعات برنامه‌ی شرکتی گران", _
        "تولیدکنندگان حدی طلایی تشویق غیره کاغذ ماه‌های صفحه‌ی سرخ کمترین مربع همراهی می‌زند جداگانه روانی", _
        "رضا تحصیلی فدراسیون کارگردان گاه مرغ زودتر گشت وضع می‌پردازد فلزی پایانی اتفاقات کره‌ای نقد دهندگان", _
        "عناصر زود تجربه‌ی روزه سیاست‌های دریاچه تراشه رسیدگی مالیات سالن ازای شیشه پنجشنبه انگلیس متری الله", _
        "قلبی گرچه مدرک تحریم‌های معتقدند حساس دوره‌های ایفا اخذ والدین کودکی فناوری‌های پایدار باستانی ریسک", _
        "آنجایی بخواهید نوزاد اولویت مواقع خاورمیانه عرصه مجددا سطوح فایل‌های کنگره گزینه‌های یکم مرداد", _
        "امپراتوری قول راحت‌تر نزد عادت ارائه‌ی کف واکسن صندلی تابع چربی بازرگانی سازمان‌های جمهور گذاشته", _
        "اثبات محمود دستیار تحمل موسسه اوج ویدیویی کسب‌وکار سخنرانی سازمانی کارگران توقف تحریم کارهایی", _
        "هماهنگی ویدئو متخصصان فیلتر درواقع میل میلاد متناسب شانس آفریقا محله به‌نظر بستر ششم یکسان میرزا", _
        "گسترده‌ای فیلمی هواپیمایی خاموش تخریب کتابخانه عباس افتتاح تفکر دامنه سعودی آوری انفجار بودیم عموم", _
        "ممنوع طیف گذار کشیدن ارتقا درگاه آذر کالاهای کوتاهی هاست غنی ارمنستان گیاهی پنهان فوق‌العاده باستان", _
        "مداوم بنیاد سسه خودداری جلسات داشته‌است سلفی کنی فریم استارتاپ کربن کووید آمریکای واسطه لوکس", _
        "سربازان کیف اوضاع پیوند چندی معنا شباهت آی قبیل اند ماند ویرایش فعالان گذاشتن ببرد رسانه‌ها", _
        "فروشگاه‌های تقاضا اپلیکیشن‌ها انگار مدارک آزمایشی تبلیغ بالغ لبنان ساعتی موضوعی تدریس نامزد بچه‌ها", _
        "جاذبه‌های برعهده عمدتا فاقد هنرمندان افزوده پادشاهی هجری جمعی روشی تغییراتی مهدی غول کردید اضافی", _
        "پرده لپ تئاتر می‌دهید بماند وسط واشنگتن گیگابایتی الگوریتم میوه عاشق سوالات راستا هدیه آتی تدوین", _
        "مجاز سند شکایت قطعی می‌دهیم شبکه‌ی تعمیر مستقر عظیم بازه نیرو هدفون هیجان خوشبختانه بعدا پروتئین", _
        "حرارت آمادگی ماجرا ذرات گزارش‌های ربات میانه روان گفتن همون موقت جبران ذهنی مقررات مقالات ببینیم", _
        "حاکی مبنای اسید جنبش سازندگان تحصیلات چوب کروم نرم‌افزاری زرد کرده‌ایم تب شویم پایین‌تر خواص مشخصی", _
        "تزریق طرز فلسفه عضویت شیخ هیات نوآوری ایرانیان نماد مس وعده نواحی ابری مایل کالیفرنیا پیوست برندهای", _
        "نمی‌توانند فرش فکری بغداد انگیزه بگیریم قفل زیبای مساحت نمای نکند داغ افکار لذا بهش خویش مراقبت", _
        "حوزه‌ی اتومبیل دستگیر استراحت سئو تجزیه الهام اتحاد مهارت‌های متغیر گفتنی محصولاتی ادعای اندازه‌ی", _
        "می‌شدند خشونت بوک اوراق فرکانس باند شهید طعم بخوانید سوار اعداد پژوهشی عموما تقاضای مربوطه خطرناک", _
        "چیزهایی بدهند روح پنجره قدیم بمب تاسیس شهرها مطلوب بکار سده فرمول برده اینه پولی هفتم پورت فون صدها", _
        "برنامه‌ای گازی واچ دیجیتالی منظم گرفته‌است می‌نماید گوشی‌ها یونان تضمین راهنمایی دوچرخه کپی مخالفت", _
        "ارزشمند پیشرانه هواپیمای می‌بینید چیپست مخصوصا حرکات می‌رفت کرمان داروهای برنامه‌ها مخفی سیاره نکرد", _
        "برزیل امیدوار صفحه‌نمایش گردش ترانه می‌شویم بازیگران نمک بندر خورد شفاف موافقت ست بهره‌برداری", _
        "کلیسای تعادل اینجاست برنج پرسپولیس لمس تعلق مراتب مالک فرزندان خلاقیت بخاطر دستگاه‌ها نوین دندان", _
        "زندانی تحقق زومیت فرآورده‌های مشکی رنج نهایتا بی‌سیم درمورد سرباز راضی زنی خانوادگی اقیانوس دیدنی", _
        "مفهومی ویدئویی بیاورد فرمانده دیجی‌کالا منوی تراشه‌ی عده‌ای رسما گذر بلافاصله ریاضی ادغام محقق", _
        "اسکار پزشکان اندازه‌گیری آلوده جک موبایل‌های مگر العاده عسل درختان برگشت مرسدس اعدام ایده‌های نبوده", _
        "مالکیت بزند صرفه امیر می‌کردم می‌دانیم خانه‌های آورده بروزرسانی مدال نقض نکرده تروریستی سلطان", _
        "افسردگی توابع تلاش‌های تماشا شرط به‌روزرسانی لیتری اتهام صبر جغرافیایی دهان نژاد تعطیل ماندن", _
        "دانشگاه‌های مقداری تخمین کارت‌های نداریم کید موتورهای دائمی کس به‌جای فرا موشک تورم معدن روسی جالبی", _
        "جنگی معاونت بهره‌گیری ببرند منافع تخفیف اجاره رئیس‌جمهور حوزه‌های امارات می‌گذرد یکپارچه حلقه پارس", _
        "نهادهای خنک مجمع روزمره معدنی هزینه‌ی ملک خواند فولاد اثرات اشغال قسمتی درب رادیو مکان‌های مزیت قاب", _
        "حرکتی سپری رویترز ساده‌تر ایتالیایی تاپ نویسندگان باب تازه‌ای آنقدر برایش فرود فیزیک بدل مت بوی", _
        "سینمای برگ مقدس مادرش شبه سرو گونه‌های می‌خواهیم ارمغان نوبت بتوانیم مقیاس می‌ماند چوبی روانه", _
        "نمایندگی چنانچه کشت هنرمند قضایی سیر رایانه ظهور نمی‌دهد بیانیه محدودیت‌های بیرونی تحریک پهلوی قمری", _
        "اف دوگانه کفش مشاغل وکیل استانداردهای خسته مرتب می‌رسید تصاویری پیشنهادی الگوی علاقه‌مندان برتری", _
        "چرخ جنین پدیده تسهیلات ادبی وضوح جعبه سیلندر زمینه‌های آپدیت منتهی عبارتند فاش تیره حساسیت همسرش", _
        "تاریک صدر هشتم می‌بایست منتقدان شخصیت‌های واگذار دانشگاهی امواج کوچک‌تر جزئی مسلح نشانه سازگار آباد", _
        "داشتیم دارا تلفنی ملت داستانی تبادل تیمی رشته‌های کابین مدت‌ها سطحی خطی سرپرست روشنایی کیبورد", _
        "درگیری ساعت‌های استانبول اسمارت سد رونق راهنمای هدست طراح روم کامپیوتری برداشته مستقیما دونالد", _
        "دارایی فورد سخت‌افزاری فن سایز خودروسازی متشکل برجام بالاتری خوشحال قرآن به‌دلیل امن نداشته اسپرت", _
        "کتابی کرمانشاه فوت نکته‌ی شواهد واضح ارایه سوئد بنای عفونت تجربیات قضیه لمسی روبه‌رو اضطراب پردازشی", _
        "یادآوری اعتباری می‌رسند رسانه وصل مند بیانیه‌ای مصرفی حریم برآورد ذخیره‌سازی مشابهی قدر میت انبوه", _
        "فدرال هلند پیمان جنگل کامپیوترهای خاطرنشان ارتقای اشکال محبوب‌ترین طالبان گزینه‌ی دینی عقیده توپ", _
        "ویزای تکنیک گوشه شنیدن جوایز اواسط تردد بطور سینه اچ جیمز کاربردهای مغزی معلوم قم مردمی مخلوط عملا", _
        "بستری پرسش استور مفاهیم جزء روستاهای خاطرات کارکرد فرماندهی حوادث مدیره میلی‌متر زنگ دارن ساعات", _
        "آیفون‌های خودتون به‌راحتی دلخواه سفارت چالش‌های مقطع ستون مستند دشمن لقب بنابر نتیجه‌ی تربیت گیلان", _
        "کافه اتخاذ خرج نقلیه دم اشتغال جریمه اکسیژن مطلع یادآور ضخامت ابزاری خبرنگاران مسافر لایحه پاپ", _
        "کشیده آنتی جذابیت سلول شاخه ورزشگاه ایرنا توسعه‌دهندگان محض متنوعی مجتمع تخم ساکنان مریخ تلقی", _
        "اینگونه هایش مقادیر گشتاور قدمت نادیده کارمند می‌رساند حمام حضوری افتخار یوتیوب اصلی‌ترین می‌بینیم", _
        "نیمی قند بدی ثبات صحت مسلمانان می‌توانست توضیحات مسکو سالی شماست حکایت ساحلی می‌گذارند مسکونی", _
        "همکاران شدیم تکامل تکیه گرفتم شهردار خواهان تحریم‌ها کشید رقابتی مارک ندهید اکران یونانی سرگرمی", _
        "ماست اتوماتیک تعلیق باکس دوام می‌آورند پذیری ریز اندک قربانی قیمت‌های مربی خانوار تخصص دارویی هندی", _
        "حدودی معاصر قاجار نحوه‌ی لینوکس وام عرب خوزستان درونی انگیز کمپین آینده‌ی کردستان گردن دلیلی", _
        "استخوان صعود دره خستگی مازندران شمسی شتاب تاخیر شکر فیلم‌ها برابری خیال رقبای سواری اخلاقی زاویه", _
        "فیبر مقاوم تصفیه پرنده شبانه کمال نمی‌توانید چارچوب پارلمان خالص حیاتی نشریه حدس فلش کارشناس آشکار", _
        "تمدید عدالت سفرهای صاحبان قیمت‌ها استان‌های بلوتوث سنگی اقدامی چرخه سواحل سلاح آموزان مردی مطمئنا", _
        "یادشده بهم فارغ برنامه‌نویسی سرقت بعنوان نفره تفریحی مکزیک می‌دادند مبتلایان ابن سو کجارو مرزی راجع", _
        "هنرهای افتاده امضای دبیر شیعه فراری تراشه‌های عبدالله مسیرهای تایپ محیط‌های اجزای تاج فلسطینی", _
        "خاندان یکبار مهندس اپراتور ویدیوی ثروت ترکیبات کالای اعتراضات دهی دیوید هفته‌ی رطوبت به‌دنبال جزایر", _
        "عنصر چشمگیری برگزیده مقام‌های فاصله‌ی سرفیس هرکدام پیوسته فوکوس ولایت دما تویوتا عکس‌ها سنجش", _
        "کشورمان رزرو"}

    Private Shared ReadOnly EnglishPhrases As String() = New String() { _
        "i am | i have | i will | i can | i think | i need | i want | i love | i know", _
        "i don't | i agree | i'm not | i'm going | i'm sorry | i'm fine | i'm on", _
        "do you | are you | can you | will you | did you | have you | would you", _
        "how are | how is | how much | how many | how long | how about", _
        "what is | what are | what time | what about | where are | where is | when is", _
        "who is | why not | thank you | thanks for | thanks a lot", _
        "good morning | good night | good luck | good idea | good evening | good afternoon", _
        "good job | well done | long time | see you | talk soon | take care | happy birthday", _
        "let me | let us | just a | just now | a lot | a bit | a few", _
        "at the | in the | on the | to the | for the | with the | of the | is the | at home", _
        "at work | in town | on my way | right now | right here | be right | next week", _
        "last night | this morning | this evening | every day | some time | the same", _
        "the best | best regards | of course | of course not | no problem | no thanks", _
        "yes please | you too | me too | same here | not sure | sounds good | that's great", _
        "that's right | be careful | don't worry | call me | text me | send me | tell me", _
        "help me | give me | ask me | let me know | please let | please send | sorry for", _
        "wait for | work with | meet at | come back | go back | get back | find out", _
        "check the | make sure | looking forward | nice to | meet you | talk to | one more", _
        "one of | as soon | as well | by the | do not | did not | was not | were not", _
        "have to | has to | need to | want to | going to | used to | able to | lots of", _
        "kind of | sort of | too much | very good | so much | so good | all right", _
        "all the | any time | the same | a little | i hope | i guess | i mean | i see", _
        "you know | by the way | after that | before that | on time | in fact"}

    Private Shared ReadOnly PersianPhrases As String() = New String() { _
        "سلام خوبی | خوبی چه | چه خبر | خبر جدید | ممنون از | از لطف | لطف شما", _
        "خیلی ممنون | خیلی خوب | خیلی زیاد | بسیار خوب | خوب است | بد نیست", _
        "حال شما | شما چطور | چطور هستی | من هستم | من می | میرم به | به خانه | در خانه", _
        "سر کار | به کار | کار می | میخواهم به | میخواهم بروم | باید بروم | باید ببینم", _
        "نمیدانم چه | میدانم که | فکر میکنم | گمان میکنم | امروز صبح | دیشب | فردا صبح", _
        "ساعت چند | چه زمانی | کجا هستی | کجا میروی | چرا نه | ممکن است | شاید هم", _
        "البته که | بدون شک | با هم | با شما | برای من | برای شما | از من | از شما", _
        "به من | به شما | روز خوبی | شب بخیر | صبح بخیر | عصر بخیر | تولدت مبارک", _
        "سال نو | نوروز مبارک | خدا حافظ | تا فردا | تا بعد | به امید | امید دیدار", _
        "در خدمت | خدمت شما | سلامت باشید | مراقب خودت | خوب باشی | موفق باشی", _
        "لطفا صبر | صبر کنید | منتظر هستم | تماس بگیر | پیام بده | خبر بده | اطلاع بده", _
        "بررسی میکنم | انجام میدهم | ارسال میکنم | دریافت کردم | متوجه شدم", _
        "بی زحمت | دست شما | درد نکنه | چشم حتما | باشه پس | پس کی | کی میای", _
        "بیا پیش | بریم بیرون | بیرون غذا | غذا بخوریم | قهوه بخوریم | چای میخوری", _
        "نوش جان | دستت درد | خسته نباشی | خوش آمدی | صفا کردی | لطف داری", _
        "مسیر خوبی | پرواز خوبی | سفر خوش | وقت بخیر | روز بخیر | ظهر بخیر", _
        "حالا چه | بعدش چه | دیگه چه | چیز دیگه | هر چی | همه چی | هیچی نه", _
        "بلدم نه | میدونم | نمیدونم | یادم رفت | یادت نره | فراموش نکن"}

End Class
