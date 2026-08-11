from pathlib import Path
from shutil import copy2

from PIL import Image


ROOT = Path(__file__).resolve().parents[1]
ICON_DIR = ROOT / "UIAtlases" / "ItemIconAtlas"
UI_ICON_DIR = ROOT / "UIAtlases" / "UIAtlas"
NAMES = (
    "fp_profession_miner",
    "fp_profession_lumberjack",
    "fp_profession_gunslinger",
    "fp_profession_smg",
    "fp_profession_rifleman",
    "fp_profession_sharpshooter",
    "fp_profession_hunter",
    "fp_profession_crossbow",
    "fp_profession_shotgunner",
    "fp_profession_assassin",
    "fp_profession_brawler",
    "fp_profession_crusher",
    "fp_profession_clubs",
    "fp_profession_spearman",
    "fp_profession_baton",
    "fp_profession_looter",
    "fp_profession_light_armor",
    "fp_profession_medium_armor",
    "fp_profession_heavy_armor",
    "fp_profession_cook",
    "fp_profession_farmer",
    "fp_profession_locksmith",
    "fp_profession_demolition",
    "fp_profession_engineer",
    "fp_profession_mechanic",
    "fp_profession_medic",
    "fp_profession_builder",
    "fp_profession_survivor",
    "fp_profession_infiltrator",
    "fp_profession_merchant",
)


for name in NAMES:
    path = ICON_DIR / f"{name}.png"
    with Image.open(path).convert("RGBA") as source:
        bounds = source.getchannel("A").getbbox()
        if bounds is None:
            raise RuntimeError(f"{path.name} has no visible pixels")

        subject = source.crop(bounds)
        max_subject = 144
        scale = min(max_subject / subject.width, max_subject / subject.height)
        size = (
            max(1, round(subject.width * scale)),
            max(1, round(subject.height * scale)),
        )
        subject = subject.resize(size, Image.Resampling.LANCZOS)

        canvas = Image.new("RGBA", (160, 160), (0, 0, 0, 0))
        offset = ((160 - size[0]) // 2, (160 - size[1]) // 2)
        canvas.alpha_composite(subject, offset)
        canvas.save(path, optimize=True)

    UI_ICON_DIR.mkdir(parents=True, exist_ok=True)
    copy2(path, UI_ICON_DIR / path.name)
    print(f"Normalized {path.name}")
