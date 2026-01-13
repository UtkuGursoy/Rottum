##LLM Module class that will do the funky llm stuff

# API/LLM/main.py

from creativity_score import evaluate as evaluate_creativity, random_theme
# from image_generator import generate_image
# from new_stat import evaluate_stats

def run_creativity_judge():
    while True:
        theme = random_theme()
        print(f"\nTheme: {theme}")
        user_input = input("Describe your card (or type 'exit'):\n> ")
        if user_input.lower() == "exit":
            break
        result = evaluate_creativity(user_input, theme)
        print(f"\nCreativity Score: {result['score']}\n Reason: {result['reason']}")


if __name__ == "__main__":
    print("Choose a module:")
    print("1. Creativity Judge")
    print("2. Image Generator (coming soon)")
    print("3. Stat Evaluator (coming soon)")
    choice = input("Enter 1, 2, or 3:\n> ")

    if choice == "1":
        run_creativity_judge()
    elif choice == "2":
        print("🔧 Image Generator not implemented yet.")
        # generate_image()
    elif choice == "3":
        print("Stat Evaluator not implemented yet.")
        # evaluate_stats()
    else:
        print("Invalid choice.")
