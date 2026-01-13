from sentence_transformers import SentenceTransformer
from sklearn.metrics.pairwise import cosine_similarity
import numpy as np

# Description of monster tags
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

#Load the embedding model
model = SentenceTransformer("all-MiniLM-L6-v2")

# Generate normalized tag embeddings 
tags = list(monster_tag_descriptions.keys())
tag_texts = list(monster_tag_descriptions.values())
tag_embeddings = model.encode(tag_texts, normalize_embeddings=True)
tag_dict = dict(zip(tags, tag_embeddings))

# Create a card embedding from combined inputs
def embed_card(prompt, name, card_id, class_name):
    full_text = f"Prompt: {prompt}. Name: {name}. ID: {card_id}. Class: {class_name}."
    return model.encode(full_text, normalize_embeddings=True)

# Compare to all tag embeddings and return top 10 
def top_k_tags(card_vector, k=10):
    all_vectors = np.stack(list(tag_dict.values()))
    similarities = cosine_similarity([card_vector], all_vectors)[0]
    best_indices = np.argsort(similarities)[-k:][::-1]
    best_tags = [(tags[i], round(float(similarities[i]), 4)) for i in best_indices]
    return best_tags

# example
if __name__ == "__main__":
    prompt = "A holy guardian who thrives when fighting alongside allies"
    name = "Lightwarden"
    card_id = "103"
    class_name = "Paladin"

    card_embedding = embed_card(prompt, name, card_id, class_name)
    matches = top_k_tags(card_embedding)

    print("\nTop 10 Matching Monster Tags:\n")
    for tag, score in matches:
        print(f"{tag}: {score:.4f}")

