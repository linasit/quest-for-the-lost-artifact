# Asset Pipeline Tools

`convert_kenney.py` regenerates the runtime models and textures in `Assets/Resources` from the CC0 source library.

```bash
python3 -m pip install -r Tools/requirements.txt
python3 Tools/convert_kenney.py
```

The GitHub CLI must be authenticated and able to read the public `shorepine/kenney` repository. See `Docs/AssetPipeline.md` for the conversion and runtime-loading details.
