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
