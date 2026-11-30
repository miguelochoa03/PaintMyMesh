# PaintMyMesh

Locked 2026-11-28. Unity ignores this folder because its name ends with `~`. This is the plan for the tool. Miguel asked to build it on 2026-11-28. The host project uses URP, so the finishes are URP shaders.

Display name: PaintMyMesh. Package id: `com.mmelooch.paintmymesh`. Author: Miguel Melo Ochoa. Version in `package.json`: `1.0.0`. Keep the id lowercase. Do not rename the package id.

This package is separate from ForgeNPC. Do not put PaintMyMesh code in the ForgeNPC package, and do not put NPC behavior in this one.

## Where it lives

| What | Path |
| --- | --- |
| Package | `C:\Users\Anthony\!game-dev\unity\custom_packages\Packages\com.mmelooch.paintmymesh` |
| Host Unity project | `C:\Users\Anthony\!game-dev\unity\custom_packages` |
| Blender steps, written for a person | `C:\Users\Anthony\!projects\UndecidedName\README.md` |

Unity around this work is 6, package `unity` field `6000.0`. Check whether the host project uses URP or HDRP before writing the shader. HDRP's Lit shader already has subsurface scattering. URP does not, so a URP skin finish needs its own lighting in the shader.

## What the tool is

Miguel models characters in Blender and does not want to learn UV unwraps, texture painting, or baking color maps. PaintMyMesh is the Unity side of that shortcut.

He labels faces in Blender with blank materials. A material there is only a name he creates, such as `Skin`, `Eyes`, `Mouth`, or `Cloth`. He imports that one mesh. Unity already brings the names in as material slots. The tool lists those names. Each name gets a finish, and the settings on that finish are how he changes the color and the surface.

He does not paint a picture, and he does not scan a face. The finish is a shader plus sliders. One skin setup can be reused on every character. At normal game distance, those settings are the whole job.

## What he does in Blender

General for any mesh, not only the male body he practiced on.

- Leave the model as one mesh. Select faces and Assign a material name. Do not press `P` to split the mesh.
- Do not unwrap, and do not paint a texture. The tool projects detail onto the mesh, so a UV map is not required. If the model already has UVs, leave them.
- One name per kind of surface. Nose, lips, ears, and scalp stay `Skin`. A new name is for a surface that should look different: the inside of an eye socket, a mouth opening, hair that is already its own shape, clothes, wood, metal.
- Eye sockets get an `Eyes` material. He does not want separate eyeball objects.
- The color in Blender is only a check. Solid shading shows the viewport color, not the Base Color. Material Preview (the white sphere) shows the Base Color.

The practice model, if a test import is needed: `Realistic_White_Male_Low_Poly`, parented to `Armature.001`. Slots already assigned: `Skin` (most faces), `Eyes` (socket faces), `Mouth` (a small set of opening faces). Do not hardcode this mesh. It is one example.

## What to build

An editor window on an imported model. It lists the material slots. Every slot has the same controls. He can add as many colors as he wants on a slot. The other controls are variation size, roughness, metal, a grain and a finer grain, oil, translucency, crease darkening, and edge light and edge roughness. Nothing in that list is reserved for skin, eyes, or mouth.

A name such as `Skin` or `Eyes` only fills a starting point the first time that slot is created. He can add, remove, and retune every control on any name.

Detail is projected, so a UV unwrap is not required. Do not build a separate control set per body part. An image the user supplies, such as freckles, is another control on the slot. They assign the picture and move it with sliders. Do not click the mesh to place it, and do not spawn a loose card in the scene.

## How to build it

Match the bar he set on ForgeNPC. Clean, one type one job, reusable. Runtime code in a Runtime assembly. Editor code in an Editor assembly. The package is the tool. Test models and scenes stay in the host project.

The tool aids him. It does not become a painter, and it does not call an image generator to invent a texture. Substance, ArmorPaint, Marmoset, SimpleBake, and SX Tools already cover baking and hand painting. PaintMyMesh starts after the import.

Do not publish or commit unless Miguel asks.
