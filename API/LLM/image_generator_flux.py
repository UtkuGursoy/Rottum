import os
from huggingface_hub import login
from diffusers import FluxPipeline
import torch

HF_TOKEN = os.getenv("HF_TOKEN")
if not HF_TOKEN:
    raise RuntimeError("Set HF_TOKEN in your environment to access gated models")
login(token=HF_TOKEN)

_model: FluxPipeline = None

def get_model() -> FluxPipeline:
    global _model
    if _model is None:
        _model = FluxPipeline.from_pretrained(
            "black-forest-labs/FLUX.1-dev",
            torch_dtype=torch.bfloat16,
            use_auth_token=HF_TOKEN
        )
        _model.enable_model_cpu_offload()
    return _model


def create_or_fetch_image(prompt: str = None,
                           image_id: str = None,
                           data_dir: str = None) -> str:
    """
    If image_id is given and file exists, return its path.
    Otherwise generate a new image for `prompt` using the FLUX pipeline,
    save it under a new UUID (or the provided image_id), and return that path.
    """
    data_dir = data_dir or os.path.join(os.path.dirname(__file__), "..", "data")
    os.makedirs(data_dir, exist_ok=True)

    # 1) if they requested an existing image by id, return it if found
    if image_id:
        filename = f"{image_id}.jpg"
        full_path = os.path.join(data_dir, filename)
        if os.path.isfile(full_path):
            return full_path
        # fall through to generation if not found

    if not prompt:
        raise ValueError("Must supply a `prompt` to generate a new image.")

    # 2) generate a fresh one via FLUX
    pipe = get_model()
    # fixed 512x512 resolution, moderate guidance and steps
    generator = torch.Generator("cpu").manual_seed(0)
    output = pipe(
        prompt,
        height=512,
        width=512,
        guidance_scale=3.5,
        num_inference_steps=50,
        max_sequence_length=512,
        generator=generator
    )
    img = output.images[0]  # PIL.Image

    # pick or reuse id
    new_id = image_id
    filename = f"{new_id}.jpg"
    full_path = os.path.join(data_dir, filename)
    img.save(full_path, format="JPEG")
    return full_path
