# API/LLM/creativity_score.py

from transformers import AutoTokenizer, AutoModelForCausalLM, pipeline
import random
import torch

THEME_POOL = [
    "banana", "shark", "student", "apple", "cinnamon",
    "an old dirty class board", "a couch", "a monkey", "a German language book"
]

FEW_SHOT_EXAMPLES = """
Theme: banana
User: a banana knight who slips into battles, leaving a trail of chaos
Creativity Score: 9
Reason: Clever use of banana traits (slippery) in a combat context. Witty and on-theme.

Theme: shark
User: a violin-playing ghost who haunts abandoned libraries
Creativity Score: 2
Reason: Creative but completely unrelated to 'shark'. Off-theme answers are heavily penalized.

Theme: German language book
User: a banana warrior who slips into battles
Creativity Score: 2
Reason: This is a banana-themed concept but the given theme was 'German language book'. Therefore, it's penalized for irrelevance.

Theme: couch
User: a sentient couch that traps lazy people and feeds on procrastination
Creativity Score: 9
Reason: Perfectly uses couch-associated traits. Funny and conceptually rich.

Theme: shark
User: a shark in Gucci loafers who negotiates underwater real estate
Creativity Score: 10
Reason: Absurd, but perfectly ties shark habitat with human vanity. Strong thematic relevance.
"""

SYSTEM_PROMPT = f"""
You are a creativity judge for a chaotic card game inspired by absurd humor and Italian brain rot.
You must evaluate the user's card description based on:
1. Creativity and Wittiness (absurdity, humor, originality)
2. STRICT Theme relevance: If the response is not clearly related to the theme, give a Creativity Score of 3 or below, no matter how clever it is.

Give a Creativity Score from 1 to 10, and a short explanation why.

{FEW_SHOT_EXAMPLES}
"""

# Lazy load model (so server can import it cleanly)
_generator = None

def get_generator():
    global _generator
    if _generator is None:
        model_id = "microsoft/phi-2"

        # 1) Tokenizer as before
        tokenizer = AutoTokenizer.from_pretrained(model_id)

        # 2) Force a full CPU load (no sharding, no meta tensors)
        model = AutoModelForCausalLM.from_pretrained(
            model_id,
            torch_dtype=torch.float32,
            device_map=None,
            low_cpu_mem_usage=True
        )
        # (no .to("cpu") call)

        # 3) Build a CPU pipeline
        _generator = pipeline(
            "text-generation",
            model=model,
            tokenizer=tokenizer,
            device=-1
        )

    return _generator

def evaluate(user_input: str, theme: str) -> dict:
    prompt = SYSTEM_PROMPT + f"\nTheme: {theme}\nUser: {user_input}\nCreativity Score:"
    raw = get_generator()(
        prompt,
        max_new_tokens=50,
        temperature=0.7,
        do_sample=True
    )[0]["generated_text"]

    result = raw.split("Creativity Score:")[-1].strip().split("\n")
    score  = result[0].strip()
    reason = result[1].strip() if len(result) > 1 else "(No explanation found.)"
    return {
        "theme":      theme,
        "user_input": user_input,
        "score":      score,
        "reason":     reason
    }

def random_theme():
    return random.choice(THEME_POOL)
