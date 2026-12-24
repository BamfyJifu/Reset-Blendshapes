# Reset All Blendshapes to Zero

A simple Unity Editor utility that resets all blendshape weights to `0` on a selected GameObject and all of its child objects.

<img width="327" height="462" alt="image" src="https://github.com/user-attachments/assets/5fe55a3c-1250-4fe7-8aa7-a8c884f2d894" />



## Features

- **Reset All Blendshapes:** Sets every blendshape weight to `0`.
- **Recursive Search:** Finds all `SkinnedMeshRenderer` components on the selected GameObject and its children.
- **Includes Inactive Objects:** Processes inactive GameObjects as well.
- **Console Feedback:** Reports the total number of blendshapes reset.
- **Editor Menu Integration:** Easily accessible through the Unity GameObject menu.

## Installation

1. Copy `ResetBlendshapes.cs` into an `Editor` folder inside your Unity project.
2. Wait for Unity to compile the script.
3. The utility will automatically appear in the GameObject menu.

## Usage

1. Select a GameObject in the Unity Hierarchy.
2. Navigate to:

   `GameObject → Reset All Blendshapes to Zero`

3. All blendshapes on the selected GameObject and its children will be reset to `0`.

### Example

Before:

| Blendshape | Weight |
|---|---:|
| Blink_L | 100 |
| Blink_R | 50 |
| Mouth_A | 75 |
| Smile | 30 |

After:

| Blendshape | Weight |
|---|---:|
| Blink_L | 0 |
| Blink_R | 0 |
| Mouth_A | 0 |
| Smile | 0 |

## Requirements

- Unity
- Unity Editor (uses `UnityEditor` APIs)
- GameObjects with `SkinnedMeshRenderer` components

## Notes

- Only the selected GameObject and its children are affected.
- Inactive child objects are included.
- All blendshapes are reset, including facial expressions and other mesh deformations.
- The original blendshape data stored in the mesh is not modified.
- Animator parameters and animation clips are not modified.
- Changes are not automatically recorded in Unity's Undo system.
