import random
from fastapi import APIRouter, Depends
from ..models.user import User
from ..dependencies import get_current_user

router = APIRouter(prefix="/ai", tags=["ai-suggestions"])

IDIOMS = [
    ("Break the ice", "To initiate conversation in an awkward situation.", "They told a joke to break the ice at the meeting."),
    ("Bite the bullet", "To endure a painful situation with courage.", "She decided to bite the bullet and take the exam."),
    ("Hit the nail on the head", "To be exactly right about something.", "You hit the nail on the head with that analysis."),
    ("The ball is in your court", "It's your turn to make a decision.", "I've done my part, now the ball is in your court."),
    ("A piece of cake", "Something very easy to do.", "The test was a piece of cake."),
    ("Actions speak louder than words", "What you do is more important than what you say.", "Stop promising and start doing — actions speak louder than words."),
    ("Beat around the bush", "To avoid talking about the main topic.", "Stop beating around the bush and tell me the truth."),
    ("Burn the midnight oil", "To work late into the night.", "She burned the midnight oil studying for finals."),
    ("Cost an arm and a leg", "To be very expensive.", "That car cost an arm and a leg."),
    ("Get out of hand", "To become uncontrollable.", "The party got out of hand after midnight."),
    ("Go the extra mile", "To put in more effort than expected.", "She always goes the extra mile for her students."),
    ("Hold your horses", "Wait a moment; be patient.", "Hold your horses, the results will come soon."),
    ("Kill two birds with one stone", "To accomplish two things with one action.", "By studying in the library, she killed two birds with one stone — quiet and resources."),
    ("Let the cat out of the bag", "To reveal a secret accidentally.", "He let the cat out of the bag about the surprise party."),
    ("Once in a blue moon", "Very rarely.", "He visits us once in a blue moon."),
    ("Pull someone's leg", "To joke with someone.", "I'm just pulling your leg — the test is tomorrow."),
    ("Speak of the devil", "The person you were just talking about appears.", "Speak of the devil, here comes Sarah."),
    ("Take it with a grain of salt", "To not take something too seriously.", "Take his advice with a grain of salt."),
    ("The best of both worlds", "To enjoy two different advantages at once.", "Living near school gives her the best of both worlds."),
    ("Under the weather", "Feeling ill.", "I'm feeling a bit under the weather today."),
    ("When pigs fly", "Something that will never happen.", "I'll clean my room when pigs fly."),
    ("Wrap your head around something", "To understand something difficult.", "I can't wrap my head around this math problem."),
    ("A blessing in disguise", "Something that seems bad but turns out good.", "Losing that job was a blessing in disguise."),
    ("Better late than never", "It's better to do something late than not at all.", "She started exercising at 50 — better late than never."),
    ("Bite off more than you can chew", "To take on something too difficult.", "He bit off more than he could chew with three courses."),
    ("Curiosity killed the cat", "Being too curious can get you into trouble.", "Don't snoop — curiosity killed the cat."),
    ("Don't cry over spilled milk", "Don't be upset about things that can't be changed.", "It's done. Don't cry over spilled milk."),
    ("Every cloud has a silver lining", "Bad things always have a good side.", "Don't worry — every cloud has a silver lining."),
    ("Get a taste of your own medicine", "To be treated the way you treat others.", "The prankster got a taste of his own medicine."),
    ("Hit the books", "To study hard.", "Finals are coming — time to hit the books."),
    ("It takes two to tango", "Both parties are responsible for a situation.", "It takes two to tango — this isn't just your fault."),
    ("Jump on the bandwagon", "To join something because it's popular.", "Everyone jumped on the bandwagon for the new trend."),
    ("Keep your chin up", "Stay positive in a difficult situation.", "Keep your chin up — things will get better."),
    ("Leave no stone unturned", "To try everything possible.", "We'll leave no stone unturned to find a solution."),
    ("Miss the boat", "To miss an opportunity.", "If you don't apply now, you'll miss the boat."),
    ("No pain, no gain", "You have to work hard to achieve something.", "No pain, no gain — keep practicing."),
    ("On the ball", "Being quick and alert.", "The new teacher is really on the ball."),
    ("Pull yourself together", "To calm down and control your emotions.", "Pull yourself together — you can handle this."),
    ("So far so good", "Things are going well so far.", "How's the project? So far so good."),
    ("Stand on your own two feet", "To be independent.", "It's time to stand on your own two feet."),
    ("The last straw", "The final problem that causes someone to give up.", "Breaking my cup was the last straw."),
    ("Time flies", "Time passes quickly.", "Time flies when you're having fun."),
    ("Underestimate", "To estimate something as smaller than it really is.", "Never underestimate the power of kindness."),
    ("We'll cross that bridge when we come to it", "We'll deal with that problem when it arises.", "Don't worry about next year — we'll cross that bridge when we come to it."),
    ("You can't judge a book by its cover", "Don't judge based on appearance.", "You can't judge a book by its cover — she's brilliant."),
    ("A dime a dozen", "Very common and not valuable.", "Those comics are a dime a dozen."),
    ("Add insult to injury", "To make a bad situation worse.", "He added insult to injury by laughing at her mistake."),
    ("Barking up the wrong tree", "To pursue a wrong course of action.", "If you think I did it, you're barking up the wrong tree."),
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
    ("If you set your goals ridiculously high and it's a failure, you will fail above everyone else's success.", "James Cameron"),
    ("Life is 10% what happens to me and 90% of how I react to it.", "Charles Swindoll"),
    ("The most difficult thing is the decision to act, the rest is merely tenacity.", "Amelia Earhart"),
    ("Every strike brings me closer to the next home run.", "Babe Ruth"),
    ("Definiteness of purpose is the starting point of all achievement.", "W. Clement Stone"),
    ("Life isn't about getting and having, it's about giving and being.", "Kevin Kruse"),
    ("The mind is everything. What you think you become.", "Buddha"),
    ("Strive not to be a success, but rather to be of value.", "Albert Einstein"),
    ("Two roads diverged in a wood, and I took the one less traveled by, and that has made all the difference.", "Robert Frost"),
    ("The most common way people give up their power is by thinking they don't have any.", "Alice Walker"),
    ("Build your own dreams, or someone else will hire you to build theirs.", "Farrah Gray"),
    ("The battles that count aren't the ones for gold medals.", "Jesse Owens"),
    ("What lies behind us and what lies before us are tiny matters compared to what lies within us.", "Ralph Waldo Emerson"),
]

WORD_OF_DAY_TITLES = [
    "Word of the Day",
]

IDIOM_TITLES = [
    "Idiom of the Day",
]

THOUGHT_TITLES = [
    "Thought for the Day",
]


@router.post("/suggest")
async def suggest_content(topic: str = "", slot_type: str = "thought", user: User = Depends(get_current_user)):
    if slot_type == "word_of_day":
        from .dictionary import SEED_WORDS
        word, definition, pos = random.choice(SEED_WORDS)
        return {"suggestion": f"{word} ({pos}): {definition}"}

    if slot_type == "idiom":
        idiom, meaning, example = random.choice(IDIOMS)
        return {"suggestion": f"{idiom} — {meaning} (Example: {example})"}

    if slot_type == "thought":
        quote, author = random.choice(QUOTES)
        return {"suggestion": f'"{quote}" — {author}'}

    if slot_type == "announcement":
        announcements = [
            "Reminder: School spirit day is this Friday! Wear your house colors.",
            "Science fair submissions are due next Monday. Check the guidelines.",
            "Library extended hours during exam week — open until 5 PM.",
            "Student council elections are coming up. Submit your candidacy forms.",
            "Annual sports day next week. Practice schedules posted on the board.",
        ]
        return {"suggestion": random.choice(announcements)}

    if slot_type == "prayer":
        prayers = [
            "Let us be grateful for this new day and the opportunities it brings.",
            "May we have the wisdom to learn from our mistakes and the courage to try again.",
            "Grant us patience in difficulty, strength in weakness, and hope in uncertainty.",
            "Thank you for the gift of this community and the bonds that unite us.",
            "May our words be kind, our actions thoughtful, and our hearts generous today.",
        ]
        return {"suggestion": random.choice(prayers)}

    if slot_type == "pledge":
        pledges = [
            "I pledge to give my best today, to respect others, and to make this school a better place.",
            "I pledge to be honest, to work hard, and to support my classmates in their journey.",
            "I pledge to leave this place better than I found it, one action at a time.",
        ]
        return {"suggestion": random.choice(pledges)}

    if slot_type == "advertisement":
        ads = [
            "Join the School Art Club! Meets every Wednesday after school. All skill levels welcome. Show your creativity!",
            "Book Fair this week in the library! Hundreds of titles at great prices. Don't miss out!",
            " intramural basketball sign-ups are now open. Form your team and compete! Registration closes Friday.",
            "Support our Environment Club! Bring your recyclables to the green bins outside the cafeteria every morning.",
            "School play auditions next Tuesday! Be part of this year's production. Open to all grades.",
            "STEM Workshop this Saturday: Build and launch your own rocket! Limited spots available — sign up in the main office.",
            "Healthy Snack Drive — Donate non-perishable snacks for the student pantry. Drop-off points at reception.",
            "Photography Contest: Capture 'Life at Our School' — submit your best photo by end of month. Prizes for top 3!",
        ]
        return {"suggestion": random.choice(ads)}

    return {"suggestion": "Add your custom content here."}
