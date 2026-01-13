import os
from uuid import uuid4
from diffusers import StableDiffusionPipeline
import torch

# cache the pipeline
_model: StableDiffusionPipeline = None

def get_model():
    """Eager‐load the HF diffuser pipeline (called on app startup)."""
    global _model
    if _model is None:
        model_id = "runwayml/stable-diffusion-v1-5"
        device = "cuda" if torch.cuda.is_available() else "cpu"
        _model = StableDiffusionPipeline.from_pretrained(
            model_id,
            torch_dtype=torch.float16 if device=="cuda" else torch.float32,
        ).to(device)
        # optional speedups
        _model.enable_attention_slicing()
    return _model

def create_or_fetch_image(prompt: str, image_id: str = None, data_dir: str = None) -> str:
    """
    If image_id is given and file exists, return its path.
    Otherwise generate a new image for prompt, save it under a new UUID,
    and return that path.
    """
    data_dir = data_dir or os.path.join(os.path.dirname(__file__), "..", "data")
    os.makedirs(data_dir, exist_ok=True)

    # 1) if they asked for an existing id, try to load it
    if image_id:
        filename = f"{image_id}.jpg"
        full_path = os.path.join(data_dir, filename)
        if os.path.isfile(full_path):
            return full_path
        # else fall‐through to generation

    # 2) generate a fresh one
    model = get_model()
    img = model(prompt, guidance_scale=7.5).images[0]  # PIL.Image
    new_id = image_id or uuid4().hex[:8]               # short unique ID
    filename = f"{new_id}.jpg"
    full_path = os.path.join(data_dir, filename)
    img.save(full_path, format="JPEG")
    return full_path