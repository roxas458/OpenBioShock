# Model import design (not implemented)

Proposed initial scope: original user-authored glTF 2.0 static meshes, explicit map/material binding, coordinate and unit conversion, vertex/index and file size limits, relative resource containment, collision opt-in and original fallback. No native model replacement, skeletal animation import or editor is implemented. A future importer must validate buffers, attributes, transforms, material semantics and resource lifetime on actual retail maps before enabling model overrides. Keep the original data read-only.
