# Specification for /tagmatch
tagmatch_spec = {
    "tags": ["tagmatch"],
    "consumes": ["application/json"],
    "produces": ["application/json"],
    "parameters": [
        {
            "in": "body",
            "name": "body",
            "required": True,
            "schema": {
                "type": "array",
                "items": {
                    "type": "object",
                    "properties": {
                        "prompt":     {"type": "string"},
                        "name":       {"type": "string"},
                        "card_id":    {"type": "string"},
                        "class_name": {"type": "string"},
                        "type":       {"type": "string"}
                    }
                }
            }
        }
    ],
    "responses": {
        "200": {
            "description": "List of cards and top tag matches"
        }
    }
}

# Spec for /score (example)
score_prompt_spec = {
    "tags": ["score"],
    "parameters": [
        {
            "in": "body",
            "name": "body",
            "schema": {
                "type": "object",
                "required": ["user_prompt"],
                "properties": {
                    "user_prompt": {"type": "string"},
                    "theme":       {"type": "string"}
                }
            }
        }
    ],
    "responses": {
        "200": {
            "description": "Creativity score, reason, and theme used",
            "schema": {
                "type": "object",
                "properties": {
                    "theme":      {"type": "string"},
                    "user_input": {"type": "string"},
                    "score":      {"type": "string"},
                    "reason":     {"type": "string"}
                }
            }
        }
    }
}

# flasggermeta.py

start_score_spec = {
    "tags":      ["score"],
    "consumes":  ["application/json"],
    "produces":  ["application/json"],
    "parameters": [
        {
            "in":       "body",
            "name":     "body",
            "required": True,
            "schema": {
                "type":       "object",
                "required":   ["user_prompt"],
                "properties": {
                    "user_prompt": {"type": "string", "description": "Text to score"},
                    "theme":       {"type": "string", "description": "(optional) Theme to score against"}
                }
            }
        }
    ],
    "responses": {
        "200": {
            "description": "Returns job_id for polling",
            "schema": {
                "type":       "object",
                "properties": {
                    "job_id": {"type": "string"}
                }
            }
        },
        "400": {"description": "Missing user_prompt"},
    }
}

score_status_spec = {
    "tags":     ["score"],
    "produces": ["application/json"],
    "parameters": [
        {
            "in":       "path",
            "name":     "job_id",
            "required": True,
            "type":     "string",
            "description": "ID returned by /start_score"
        }
    ],
    "responses": {
        "200": {
            "description": "Current status or final result",
            "schema": {
                "oneOf": [
                    {
                        "type":       "object",
                        "properties": {
                            "status": {"type": "string", "enum": ["running"]}
                        }
                    },
                    {
                        "type":       "object",
                        "properties": {
                            "status":      {"type": "string", "enum": ["done"]},
                            "theme":       {"type": "string"},
                            "user_input":  {"type": "string"},
                            "score":       {"type": "string"},
                            "reason":      {"type": "string"}
                        }
                    },
                    {
                        "type":       "object",
                        "properties": {
                            "status":    {"type": "string", "enum": ["error"]},
                            "message":   {"type": "string"},
                            "traceback": {"type": "string"}
                        }
                    }
                ]
            }
        },
        "404": {"description": "Unknown job_id"},
        "500": {"description": "Error during evaluation"}
    }
}

# flasggermeta.py

start_tag_match_spec = {
    "tags":      ["tagmatch"],
    "consumes":  ["application/json"],
    "produces":  ["application/json"],
    "parameters": [
        {
            "in":       "body",
            "name":     "body",
            "required": True,
            "schema": {
                "type":       "object",
                "required":   ["cards"],
                "properties": {
                    "cards": {
                        "type":  "array",
                        "items": {
                            "type": "object",
                            "properties": {
                                "prompt":     {"type": "string"},
                                "name":       {"type": "string"},
                                "card_id":    {"type": "string"},
                                "class_name": {"type": "string"},
                                "type":       {"type": "string"}
                            }
                        }
                    }
                }
            }
        }
    ],
    "responses": {
        "200": {
            "description": "Returns job_id for polling",
            "schema": {
                "type":       "object",
                "properties": {
                    "job_id": {"type": "string"}
                }
            }
        },
        "400": {"description": "Missing 'cards' list"}
    }
}

tag_status_spec = {
    "tags":     ["tagmatch"],
    "produces": ["application/json"],
    "parameters": [
        {
            "in":          "path",
            "name":        "job_id",
            "required":    True,
            "type":        "string",
            "description": "ID returned by /start_tag_match"
        }
    ],
    "responses": {
        "200": {
            "description": "Current status or final tag results",
            "schema": {
                "oneOf": [
                    {
                        "type":       "object",
                        "properties": {
                            "status": {"type": "string", "enum": ["running"]}
                        }
                    },
                    {
                        "type":       "object",
                        "properties": {
                            "status": {"type": "string", "enum": ["done"]},
                            "result": {
                                "type":  "array",
                                "items": {
                                    "type": "object",
                                    "properties": {
                                        "cardId":   {"type": "string"},
                                        "cardType": {"type": "string"},
                                        "tags": {
                                            "type":  "array",
                                            "items": {
                                                "type": "object",
                                                "properties": {
                                                    "tag":   {"type": "string"},
                                                    "score": {"type": "number"}
                                                }
                                            }
                                        }
                                    }
                                }
                            }
                        }
                    },
                    {
                        "type":       "object",
                        "properties": {
                            "status":    {"type": "string", "enum": ["error"]},
                            "message":   {"type": "string"},
                            "traceback": {"type": "string"}
                        }
                    }
                ]
            }
        },
        "404": {"description": "Unknown job_id"},
        "500": {"description": "Error during tag matching"}
    }
}


# flasggermeta.py

generate_image_spec = {
    "tags":     ["images"],
    "consumes": ["application/json"],
    "produces": ["image/jpeg"],
    "parameters": [
        {
            "in":       "body",
            "name":     "body",
            "required": True,
            "schema": {
                "type":       "object",
                "required":   ["prompt"],
                "properties": {
                    "prompt": {
                        "type":        "string",
                        "description": "Diffusion prompt for generating a new image"
                    },
                    "image_id": {
                        "type":        "string",
                        "description": "(optional) existing ID to fetch"
                    }
                }
            }
        }
    ],
    "responses": {
        "200": {
            "description": "Generated (or fetched) JPEG image",
            "headers": {
                "Content-Disposition": {
                    "type":    "string",
                    "example": "attachment; filename=\"abc123.jpg\""
                }
            }
        },
        "400": {"description": "Missing prompt and image_id"},
        "500": {"description": "Diffusion or IO error"}
    }
}

# flasggermeta.py

batch_images_spec = {
    "tags":      ["images"],
    "consumes":  ["application/json"],
    "produces":  ["application/json"],
    "parameters": [
        {
            "in":       "body",
            "name":     "body",
            "required": True,
            "schema": {
                "type":       "object",
                "required":   ["image_ids", "prompt"],
                "properties": {
                    "image_ids": {
                        "type":  "array",
                        "items": {"type": "integer"},
                        "example": [101, 102, 103, 104, 105, 106]
                    },
                    "prompt": {
                        "type":        "string",
                        "description": "Transformation prompt (e.g. style edit)"
                    }
                }
            }
        }
    ],
    "responses": {
        "200": {
            "description": "A list of new image IDs and URLs with timing",
            "schema": {
                "type":       "object",
                "properties": {
                    "results": {
                        "type":  "array",
                        "items": {
                            "type":       "object",
                            "properties": {
                                "old_id": {"type": "string"},
                                "new_id": {"type": "string"},
                                "url":    {"type": "string"}
                            }
                        }
                    },
                    "time_ms": {"type": "integer", "example": 1234}
                }
            }
        },
        "400": {"description": "Missing `image_ids` or `prompt`"},
        "500": {"description": "Error during batch image operation"}
    }
}

fetch_image_spec = {
    "tags":      ["images"],
    "consumes":  ["application/json"],
    "produces":  ["application/json"],
    "parameters": [
        {
            "in":       "body",
            "name":     "body",
            "required": True,
            "schema": {
                "type":       "object",
                "required":   ["image_id", "prompt"],
                "properties": {
                    "image_id": {
                        "type":    "integer",
                        "example": 101
                    },
                    "prompt": {
                        "type":    "string",
                        "example": "Apply watercolor style"
                    }
                }
            }
        }
    ],
    "responses": {
        "200": {
            "description": "Single image result",
            "schema": {
                "type":       "object",
                "properties": {
                    "old_id": {"type": "string"},
                    "new_id": {"type": "string"},
                    "url":    {"type": "string"},
                    "time_ms":{"type": "integer"}
                }
            }
        },
        "400": {"description": "Missing `image_id` or `prompt`"},
        "500": {"description": "Error during image fetch or edit"}
    }
}


# flasggermeta.py

start_fetch_spec = {
    "tags":      ["images"],
    "consumes":  ["application/json"],
    "produces":  ["application/json"],
    "parameters": [
        {
            "in":       "body",
            "name":     "body",
            "required": True,
            "schema": {
                "type":       "object",
                "required":   ["image_id", "prompt"],
                "properties": {
                    "image_id": {
                        "type":    "integer",
                        "example": 101
                    },
                    "prompt": {
                        "type":        "string",
                        "description": "Transformation prompt (e.g. style edit)"
                    }
                }
            }
        }
    ],
    "responses": {
        "200": {
            "description": "Returns job_id for polling",
            "schema": {
                "type":       "object",
                "properties": {
                    "job_id": {"type": "string"}
                }
            }
        },
        "400": {"description": "Missing `image_id` or `prompt`"}
    }
}

fetch_status_spec = {
    "tags":     ["images"],
    "produces": ["application/json"],
    "parameters": [
        {
            "in":          "path",
            "name":        "job_id",
            "required":    True,
            "type":        "string",
            "description": "ID returned by /start_fetch"
        }
    ],
    "responses": {
        "200": {
            "description": "Current status or final image result",
            "schema": {
                "oneOf": [
                    {
                        "type": "object",
                        "properties": {
                            "status": {"type": "string", "enum": ["running"]}
                        }
                    },
                    {
                        "type":       "object",
                        "properties": {
                            "status":    {"type": "string", "enum": ["done"]},
                            "old_id":    {"type": "string"},
                            "new_id":    {"type": "string"},
                            "url":       {"type": "string"},
                            "time_ms":   {"type": "integer"}
                        }
                    },
                    {
                        "type":       "object",
                        "properties": {
                            "status":    {"type": "string", "enum": ["error"]},
                            "message":   {"type": "string"},
                            "traceback": {"type": "string"}
                        }
                    }
                ]
            }
        },
        "404": {"description": "Unknown job_id"},
        "500": {"description": "Error during image fetch"}
    }
}






