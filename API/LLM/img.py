import gradio as gr
import os
import random
import replicate


replicate_client = replicate.Client(api_token=REPLICATE_API_TOKEN)

def generate_image(prompt):
    if not prompt:
        return "Prompt is required.", None

    enhanced_prompt = (
        f"{prompt}, anthropomorphic, 3D render, chaotic composition, hyperrealism, "
        "character design with bulging eyes, standing pose, without any expression, vibrant colors, "
        "tiny detailed arms and legs with round fingers, italian brainrot style, PIXAR style, "
        "soft shadows, studio lighting quality, subsurface scattering, ray tracing, 8k render, "
        "octane render, Blender 3D, Dreamworks animation style, perfect composition, "
        "professionally animated, trending on Artstation."
    )

    try:
        output = replicate_client.run(
            "bytedance/sdxl-lightning-4step:6f7a773af6fc3e8de9d5a3c00be77c17308914bf67772726aff83496ba1e3bbe",
            input={
                "seed": random.randint(0, 2**32 - 1),
                "prompt": enhanced_prompt,
                "width": 1024,
                "height": 1024,
                "scheduler": "K_EULER",
                "num_outputs": 1,
                "guidance_scale": 0,
                "negative_prompt": "worst quality, low quality",
                "num_inference_steps": 4,
                "disable_safety_checker": True,
            },
        )
        return None, str(output[0])


    except Exception as e:
        return f"Error: {str(e)}", None


# gradio app
demo = gr.Interface(
    fn=generate_image,
    inputs=gr.Textbox(label="Enter your prompt"),
    outputs=[
        gr.Textbox(label="Message"),
        gr.Image(label="Generated Image"),
    ],
    title="3D Brainrot Character Generator",
    description="Enter a short character idea prompt and generate a vibrant 3D brainrot-style image using Replicate's SDXL-Lightning model.",
)

if __name__ == "__main__":
    demo.launch()
