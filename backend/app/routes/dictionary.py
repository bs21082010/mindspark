import random
import httpx
from fastapi import APIRouter, Depends
from ..models.user import User
from ..dependencies import get_current_user

router = APIRouter(prefix="/dictionary", tags=["dictionary"])

SEED_WORDS = [
    ("aberration", "a departure from what is normal or expected", "noun"),
    ("benevolent", "well-meaning and kindly", "adjective"),
    ("cacophony", "a harsh mixture of sounds", "noun"),
    ("diligent", "having or showing care in one's work", "adjective"),
    ("eloquent", "fluent and persuasive in speaking", "adjective"),
    ("ephemeral", "lasting for a very short time", "adjective"),
    ("fortitude", "courage in pain or adversity", "noun"),
    ("gregarious", "fond of company; sociable", "adjective"),
    ("harbinger", "a person or thing that announces approach", "noun"),
    ("iconoclast", "a person who attacks cherished beliefs", "noun"),
    ("juxtapose", "to place close together for contrast", "verb"),
    ("kaleidoscope", "a constantly changing pattern or sequence", "noun"),
    ("luminous", "full of or shedding light; bright", "adjective"),
    ("magnanimous", "very generous or forgiving", "adjective"),
    ("nebulous", "unclear, vague, or ill-defined", "adjective"),
    ("obsequious", "obedient or attentive to an excessive degree", "adjective"),
    ("pernicious", "having a harmful effect", "adjective"),
    ("quintessential", "representing the most perfect example", "adjective"),
    ("resilient", "able to recover quickly from difficulties", "adjective"),
    ("sagacious", "having keen mental discernment", "adjective"),
    ("tenacious", "holding firmly; persistent", "adjective"),
    ("ubiquitous", "present or found everywhere", "adjective"),
    ("vacillate", "to alternate between different opinions", "verb"),
    ("whimsical", "playfully quaint or fanciful", "adjective"),
    ("zealous", "having great energy or enthusiasm", "adjective"),
    ("acquiesce", "to accept something reluctantly without protest", "verb"),
    ("berate", "to scold someone angrily", "verb"),
    ("capricious", "given to sudden and unaccountable changes", "adjective"),
    ("deleterious", "causing harm or damage", "adjective"),
    ("enervate", "to cause someone to feel drained of energy", "verb"),
    ("facetious", "treating serious issues with inappropriate humor", "adjective"),
    ("garrulous", "excessively talkative", "adjective"),
    ("hubris", "excessive pride or self-confidence", "noun"),
    ("idiosyncratic", "peculiar to an individual", "adjective"),
    ("jubilant", "feeling or expressing great happiness", "adjective"),
    ("laconic", "using very few words", "adjective"),
    ("malfeasance", "wrongdoing by a public official", "noun"),
    ("nascent", "just beginning to develop", "adjective"),
    ("ostentatious", "designed to impress or attract notice", "adjective"),
    ("pragmatic", "dealing with things sensibly and realistically", "adjective"),
    ("querulous", "complaining in a petulant way", "adjective"),
    ("recalcitrant", "unwilling to cooperate or comply", "adjective"),
    ("surreptitious", "kept secret because it would not be approved", "adjective"),
    ("unequivocal", "leaving no doubt; unambiguous", "adjective"),
    ("vociferous", "vehement or clamorous", "adjective"),
    ("winsome", "attractive or appealing in appearance or character", "adjective"),
    ("zenith", "the highest point reached", "noun"),
    ("alacrity", "brisk and cheerful readiness", "noun"),
    ("conundrum", "a confusing and difficult problem", "noun"),
    ("duplicity", "deceitfulness; double-dealing", "noun"),
    ("equivocal", "open to more than one interpretation", "adjective"),
    ("fastidious", "very attentive to accuracy and detail", "adjective"),
    ("grandiloquent", "pompous or extravagant in language", "adjective"),
    ("immutable", "unchanging over time or unable to be changed", "adjective"),
    ("impervious", "not allowing fluid to pass through; unable to be affected", "adjective"),
    ("juxtaposition", "the fact of placing things close together for contrast", "noun"),
    ("lethargic", "affected by a lack of energy; sluggish", "adjective"),
    ("mercurial", "subject to sudden changes of mood", "adjective"),
    ("nonchalant", "feeling calm and relaxed; casual", "adjective"),
    ("ostensible", "stated or appearing to be true but not necessarily so", "adjective"),
    ("perpetual", "never ending or changing; occurring repeatedly", "adjective"),
    ("querulous", "complaining in a whiny manner", "adjective"),
    ("reticent", "not revealing one's thoughts or feelings readily", "adjective"),
    ("sanguine", "optimistic or positive about the future", "adjective"),
    ("trepidation", "a feeling of fear about something", "noun"),
    ("unprecedented", "never done or known before", "adjective"),
    ("voracious", "wanting or devouring great quantities", "adjective"),
    ("wistful", "having or showing a feeling of vague longing", "adjective"),
    ("zealous", "having great energy or enthusiasm for a cause", "adjective"),
    ("abnegate", "to renounce or reject something desired", "verb"),
    ("anomaly", "something that deviates from what is standard", "noun"),
    ("bolster", "to support or strengthen", "verb"),
    ("circumlocution", "the use of many words where fewer would do", "noun"),
    ("dearth", "a scarcity or lack of something", "noun"),
    ("emollient", "soothing or softening", "adjective"),
    ("fractious", "irritable and quarrelsome", "adjective"),
    ("gregarious", "fond of company; sociable", "adjective"),
    ("hegemony", "leadership or dominance over others", "noun"),
    ("inexorable", "impossible to stop or prevent", "adjective"),
    ("laconic", "using very few words; concise", "adjective"),
    ("mollify", "to appease the anger of someone", "verb"),
    ("nefarious", "wicked or criminal", "adjective"),
    ("perfunctory", "carried out with minimum effort", "adjective"),
    ("recondite", "little known; abstruse", "adjective"),
    ("soporific", "tending to induce drowsiness or sleep", "adjective"),
    ("taciturn", "reserved or uncommunicative in speech", "adjective"),
    ("unassailable", "unable to be attacked or questioned", "adjective"),
    ("vituperate", "to blame or insult in strong language", "verb"),
    ("whimsical", "playfully quaint or fanciful", "adjective"),
    ("zeal", "great energy or enthusiasm for a cause", "noun"),
    ("aberration", "a departure from what is normal", "noun"),
    ("acumen", "the ability to make good judgments", "noun"),
    ("aesthetic", "concerned with beauty or the appreciation of beauty", "adjective"),
    ("ambivalent", "having mixed feelings about something", "adjective"),
    ("anachronism", "something belonging to a different time period", "noun"),
    ("antithesis", "a person or thing that is the direct opposite", "noun"),
    ("apocryphal", "of doubtful authenticity; widely believed but false", "adjective"),
    ("arbitrary", "based on random choice rather than reason", "adjective"),
    ("archaic", "very old or old-fashioned", "adjective"),
    ("artful", "clever or skillful, typically in a crafty way", "adjective"),
    ("astute", "having an ability to accurately assess situations", "adjective"),
    ("auspicious", "conducive to success; favorable", "adjective"),
    ("austere", "severe or strict in manner or appearance", "adjective"),
    ("avarice", "extreme greed for wealth or material gain", "noun"),
    ("bauble", "a showy but worthless ornament", "noun"),
    ("beleaguer", "to cause persistent difficulty to someone", "verb"),
    ("benign", "gentle and kind; not harmful", "adjective"),
    ("blandishment", "a flattering statement used to persuade", "noun"),
]

@router.get("/word")
async def get_random_word(user: User = Depends(get_current_user)):
    word, definition, pos = random.choice(SEED_WORDS)
    return {"word": word, "definition": definition, "part_of_speech": pos}


@router.get("/word/{word}")
async def lookup_word(word: str, user: User = Depends(get_current_user)):
    try:
        async with httpx.AsyncClient() as client:
            resp = await client.get(f"https://api.dictionaryapi.dev/api/v2/entries/en/{word}", timeout=10)
        if resp.status_code == 200:
            data = resp.json()
            if data:
                entry = data[0]
                meanings = entry.get("meanings", [])
                definitions = []
                for m in meanings:
                    for d in m.get("definitions", [])[:2]:
                        definitions.append({
                            "definition": d.get("definition", ""),
                            "part_of_speech": m.get("partOfSpeech", ""),
                            "example": d.get("example"),
                        })
                return {
                    "word": entry.get("word", word),
                    "phonetic": entry.get("phonetic", ""),
                    "audio": next((a.get("audio") for a in entry.get("phonetics", []) if a.get("audio")), None),
                    "definitions": definitions[:4],
                }
    except Exception:
        pass
    for w, d, p in SEED_WORDS:
        if w.lower() == word.lower():
            return {"word": w, "phonetic": "", "audio": None, "definitions": [{"definition": d, "part_of_speech": p, "example": None}]}
    return {"word": word, "phonetic": "", "audio": None, "definitions": [{"definition": "Word not found. Try another.", "part_of_speech": "", "example": None}]}


@router.get("/quote")
async def get_random_quote(user: User = Depends(get_current_user)):
    try:
        async with httpx.AsyncClient() as client:
            resp = await client.get("https://api.quotable.io/random", timeout=10)
        if resp.status_code == 200:
            data = resp.json()
            return {"quote": data.get("content", ""), "author": data.get("author", "Unknown")}
    except Exception:
        pass
    quotes = [
        ("The only limit to our realization of tomorrow is our doubts of today.", "Franklin D. Roosevelt"),
        ("In the middle of difficulty lies opportunity.", "Albert Einstein"),
        ("What we think, we become.", "Buddha"),
        ("The best time to plant a tree was 20 years ago. The second best time is now.", "Chinese Proverb"),
        ("Your time is limited, don't waste it living someone else's life.", "Steve Jobs"),
        ("It does not matter how slowly you go as long as you do not stop.", "Confucius"),
        ("The future belongs to those who believe in the beauty of their dreams.", "Eleanor Roosevelt"),
        ("Success is not final, failure is not fatal: it is the courage to continue that counts.", "Winston Churchill"),
        ("Be the change that you wish to see in the world.", "Mahatma Gandhi"),
        ("Innovation distinguishes between a leader and a follower.", "Steve Jobs"),
        ("Education is the most powerful weapon which you can use to change the world.", "Nelson Mandela"),
        ("Everything you can imagine is real.", "Pablo Picasso"),
        ("If you want knowledge, go to work for it.", "Thomas Edison"),
        ("Believe you can and you're halfway there.", "Theodore Roosevelt"),
        ("The only way to do great work is to love what you do.", "Steve Jobs"),
        ("Life is what happens when you're busy making other plans.", "John Lennon"),
        ("Spread love everywhere you go. Let no one ever come to you without leaving happier.", "Mother Teresa"),
        ("Always remember that you are absolutely unique. Just like everyone else.", "Margaret Mead"),
        ("Don't judge each day by the harvest you reap but by the seeds that you plant.", "Robert Louis Stevenson"),
        ("The greatest glory in living lies not in never falling, but in rising every time we fall.", "Nelson Mandela"),
        ("The way to get started is to quit talking and begin doing.", "Walt Disney"),
        ("It is during our darkest moments that we must focus to see the light.", "Aristotle"),
        ("Whoever is happy will make others happy too.", "Anne Frank"),
        ("You will face many defeats in life, but never let yourself be defeated.", "Maya Angelou"),
        ("Never let the fear of striking out keep you from playing the game.", "Babe Ruth"),
    ]
    quote, author = random.choice(quotes)
    return {"quote": quote, "author": author}
