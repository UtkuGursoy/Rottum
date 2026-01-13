# main.server
# main.server
from flask import Flask, send_file, abort, request, jsonify
import os

from LLM.creativity_score import evaluate, random_theme, get_generator
from LLM.image_generator_replicate_api  import get_model, create_image, batch_fetch_images, fetch_image

from concurrent.futures import ThreadPoolExecutor

from LLM.Tagmatcher import tagmatcher_endpoint, initialize_tag_matcher

from flasggermeta import (
    tagmatch_spec,
    score_prompt_spec,
    start_score_spec,
    score_status_spec,
    start_tag_match_spec,
    tag_status_spec,
    generate_image_spec,
    batch_images_spec,
    fetch_image_spec,
    start_fetch_spec,
    fetch_status_spec
)

from flasgger import Swagger
from flasgger import swag_from
import traceback

import uuid

app = Flask(__name__)
Swagger(app)

# ─── background job infrastructure ────────────────────────────────────────────
executor = ThreadPoolExecutor(max_workers=4)
_jobs = {}  # job_id → { 'future': Future, 'old_id': str }

DATA_DIR = os.path.join(os.path.dirname(__file__), "data")

@app.before_request
def initialize_models():
    # load all of your HF pipelines up‐front
    get_generator()
    get_model()
    initialize_tag_matcher() 
    app.logger.info("All LLM & diffusion pipelines initialized.")

@app.route('/images/<image_id>')
def get_image(image_id):
    filename = f"{image_id}.jpg"
    image_path = os.path.join(os.path.dirname(__file__), 'data', filename)
    if not os.path.isfile(image_path):
        abort(404, description=f"Image {filename} not found")
    return send_file(image_path, mimetype='image/jpg')


@swag_from(tagmatch_spec)
@app.route('/tagmatch', methods=['POST'])
def tagmatch():
    data = request.get_json(force=True)
    return jsonify(tagmatcher_endpoint(data))


@swag_from(score_prompt_spec)
@app.route('/score', methods=['POST'])
def score_prompt():
    data        = request.get_json(force=True)
    user_prompt = data['user_prompt']
    # fall back to a random theme if none provided
    theme       = data.get('theme') or random_theme()
    return jsonify(evaluate(user_prompt, theme))


@swag_from(start_score_spec)
@app.route('/start_score', methods=['POST'])
def start_score():
    data       = request.get_json(force=True)
    prompt     = data.get("user_prompt")
    if not prompt:
        abort(400, "`user_prompt` is required")
    theme      = data.get("theme")
    job_id     = uuid.uuid4().hex
    future     = executor.submit(evaluate, prompt, theme)
    _jobs[job_id] = {"future": future}
    return jsonify({"job_id": job_id})

@swag_from(score_status_spec)
@app.route('/score_status/<job_id>', methods=['GET'])
def score_status(job_id):
    info   = _jobs.get(job_id) or abort(404, "Unknown job_id")
    future = info["future"]
    if not future.done():
        return jsonify({"status": "running"})
    del _jobs[job_id]
    try:
        result = future.result()
        return jsonify({"status": "done", **result})
    except Exception as e:
        tb = traceback.format_exc()
        app.logger.error(tb)
        return jsonify({
            "status":  "error",
            "message": str(e),
            "traceback": tb
        }), 500
        
@swag_from(start_tag_match_spec)
@app.route('/start_tag_match', methods=['POST'])
def start_tag_match():
    data      = request.get_json(force=True)
    card_data = data.get("cards") or abort(400, "Request must include 'cards' list")

    job_id     = uuid.uuid4().hex
    future     = executor.submit(tagmatcher_endpoint, card_data)
    _jobs[job_id] = {"future": future}
    return jsonify({"job_id": job_id})

@swag_from(tag_status_spec)
@app.route('/tag_status/<job_id>', methods=['GET'])
def tag_status(job_id):
    info   = _jobs.get(job_id) or abort(404, "Unknown job_id")
    future = info["future"]

    if not future.done():
        return jsonify({"status": "running"})

    del _jobs[job_id]
    try:
        result = future.result()
        return jsonify({"status": "done", "result": result})
    except Exception as e:
        tb = traceback.format_exc()
        return jsonify({
            "status":    "error",
            "message":   str(e),
            "traceback": tb
        }), 500

@swag_from(generate_image_spec)
@app.route('/images', methods=['POST'])
def generate_image():
    data     = request.get_json(force=True)
    prompt   = data.get("prompt")
    image_id = data.get("image_id")

    if not prompt and not image_id:
        abort(400, description="Must supply `prompt` or `image_id`.")

    # prepend our card‐style hint
    if prompt:
        prompt = f"Generate a game card style image with this prompt: {prompt}"

    try:
        img_path = create_image(
            prompt=prompt,
            image_id=image_id,
            data_dir=DATA_DIR
        )
    except Exception as e:
        app.logger.error(f"Diffusion error: {e}")
        abort(500, description="Failed to generate or fetch image.")

    return send_file(
        img_path,
        mimetype='image/jpeg',
        as_attachment=True,
        download_name=os.path.basename(img_path)
    )


@swag_from(batch_images_spec)
@app.route('/batch_images', methods=['POST'])
def batch_images():
    data     = request.get_json(force=True)
    img_ids  = data.get("image_ids")
    prompt   = data.get("prompt")
    if not img_ids or not prompt:
        abort(400, "Must supply `image_ids` and `prompt`")
    try:
        resp = batch_fetch_images(
            img_ids,
            prompt,
            data_dir=DATA_DIR
        )
        return jsonify(resp)
    except Exception as e:
        tb = traceback.format_exc()
        app.logger.error(tb)
        return jsonify({
            "error":     str(e),
            "traceback": tb
        }), 500


@swag_from(fetch_image_spec)
@app.route('/fetch_image', methods=['POST'])
def fetch_image_endpoint():
    data    = request.get_json(force=True)
    img_id  = data.get("image_id")
    prompt  = data.get("prompt")
    if img_id is None or not prompt:
        abort(400, "Must supply `image_id` and `prompt`")
    try:
        resp = fetch_image(
            image_id=img_id,
            prompt=prompt,
            data_dir=DATA_DIR
        )
        return jsonify(resp)
    except Exception as e:
        tb = traceback.format_exc()
        app.logger.error(tb)
        return jsonify({
            "error":     str(e),
            "traceback": tb
        }), 500
    

@swag_from(start_fetch_spec)
@app.route('/start_fetch', methods=['POST'])
def start_fetch():
    data     = request.get_json(force=True)
    image_id = data.get("image_id")
    prompt   = data.get("prompt")
    if image_id is None or not prompt:
        abort(400, "Must supply `image_id` and `prompt`")

    job_id = uuid.uuid4().hex
    future = executor.submit(
        fetch_image,
        image_id=int(image_id),
        prompt=prompt,
        data_dir=DATA_DIR
    )
    _jobs[job_id] = {'future': future, 'old_id': f"{int(image_id):03d}"}
    return jsonify({"job_id": job_id})


@swag_from(fetch_status_spec)
@app.route('/status/<job_id>', methods=['GET'])
def fetch_status(job_id):
    info   = _jobs.get(job_id) or abort(404, "Unknown job_id")
    future = info['future']
    if not future.done():
        return jsonify({"status": "running"})

    del _jobs[job_id]
    try:
        result = future.result()
        return jsonify({"status": "done", **result})
    except Exception as e:
        tb = traceback.format_exc()
        return jsonify({
            "status":    "error",
            "message":   str(e),
            "traceback": tb
        }), 404


# ─── Generate New Stats ────────────────────────────────────────────────────────
@app.route('/stats', methods=['POST'])
def generate_stats():
    """
    POST /stats
    Request Headers:
        Content-Type: application/json
        Accept: application/json
    Request JSON body:
        { ... }  # arbitrary JSON input
    Response Headers:
        Content-Type: application/json
    Response JSON body:
        { ... }  # computed stats JSON
    """
    # implementation omitted
    pass

# ─── List All Images ───────────────────────────────────────────────────────────
@app.route('/images', methods=['GET'])
def list_images():
    """
    GET /images
    Request Headers:
        Accept: application/json
    Response Headers:
        Content-Type: application/json
    Response JSON body:
        {
            "images": ["00.jpg", "01.jpg", ...]
        }
    """
    # implementation omitted
    pass

# ─── Load Card Data ────────────────────────────────────────────────────────────
@app.route('/cards', methods=['GET'])
def list_cards():
    """
    GET /cards
    Request Headers:
        Accept: application/json
    Response Headers:
        Content-Type: application/json
    Response JSON body:
        {
            "cards": [ { ... }, { ... }, ... ]
        }
    """
    # implementation omitted
    pass

@app.route('/cards/<string:card_id>', methods=['GET'])
def get_card(card_id):
    """
    GET /cards/<card_id>
    Request Headers:
        Accept: application/json
    Response Headers:
        Content-Type: application/json
    Response JSON body:
        { ... }  # data for card_id
    """
    # implementation omitted
    pass

if __name__ == '__main__':
    # On Windows you can also do: python server.py
    app.run(host='0.0.0.0', port=5000, debug=True)
