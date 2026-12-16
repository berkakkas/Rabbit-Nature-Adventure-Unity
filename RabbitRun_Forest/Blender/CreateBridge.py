# Run in Blender 4.x: Scripting > Open > Run Script. Save the original source.
import bpy
from pathlib import Path
root = Path(bpy.context.space_data.text.filepath if bpy.context.space_data and bpy.context.space_data.type == "TEXT_EDITOR" else __file__).resolve().parent.parent
bpy.ops.object.select_all(action='SELECT')
bpy.ops.object.delete(use_global=False)
bpy.ops.wm.obj_import(filepath=str(root/'Assets/Models/ForestBridge.obj'), forward_axis='NEGATIVE_Z', up_axis='Y')
for obj in bpy.context.selected_objects:
    if obj.type == 'MESH':
        obj.name = 'ForestBridge'
        bpy.context.view_layer.objects.active = obj
        bpy.ops.object.mode_set(mode='EDIT')
        bpy.ops.mesh.select_all(action='SELECT')
        bpy.ops.mesh.normals_make_consistent(inside=False)
        bpy.ops.uv.smart_project(island_margin=0.03)
        bpy.ops.object.mode_set(mode='OBJECT')
        mat = bpy.data.materials.new('Timber')
        mat.diffuse_color = (0.32,0.15,0.06,1)
        obj.data.materials.append(mat)
bpy.ops.wm.save_as_mainfile(filepath=str(root/'Blender/ForestBridge.blend'))
bpy.ops.wm.obj_export(filepath=str(root/'Assets/Models/ForestBridge.obj'), export_selected_objects=True, forward_axis='NEGATIVE_Z', up_axis='Y', export_materials=False)
