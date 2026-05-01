## Project Rules

This project is a Flask + Ultralytics YOLOv8 web demo for waste detection and classification. It includes backend inference, a Vietnamese presentation/demo UI, dataset utility scripts, and model artifacts.

### Project Shape

- Backend entrypoint: `app.py`.
- UI files: `templates/index.html`, `static/css/styles.css`, and `static/js/app.js`.
- Dataset utilities: `analyze_yolo_dataset.py`, `merge_yolo_datasets.py`, `remap_garbage_dataset_to_4class.py`, and `resplit_yolo_dataset.py`.
- Demo models live in `models/`; do not modify, rename, replace, or delete `.pt` files unless the user explicitly asks.
- Generated demo media lives in `static/generated/`; do not clean or rewrite it unless the task is specifically about generated output.

### Product Assumptions

- The target classes are `plastic`, `metal`, `paper`, `cardboard`, and `trash`.
- The default demo model is the fine-tuned YOLOv8n checkpoint when available.
- Image and video inference should preserve the existing response shape used by `static/js/app.js`.
- Video counting should keep the current tracking-based behavior so the same object is not counted repeatedly across frames.
- Preserve Vietnamese UI copy and UTF-8 text unless the user asks for copy edits.

### Coding Rules

- Keep changes small and local. Do not refactor the whole app while fixing one route, UI control, or script.
- Match the current simple file layout unless the user asks to reorganize the project.
- Prefer standard Python, Flask, pathlib, OpenCV, Pillow, NumPy, and Ultralytics APIs already used in the repo.
- Avoid adding new dependencies unless they clearly remove more complexity than they add.
- For frontend edits, keep the demo usable on desktop and mobile, and make sure text does not overlap controls or cards.
- Do not hard-code machine-specific absolute paths.

### Verification

- For Python-only edits, run:

```powershell
python -m py_compile app.py analyze_yolo_dataset.py merge_yolo_datasets.py remap_garbage_dataset_to_4class.py resplit_yolo_dataset.py
```

- For Flask/API or UI changes, start the app and verify the page loads:

```powershell
python app.py
```

- For inference behavior changes, test at least one image path with `test.jpg` when practical.
- For video/tracking changes, use a short video and check that the output file is browser-playable.
- If a verification step is skipped because models, datasets, or runtime dependencies are unavailable, say that clearly.

### Scope Control

- Do not start training, resplitting large datasets, or processing long videos unless requested.
- Do not commit new large datasets, generated videos, or model weights by accident.
- Mention unrelated dead code, encoding issues, or generated artifacts instead of silently changing them.
