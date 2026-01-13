
import os
import pickle
from sentence_transformers import SentenceTransformer
from sklearn.metrics.pairwise import cosine_similarity
import numpy as np

# mosnter 
monster_tag_descriptions = {
    "Stinky": "Carries a noticeable odor that tends to keep others away. Performs better on its own, growing more capable when not accompanied by friendly monsters.",
    "Cooperative": "Thrives in the company of allies, growing stronger and tougher when friendly monsters are nearby.",
    "Shield": "Protects itself with a shield, blocking the first incoming damage completely.",
    "Shield2": "Blocks the first two damage instances completely, like a tank fortified for multiple hits.",
    "ExtraSwing": "Attacks an additional time, embodying swift repeated motion.",
    "Rampager": "Attacks two additional times with relentless fury.",
    "SingleStrike": "Only attacks once but with focused precision.",
    "Insightful": "Draws an extra card next turn, gaining foresight.",
    "Cleave": "Hits another monster in the same lane simultaneously.",
    "Overkill": "Excess damage is transferred to the opponent.",
    "Ambush": "Destroys the opposing monster at round start.",
    "Evasive": "Has a 33% chance to dodge any damage with agility.",
    "Spellslinger": "Plays the top spell of your deck next to this card.",
    "Slippery": "Reduces the attack of incoming threats through elusive movement.",
    "Recycler": "Revives a monster from your graveyard next to it.",
    "Enrage": "Gains ATK after surviving damage, becoming stronger through conflict.",
    "Rally": "Fills empty zones with reinforcements when triggered.",
    "Overstuffed": "Becomes stronger when surrounded on a full lane.",
    "Season": "Enhances all spells this turn with temporal power.",
    "Deathburst": "Deals damage to the opponent when it dies.",
    "Sanctuary": "Gains bonuses when uncontested in its lane.",
    "Regrowth": "Heals the player at the end of each turn.",
    "LeftHanded": "Gains power when played in the leftmost lane.",
    "RightHanded": "Gains power when played in the rightmost lane.",
    "Nucleus": "Strongest when played in the center lane.",
    "SoloStrider": "Performs best when it's the only card played.",
    "Calculated": "Thrives when exactly two cards are played.",
    "Normal": "Performs well in standard 3-card formations.",
    "Swarmer": "Thrives when four cards are played.",
    "Challenger": "Gains power when facing an opponent directly.",
    "Harbinger": "Deals early round-start damage to the opponent.",
    "Hollowpath": "Empowered by an empty middle lane.",
    "OpenLeft": "Stronger if left lane is unoccupied.",
    "OpenRight": "Stronger if right lane is unoccupied.",
    "Researcher": "Summons a spell from the bottom of the deck.",
    "Conscriptor": "Summons a monster from the top of your deck.",
    "Nostalgia": "Brings back an old monster from your graveyard.",
    "Spellproof": "Immune to all forms of spell damage."
}

# spells
spell_tag_descriptions = {
    "Deal_Damage": "Delivers damage to the first valid target.",
    "Deal_Damage_To_Monster": "Damages a single monster specifically.",
    "Deal_Damage_To_Opponent": "Inflicts damage directly to the opponent.",
    "Deal_Damage_To_Self": "Damages yourself.",
    "Increase_Draws_Player": "Increases the number of cards the player draws.",
    "Increase_Draws_Opponent": "Increases the number of cards the opponent draws.",
    "Decrease_Draws_Player": "Reduces the number of cards the player draws.",
    "Decrease_Draws_Opponent": "Reduces the number of cards the opponent draws.",
    "Deal_Damage_To_All_Opponent_Monsters": "Damages all opponent monsters at once.",
    "Deal_Damage_To_All_Monsters": "Damages all monsters in play.",
    "Deal_Damage_To_Lane": "Damages all entities in a lane.",
    "Deal_Damage_To_Opponent_Lane": "Damages opponent’s lane specifically.",
    "Increase_Health_All": "Increases health of all monsters on the field.",
    "Increase_Health_Player": "Increases the player’s health.",
    "Decrease_Attack_All": "Reduces attack of all monsters on the field.",
    "Decrease_Attack_Opponent": "Reduces opponents’ monsters attack.",
    "Decrease_Attack_Player": "Reduces the player’s monsters attack power.",
    "Increase_Attack_Player": "Increases the player’s monsters attack power.",
    "Deal_Damage_To_Own_Monsters": "Damages the player’s own monsters.",
    "Deal_Damage_To_Lowest_Opponent_Health_Monster": "Deals damage to the opponent’s weakest monster by health.",
    "Deal_Damage_To_Highest_Opponent_Health_Monster": "Deals damage to the opponent’s strongest monster by health.",
    "Deal_Damage_To_Highest_Opponent_Attack_Monster": "Deals damage to the opponent’s most powerful attack monster.",
    "Deal_Damage_To_Lowest_Opponent_Attack_Monster": "Deals damage to the opponent’s weakest attacker.",
    "Less_Attacks_Lane_Opponent": "Reduces the attacks of enemy monsters in one lane.",
    "Less_Attacks_ALL": "Reduces the attacks of all monsters in play.",
    "Less_Attacks_Opponent": "Reduces the attacks of all opponent monsters.",
    "More_Attacks_Opponent": "Increases the attacks of all opponent monsters.",
    "More_Attacks_Player": "Increases the attacks of all your monsters."
}

# globals
model = None
monster_tags = []
monster_embeddings = []
spell_tags = []
spell_embeddings = []

def initialize_tag_matcher():
    global model, monster_tags, monster_embeddings, spell_tags, spell_embeddings

    if model is None:
        # -- CORRECTED: use the ctor, not from_pretrained() --
        model = SentenceTransformer(
            "all-MiniLM-L6-v2",
            device="cpu",               # run on CPU
            cache_folder="offload_tmp"   # where to cache weights
        )

    def load_or_encode(tag_dict, filename):
        if os.path.exists(filename):
            with open(filename, 'rb') as f:
                return pickle.load(f)
        else:
            keys  = list(tag_dict.keys())
            descs = list(tag_dict.values())
            embeds = model.encode(descs, normalize_embeddings=True)
            with open(filename, 'wb') as f:
                pickle.dump((keys, embeds), f)
            return keys, embeds

    monster_tags, monster_embeddings = load_or_encode(
        monster_tag_descriptions, "monster_embeddings.pkl"
    )
    spell_tags, spell_embeddings     = load_or_encode(
        spell_tag_descriptions,   "spell_embeddings.pkl"
    )

def embed_card(prompt, name, card_id, class_name):
    text = f"Prompt: {prompt}. Name: {name}. ID: {card_id}. Class: {class_name}."
    return model.encode(text, normalize_embeddings=True)

def top_k_tags(card_vector, tag_keys, tag_embeddings, k=10):
    sims        = cosine_similarity([card_vector], tag_embeddings)[0]
    top_indices = np.argsort(sims)[-k:][::-1]
    return [
        {"tag": tag_keys[i], "score": round(float(sims[i]), 4)}
        for i in top_indices
    ]

def process_cards(card_data, k=10):
    results = []
    for card in card_data:
        ctype = card.get("type", "").lower()
        vec   = embed_card(
            card.get("prompt", ""),
            card.get("name", ""),
            card.get("card_id", ""),
            card.get("class_name", "")
        )

        if ctype == "monster":
            tags = top_k_tags(vec, monster_tags, monster_embeddings, k)
        elif ctype == "spell":
            tags = top_k_tags(vec, spell_tags, spell_embeddings, k)
        else:
            tags = []

        results.append({
            "cardId":   card.get("card_id", ""),
            "cardType": ctype,
            "tags":     tags
        })

    return results

def tagmatcher_endpoint(data):
    """
    Receives a list of cards and returns the top matching tags for each.
    Expected input: List[dict] with keys: prompt, name, card_id, class_name, type
    """
    return process_cards(data)