# PaintMyMesh

Version 1.0.0. A Unity 6 package for URP (`com.mmelooch.paintmymesh`). Released under the MIT License. Anyone can use it, including in their own games. Copies have to keep the copyright notice.

PaintMyMesh is for programmers who would rather stay in Unity than learn the painting side of Blender. UV mapping, unwrapping, and painting a texture by hand look like a long, fiddly job when all you wanted was a mesh that looks finished. This tool is the shortcut. You name the surfaces once, import the mesh, and do the rest with sliders.

You are not baking a texture, and you are not learning a paint program. You label parts of one mesh, then finish each label in Unity. The same controls are on every part. A name such as Skin or Eyes only fills a starting look the first time that slot appears. After that, every slot is yours to change.

## What you can do

Open **PaintMyMesh → Paint**, select the imported mesh, and work through its material slots.

- Add as many colors as you want. They blend into each other, so a surface can shift softly instead of breaking into hard patches. The shader mixes up to 32.
- Drop in your own pictures, such as freckles, up to 8 on a slot. Move each one with Horizontal, Vertical, Size, Turn, and Opacity. If the mesh has no UVs, Side picks Front, Side, or Top. Pictures with a transparent background work best.
- Shape the surface with Roughness, Metal, Grain, Fine grain, Oil, Translucency, Creases, Edge light, and Edge rough. Variation size, Grain size, and Fine grain size set how large those patterns are.
- **Save mesh** stores the whole mesh in one go: every slot, every color, every picture, and every slider. Pick that saved mesh later to load it back.
- **Paint mesh** puts the finish on the model. After the first paint, slider changes show up as you edit.
- **Clear** wipes the colors and pictures and puts the effect sliders back to a blank start.

No unwrap is required. Detail is projected onto the mesh. If the model already has UVs, pictures follow those instead.

# Preparing a mesh

You are not painting a texture. You are labeling parts of a model so each part can get its own color later.

A material is just a name you create, like `Skin`, `Eyes`, or `Cloth`. You do not download one. The color you set in Blender is only a check so you can see the label. The real look is applied after the model is imported.

Leave the model as one mesh. Different parts stay on that same mesh and get different names. You do not need a UV map for this.

## Preparing the mesh in Blender

Do this once for each kind of surface. A character might need `Skin`, `Eyes`, `Mouth`, and `Cloth`. A prop might need `Wood` and `Metal`. Anything that should look the same can share one name. Nose, lips, ears, and scalp stay on `Skin`. Give a new name only when the surface is actually different, such as the inside of an eye socket, a mouth opening, hair that is its own shape, or clothes.

1. Click the mesh in the Outliner. If a rig is in the way, open the overlays menu at the top right of the 3D view (two overlapping circles) and uncheck **Bones**.
2. Press **Tab** to enter Edit Mode. Press **3** so you are selecting faces.
3. Turn the view until you can see the area. Middle mouse orbits, scroll zooms. Press **Numpad 1** for a straight front view.
4. Press **C** and paint over the faces that should share a name. Scroll changes the brush size. Right-click when you are done. Paint only that area.
5. On the right, open the red checkered circle (**Material Properties**).
6. If this is the first name, click **New** and type the name. If the mesh already has a material, click **+**, then **New**, and type the name.
7. Make sure that name is highlighted, and the faces are still selected. Click **Assign**.
8. Press **Alt+A** to clear the selection before you paint the next area. Repeat from step 4 for each new name.
9. Press **Tab** to leave Edit Mode. Turn **Bones** back on if you turned them off.

`Assign` is the step that sticks the name onto the faces you selected. Faces you did not select keep the name they already had.

## Check that it worked

Set the new material's **Base Color** to something obvious, such as black for the eyes.

If the area stays gray, the view is in **Solid** mode. Solid mode does not show Base Color. At the top right of the 3D view, click the white sphere (**Material Preview**). The four buttons there are Wireframe, Solid, Material Preview, and Rendered.

To see the color while staying in Solid mode, open the material, find **Viewport Display**, and set that color too.

## Leave these alone

- Do not press **P**. That cuts the selection into a separate object.
- Do not unwrap the mesh or paint a picture onto it.
- Do not make a new material for every small feature. One name per kind of surface is enough.
