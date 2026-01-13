import os
import replicate
import random
import urllib.request
import threading
from uuid import uuid4
from time import perf_counter
from collections import defaultdict
from threading import Lock

# cache the Replicate client
t = ""
_replicate_client    = None

_counters_lock = Lock()
_runtime_counters = defaultdict(int)

def get_model():
    global _replicate_client
    if _replicate_client is None:
        _replicate_client = replicate.Client(api_token=t)
    return _replicate_client

def create_image(prompt: str, image_id: str = None, data_dir: str = None) -> str:
    # ... your existing text2img code ...
    data_dir = data_dir or os.path.join(os.path.dirname(__file__), "..", "data")
    os.makedirs(data_dir, exist_ok=True)

    if image_id:
        fn = f"{image_id}.png"
        path = os.path.join(data_dir, fn)
        if os.path.isfile(path):
            return path

    client = get_model()
    enhanced_prompt = prompt + ", anthropomorphic, 3D render, no background, hyperrealism"
    urls = client.run(
        "bytedance/sdxl-lightning-4step:…",
        input={
            "seed": random.randint(0,2**32-1),
            "prompt": enhanced_prompt,
            "width":1024, "height":1024,
            "scheduler":"K_EULER",
            "num_outputs":1,
            "guidance_scale":0,
            "negative_prompt":"worst quality, low quality",
            "num_inference_steps":4,
            "disable_safety_checker":True,
        },
    )
    image_url = urls[0]
    new_id    = image_id or uuid4().hex[:8]
    out_fn     = f"{new_id}.png"
    out_path   = os.path.join(data_dir, out_fn)
    urllib.request.urlretrieve(image_url, out_path)
    return out_path

def fetch_image(prompt: str, image_id: str, data_dir: str = None) -> str:
    # ... your existing img2img code for a single image ...
    # (unchanged)
    raise NotImplementedError("Use batch_fetch_images for multi-ID workflows")

def batch_fetch_images(image_ids: list[int], prompt: str, data_dir: str = None) -> dict:
    """
    - Expects base images in data/CardArt/<old_id>.png (3 digits)
    - Returns {"results":[{old_id,new_id,url}], "time_ms":...}
    - Downloads each URL in background into data/LambdaArt/<new_id>.png
    """

    global _runtime_counters

    base_dir   = data_dir or os.path.join(os.path.dirname(__file__), "..", "data")
    cardart    = os.path.join(base_dir, "CardArt")
    lambda_dir = os.path.join(base_dir, "LambdaArt")
    os.makedirs(lambda_dir, exist_ok=True)

    client = get_model()  # your authenticated replicate.Client
    start   = perf_counter()
    results = []

    def download_task(url: str, dest_path: str):
        try:
            urllib.request.urlretrieve(url, dest_path)
        except Exception as e:
            print(f"[LambdaArt] Failed to download {url} → {dest_path}: {e}")

    for raw in image_ids:
        old_id = f"{int(raw):03d}"

        with _counters_lock:
            cnt = _runtime_counters[old_id]
            if cnt > 999:
                raise ValueError(f"No more slots for base ID {old_id}")
            _runtime_counters[old_id] += 1

        new_id = f"{old_id}{cnt:03d}"

        orig_path = os.path.join(cardart, f"{old_id}.png")
        if not os.path.isfile(orig_path):
            raise FileNotFoundError(f"Base image {old_id}.png not found in {cardart}")

        # ← Use the correct version tag (Stable Diffusion 2.1 img2img)  
        with open(orig_path, "rb") as img_file:
            output = client.run(
            "timothybrooks/instruct-pix2pix:30c1d0b916a6f8efce20493f5d61ee27491ab2a60437c13c588468b9810ec23f",
            input={
                "image": open(orig_path, "rb"),
                "prompt": prompt,
                "num_outputs": 1,
                "num_inference_steps": 50,        # cut in half for speed & cost
                "guidance_scale": 7.5,
                "image_guidance_scale": 1.5
            },
            )


        result_url = output[0] if isinstance(output[0], str) else output[0].url

        dest = os.path.join(lambda_dir, f"{new_id}.png")
        threading.Thread(target=download_task, args=(result_url, dest), daemon=True).start()

        results.append({
            "old_id": old_id,
            "new_id": new_id,
            "url":     result_url
        })

    elapsed_ms = int((perf_counter() - start) * 1000)
    return {"results": results, "time_ms": elapsed_ms}


# In image_generator_replicate_api.py

def fetch_image(image_id: int, prompt: str, data_dir: str = None) -> dict:
    """
    - Expects a base image in data/CardArt/<old_id>.png (3 digits)
    - Returns {"old_id":..., "new_id":..., "url":..., "time_ms":...}
    - Spawns a background thread to download into data/LambdaArt/<new_id>.png
    """
    global _runtime_counters

    base_dir   = data_dir or os.path.join(os.path.dirname(__file__), "..", "data")
    cardart    = os.path.join(base_dir, "CardArt")
    lambda_dir = os.path.join(base_dir, "LambdaArt")
    os.makedirs(lambda_dir, exist_ok=True)

    client = get_model()
    start  = perf_counter()

    # download helper
    def download_task(url: str, dest_path: str):
        try:
            urllib.request.urlretrieve(url, dest_path)
        except Exception as e:
            print(f"[LambdaArt] Failed to download {url} → {dest_path}: {e}")

    # normalize and allocate new ID
    old_id = f"{int(image_id):03d}"

    with _counters_lock:
        cnt = _runtime_counters[old_id]
        if cnt > 999:
            raise ValueError(f"No more slots for base ID {old_id}")
        _runtime_counters[old_id] += 1

    new_id = f"{old_id}{cnt:03d}"

    # locate source file
    orig_path = os.path.join(cardart, f"{old_id}.png")
    if not os.path.isfile(orig_path):
        raise FileNotFoundError(f"Base image {old_id}.png not found in {cardart}")

    # run img2img
    with open(orig_path, "rb") as img_file:
        output = client.run(
            "stability-ai/stable-diffusion-img2img:15a3689ee13b0d2616e98820eca31d4c3abcd36672df6afce5cb6feb1d66087d",
            input={"image": img_file, "prompt": prompt, "negative_prompt":"", "prompt_strength":0.8}
        )
    result_url = output[0] if isinstance(output[0], str) else output[0].url

    # background download
    dest = os.path.join(lambda_dir, f"{new_id}.png")
    threading.Thread(target=download_task, args=(result_url, dest), daemon=True).start()

    elapsed_ms = int((perf_counter() - start) * 1000)
    return {"old_id": old_id, "new_id": new_id, "url": result_url, "time_ms": elapsed_ms}


