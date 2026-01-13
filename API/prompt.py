import os
from PIL import Image
from transformers import VisionEncoderDecoderModel, ViTImageProcessor, AutoTokenizer
import torch

# Define input/output paths
image_folder = "data/CardArt"
output_folder = "data/prompts"

# Make sure output folder exists
os.makedirs(output_folder, exist_ok=True)

# Load model, processor, and tokenizer
model_name = "nlpconnect/vit-gpt2-image-captioning"
model = VisionEncoderDecoderModel.from_pretrained(model_name)
processor = ViTImageProcessor.from_pretrained(model_name)
tokenizer = AutoTokenizer.from_pretrained(model_name)

# Use GPU if available
device = torch.device("cuda" if torch.cuda.is_available() else "cpu")
model.to(device)

# Loop through all image files
for filename in os.listdir(image_folder):
    if filename.lower().endswith((".png", ".jpg", ".jpeg", ".webp")):
        image_id = os.path.splitext(filename)[0]  # "100" from "100.png"
        image_path = os.path.join(image_folder, filename)
        print(f"🖼️ Processing ID: {image_id}")

        try:
            # Load and preprocess image
            image = Image.open(image_path).convert("RGB")
            pixel_values = processor(images=image, return_tensors="pt").pixel_values.to(device)

            # Generate prompt using greedy decoding
            with torch.no_grad():
                output_ids = model.generate(pixel_values, max_length=64)
                caption = tokenizer.decode(output_ids[0], skip_special_tokens=True).strip()

            # Save prompt to text file
            prompt_path = os.path.join(output_folder, f"{image_id}.txt")
            with open(prompt_path, "w") as f:
                f.write(caption)

            print(f"✅ Saved: {prompt_path}")
        except Exception as e:
            print(f"❌ Error processing {filename}: {e}")
