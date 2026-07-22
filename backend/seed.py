"""Seed initial data: badges and content library."""
import sys
sys.path.insert(0, ".")

from app.core.database import SessionLocal, engine, Base
from app.models.user import User, UserRole, TeacherType
from app.models.slot import Assembly, AssemblySlot
from app.models.content import ContentSubmission
from app.models.badge import Badge, UserBadge
from app.models.content_library import ContentLibraryItem, LibraryCategory
from app.core.security import hash_password

Base.metadata.create_all(bind=engine)
db = SessionLocal()

BADGES = [
    ("First Submission", "Submitted content for the first time", "⭐", 0),
    ("Week Warrior", "7 consecutive days of submissions", "🔥", 50),
    ("Word Master", "10 word-of-the-day submissions", "📖", 100),
    ("Thought Leader", "10 thought/quote submissions", "💡", 100),
    ("Idea Generator", "Submitted 50 pieces of content", "🧠", 500),
    ("Assembly Star", "Earned 100 points", "🌟", 100),
    ("Consistent Contributor", "30 day streak", "🏆", 300),
]

IDIOMS = [
    ("Break the ice", "To initiate conversation in an awkward situation.", "Idiom Dictionary"),
    ("Bite the bullet", "To endure a painful situation with courage.", "Idiom Dictionary"),
    ("Hit the nail on the head", "To be exactly right about something.", "Idiom Dictionary"),
    ("The ball is in your court", "It's your turn to make a decision.", "Idiom Dictionary"),
    ("A piece of cake", "Something very easy to do.", "Idiom Dictionary"),
    ("Actions speak louder than words", "What you do is more important than what you say.", "Idiom Dictionary"),
    ("Beat around the bush", "To avoid talking about the main topic.", "Idiom Dictionary"),
    ("Burn the midnight oil", "To work late into the night.", "Idiom Dictionary"),
    ("Cost an arm and a leg", "To be very expensive.", "Idiom Dictionary"),
    ("Get out of hand", "To become uncontrollable.", "Idiom Dictionary"),
    ("Go the extra mile", "To put in more effort than expected.", "Idiom Dictionary"),
    ("Hold your horses", "Wait a moment; be patient.", "Idiom Dictionary"),
    ("Kill two birds with one stone", "To accomplish two things with one action.", "Idiom Dictionary"),
    ("Let the cat out of the bag", "To reveal a secret accidentally.", "Idiom Dictionary"),
    ("Once in a blue moon", "Very rarely.", "Idiom Dictionary"),
    ("Pull someone's leg", "To joke with someone.", "Idiom Dictionary"),
    ("Speak of the devil", "The person you were talking about appears.", "Idiom Dictionary"),
    ("Take it with a grain of salt", "To not take something too seriously.", "Idiom Dictionary"),
    ("The best of both worlds", "To enjoy two different advantages at once.", "Idiom Dictionary"),
    ("Under the weather", "Feeling ill.", "Idiom Dictionary"),
    ("When pigs fly", "Something that will never happen.", "Idiom Dictionary"),
    ("Wrap your head around something", "To understand something difficult.", "Idiom Dictionary"),
    ("A blessing in disguise", "Something that seems bad but turns out good.", "Idiom Dictionary"),
    ("Better late than never", "It's better to do something late than not at all.", "Idiom Dictionary"),
    ("Bite off more than you can chew", "To take on something too difficult.", "Idiom Dictionary"),
    ("Curiosity killed the cat", "Being too curious can get you into trouble.", "Idiom Dictionary"),
    ("Don't cry over spilled milk", "Don't be upset about things that can't be changed.", "Idiom Dictionary"),
    ("Every cloud has a silver lining", "Bad things always have a good side.", "Idiom Dictionary"),
    ("Get a taste of your own medicine", "To be treated the way you treat others.", "Idiom Dictionary"),
    ("Hit the books", "To study hard.", "Idiom Dictionary"),
    ("It takes two to tango", "Both parties are responsible for a situation.", "Idiom Dictionary"),
    ("Jump on the bandwagon", "To join something because it's popular.", "Idiom Dictionary"),
    ("Keep your chin up", "Stay positive in a difficult situation.", "Idiom Dictionary"),
    ("Leave no stone unturned", "To try everything possible.", "Idiom Dictionary"),
    ("Miss the boat", "To miss an opportunity.", "Idiom Dictionary"),
    ("No pain, no gain", "You have to work hard to achieve something.", "Idiom Dictionary"),
    ("On the ball", "Being quick and alert.", "Idiom Dictionary"),
    ("Pull yourself together", "To calm down and control your emotions.", "Idiom Dictionary"),
    ("So far so good", "Things are going well so far.", "Idiom Dictionary"),
    ("Stand on your own two feet", "To be independent.", "Idiom Dictionary"),
    ("The last straw", "The final problem that causes someone to give up.", "Idiom Dictionary"),
    ("Time flies", "Time passes quickly.", "Idiom Dictionary"),
    ("We'll cross that bridge when we come to it", "We'll deal with that problem when it arises.", "Idiom Dictionary"),
    ("You can't judge a book by its cover", "Don't judge based on appearance.", "Idiom Dictionary"),
    ("A dime a dozen", "Very common and not valuable.", "Idiom Dictionary"),
    ("Add insult to injury", "To make a bad situation worse.", "Idiom Dictionary"),
    ("Barking up the wrong tree", "To pursue a wrong course of action.", "Idiom Dictionary"),
    ("Burn bridges", "To destroy relationships or opportunities.", "Idiom Dictionary"),
    ("Cut to the chase", "Get to the point without wasting time.", "Idiom Dictionary"),
    ("Get the ball rolling", "To start something.", "Idiom Dictionary"),
    ("In the heat of the moment", "During an exciting or emotional situation.", "Idiom Dictionary"),
    ("Keep an eye on", "To watch someone or something carefully.", "Idiom Dictionary"),
    ("On thin ice", "In a risky or precarious situation.", "Idiom Dictionary"),
    ("Piece of the puzzle", "A contributing factor to something.", "Idiom Dictionary"),
    ("Rain on someone's parade", "To spoil someone's plans.", "Idiom Dictionary"),
    ("Take the bull by the horns", "To deal with a difficult situation directly.", "Idiom Dictionary"),
    ("The elephant in the room", "An obvious problem everyone ignores.", "Idiom Dictionary"),
    ("Throw in the towel", "To give up.", "Idiom Dictionary"),
    ("Walk on eggshells", "To be very careful about what you do or say.", "Idiom Dictionary"),
    ("Zip your lip", "To keep quiet about something.", "Idiom Dictionary"),
]

QUOTES = [
    ("The only way to do great work is to love what you do.", "Steve Jobs"),
    ("Innovation distinguishes between a leader and a follower.", "Steve Jobs"),
    ("Education is the most powerful weapon which you can use to change the world.", "Nelson Mandela"),
    ("The future belongs to those who believe in the beauty of their dreams.", "Eleanor Roosevelt"),
    ("It does not matter how slowly you go as long as you do not stop.", "Confucius"),
    ("Be the change that you wish to see in the world.", "Mahatma Gandhi"),
    ("Success is not final, failure is not fatal: it is the courage to continue that counts.", "Winston Churchill"),
    ("In the middle of difficulty lies opportunity.", "Albert Einstein"),
    ("The greatest glory in living lies not in never falling, but in rising every time we fall.", "Nelson Mandela"),
    ("Life is what happens when you're busy making other plans.", "John Lennon"),
    ("Spread love everywhere you go. Let no one ever come to you without leaving happier.", "Mother Teresa"),
    ("The best time to plant a tree was 20 years ago. The second best time is now.", "Chinese Proverb"),
    ("Your time is limited, don't waste it living someone else's life.", "Steve Jobs"),
    ("Believe you can and you're halfway there.", "Theodore Roosevelt"),
    ("Everything you can imagine is real.", "Pablo Picasso"),
    ("It is during our darkest moments that we must focus to see the light.", "Aristotle"),
    ("The way to get started is to quit talking and begin doing.", "Walt Disney"),
    ("Whoever is happy will make others happy too.", "Anne Frank"),
    ("You will face many defeats in life, but never let yourself be defeated.", "Maya Angelou"),
    ("Never let the fear of striking out keep you from playing the game.", "Babe Ruth"),
    ("Darkness cannot drive out darkness; only light can do that.", "Martin Luther King Jr."),
    ("Turn your wounds into wisdom.", "Oprah Winfrey"),
    ("You miss 100% of the shots you don't take.", "Wayne Gretzky"),
    ("Whether you think you can or you think you can't, you're right.", "Henry Ford"),
    ("I have not failed. I've just found 10,000 ways that won't work.", "Thomas Edison"),
    ("If you look at what you have in life, you'll always have more.", "Oprah Winfrey"),
    ("Life is 10% what happens to me and 90% of how I react to it.", "Charles Swindoll"),
    ("The most difficult thing is the decision to act, the rest is merely tenacity.", "Amelia Earhart"),
    ("Every strike brings me closer to the next home run.", "Babe Ruth"),
    ("The mind is everything. What you think you become.", "Buddha"),
    ("Strive not to be a success, but rather to be of value.", "Albert Einstein"),
    ("Build your own dreams, or someone else will hire you to build theirs.", "Farrah Gray"),
    ("The battles that count aren't the ones for gold medals.", "Jesse Owens"),
    ("What lies behind us and what lies before us are tiny matters compared to what lies within us.", "Ralph Waldo Emerson"),
    ("The most common way people give up their power is by thinking they don't have any.", "Alice Walker"),
    ("Two roads diverged in a wood, and I took the one less traveled by, and that has made all the difference.", "Robert Frost"),
    ("If you set your goals ridiculously high and it's a failure, you will fail above everyone else's success.", "James Cameron"),
    ("Life isn't about getting and having, it's about giving and being.", "Kevin Kruse"),
    ("Definiteness of purpose is the starting point of all achievement.", "W. Clement Stone"),
    ("It always seems impossible until it's done.", "Nelson Mandela"),
]

WORDS = [
    ("Ephemeral", "Lasting for a very short time.", "Oxford Dictionary"),
    ("Serendipity", "Finding good things by accident.", "Oxford Dictionary"),
    ("Resilience", "The ability to recover from difficulties.", "Oxford Dictionary"),
    ("Eloquent", "Fluent and persuasive in speaking or writing.", "Oxford Dictionary"),
    ("Aberration", "A departure from what is normal or expected.", "Oxford Dictionary"),
    ("Benevolent", "Well-meaning and kindly.", "Oxford Dictionary"),
    ("Cacophony", "A harsh mixture of sounds.", "Oxford Dictionary"),
    ("Diligent", "Having or showing care in one's work.", "Oxford Dictionary"),
    ("Fortitude", "Courage in pain or adversity.", "Oxford Dictionary"),
    ("Gregarious", "Fond of company; sociable.", "Oxford Dictionary"),
    ("Harbinger", "A person or thing that announces the approach of another.", "Oxford Dictionary"),
    ("Juxtapose", "To place close together for contrasting effect.", "Oxford Dictionary"),
    ("Luminous", "Full of or shedding light; bright.", "Oxford Dictionary"),
    ("Magnanimous", "Very generous or forgiving.", "Oxford Dictionary"),
    ("Nebulous", "Unclear, vague, or ill-defined.", "Oxford Dictionary"),
    ("Perseverance", "Persistence in doing something despite difficulty.", "Oxford Dictionary"),
    ("Sagacious", "Having keen mental discernment and good judgment.", "Oxford Dictionary"),
    ("Tenacious", "Holding firmly to something; persistent.", "Oxford Dictionary"),
    ("Ubiquitous", "Present, appearing, or found everywhere.", "Oxford Dictionary"),
    ("Whimsical", "Playfully quaint or fanciful.", "Oxford Dictionary"),
    ("Acquiesce", "To accept something reluctantly without protest.", "Oxford Dictionary"),
    ("Capricious", "Given to sudden and unaccountable changes of mood or behavior.", "Oxford Dictionary"),
    ("Deleterious", "Causing harm or damage.", "Oxford Dictionary"),
    ("Enervate", "To cause someone to feel drained of energy or vitality.", "Oxford Dictionary"),
    ("Facetious", "Treating serious issues with deliberately inappropriate humor.", "Oxford Dictionary"),
    ("Garrulous", "Excessively talkative, especially about trivial things.", "Oxford Dictionary"),
    ("Immutable", "Unchanging over time or unable to be changed.", "Oxford Dictionary"),
    ("Impervious", "Not allowing fluid to pass through; unable to be affected.", "Oxford Dictionary"),
    ("Laconic", "Using very few words.", "Oxford Dictionary"),
    ("Mercurial", "Subject to sudden or unpredictable changes of mood or mind.", "Oxford Dictionary"),
    ("Nonchalant", "Feeling or appearing casually calm and relaxed.", "Oxford Dictionary"),
    ("Pragmatic", "Dealing with things sensibly and realistically.", "Oxford Dictionary"),
    ("Reticent", "Not revealing one's thoughts or feelings readily.", "Oxford Dictionary"),
    ("Sanguine", "Optimistic, especially in a difficult situation.", "Oxford Dictionary"),
    ("Trepidation", "A feeling of fear or agitation about something that may happen.", "Oxford Dictionary"),
    ("Unprecedented", "Never done or known before.", "Oxford Dictionary"),
    ("Voracious", "Wanting or devouring great quantities of food or knowledge.", "Oxford Dictionary"),
    ("Wistful", "Having or showing a feeling of vague or regretful longing.", "Oxford Dictionary"),
    ("Zealous", "Having or showing great energy or enthusiasm for a cause.", "Oxford Dictionary"),
    ("Alacrity", "Brisk and cheerful readiness.", "Oxford Dictionary"),
    ("Conundrum", "A confusing and difficult problem or question.", "Oxford Dictionary"),
    ("Duplicity", "Deceitfulness; double-dealing.", "Oxford Dictionary"),
    ("Fastidious", "Very attentive to and concerned about accuracy and detail.", "Oxford Dictionary"),
    ("Immutable", "Unchanging over time; permanent.", "Oxford Dictionary"),
    ("Innovative", "Featuring new methods; advanced and original.", "Oxford Dictionary"),
    ("Jubilant", "Feeling or expressing great happiness and triumph.", "Oxford Dictionary"),
    ("Kinetic", "Relating to or resulting from motion.", "Oxford Dictionary"),
    ("Lucid", "Expressed clearly; easy to understand.", "Oxford Dictionary"),
    ("Meticulous", "Showing great attention to detail; very careful.", "Oxford Dictionary"),
    ("Nascent", "Just beginning to develop.", "Oxford Dictionary"),
]

THOUGHTS = [
    ("Every day is a chance to grow. Embrace the challenge.", "Daily Motivation"),
    ("Kindness is free. Sprinkle that stuff everywhere.", "Unknown"),
    ("Be the change you wish to see in the world.", "Mahatma Gandhi"),
    ("A positive attitude causes a chain reaction of positive events.", "Unknown"),
    ("The only impossible journey is the one you never begin.", "Tony Robbins"),
    ("What we learn with pleasure we never forget.", "Alfred Mercier"),
    ("The secret of getting ahead is getting started.", "Mark Twain"),
    ("Don't let yesterday take up too much of today.", "Will Rogers"),
    ("You are never too old to set another goal or to dream a new dream.", "C.S. Lewis"),
    ("If you can dream it, you can do it.", "Walt Disney"),
    ("Success usually comes to those who are too busy to be looking for it.", "Henry David Thoreau"),
    ("The expert in anything was once a beginner.", "Helen Hayes"),
    ("What we learn becomes part of who we are.", "Unknown"),
    ("Small daily improvements lead to staggering long-term results.", "Unknown"),
    ("Your attitude, not your aptitude, will determine your altitude.", "Zig Ziglar"),
    ("The beautiful thing about learning is nobody can take it away from you.", "B.B. King"),
    ("Start where you are. Use what you have. Do what you can.", "Arthur Ashe"),
    ("A journey of a thousand miles begins with a single step.", "Lao Tzu"),
    ("Hard work beats talent when talent doesn't work hard.", "Tim Notke"),
    ("Dream big, start small, act now.", "Robin Sharma"),
]

LIBRARY = []
for title, body, source in IDIOMS:
    LIBRARY.append((LibraryCategory.IDIOM, title, body, source))

for quote, author in QUOTES:
    LIBRARY.append((LibraryCategory.QUOTE, quote, author, author))

for title, body, source in WORDS:
    LIBRARY.append((LibraryCategory.WORD, title, body, source))

for title, author in THOUGHTS:
    LIBRARY.append((LibraryCategory.THOUGHT, title, title, author))

for name, desc, icon, pts in BADGES:
    if not db.query(Badge).filter(Badge.name == name).first():
        db.add(Badge(name=name, description=desc, icon=icon, points_required=pts))

for cat, title, body, source in LIBRARY:
    if not db.query(ContentLibraryItem).filter(ContentLibraryItem.title == title).first():
        db.add(ContentLibraryItem(category=cat, title=title, body=body, source=source))

admin = db.query(User).filter(User.username == "admin").first()
if not admin:
    db.add(User(
        username="admin",
        email="admin@school.edu",
        hashed_password=hash_password("admin123"),
        full_name="Administrator",
        role=UserRole.ADMIN,
    ))

ssap = db.query(User).filter(User.username == "SSAP").first()
if not ssap:
    db.add(User(
        username="SSAP",
        email="ssap@school.edu",
        hashed_password=hash_password("SSAP"),
        full_name="SSAP Teacher",
        role=UserRole.TEACHER,
        teacher_type=TeacherType.PGT,
    ))

db.commit()
db.close()
print(f"Seed data inserted successfully: {len(BADGES)} badges, {len(LIBRARY)} library items.")
