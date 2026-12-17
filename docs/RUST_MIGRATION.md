# Native Rust migration — OpenBS 1.7.0 foundation

Decision: preserve the C# / Godot player as a compatibility reference and continue desktop testing. Build an independent Rust engine incrementally in rust/, not a Godot extension. The Rust workspace has its own version 0.1.0; root VERSION stays 1.6.2-alpha so desktop and mobile artifact naming remains accurate. No automatic builds.

| Phase | Acceptance gate |
| --- | --- |
| 1.7.0 foundation | Rust workspace, bounded package header/metadata inspection, Windows/Linux compile and synthetic tests |
| 1.8.0 package parity | zlib virtual reads, bounded chunk cache, complete import/export and payload parity with C# on local retail data |
| 1.9.0 resource layer | bulk texture, mesh, audio and config parsing; memory budgets and parity fixtures |
| 1.10.0 world runtime | map loading, BSP, entity lifecycle, save schema compatibility |
| 1.11.0 physics and animation | collision and pose parity; evaluate Rapier or alternatives before adoption |
| 1.12.0 rendering | independent GPU renderer; evaluate wgpu for D3D12/Vulkan/Metal with measured backend capabilities |
| 1.13.0 gameplay | scripts, NPC, UI, audio and campaign checkpoints |
| 2.0.0 experimental | native desktop player only after actual campaign and performance validation |
| Later | Android/iOS builds after stable desktop core |

All library choices beyond the standard library are proposals, not installed dependencies. Keep assets outside Git, preserve GPL and upstream attribution. Do not equate synthetic checks with campaign completion. Native Rust does not guarantee speed; measure frame time, RAM, VRAM and loading against the C# baseline with equivalent settings. Avoid a full rewrite cutover until the native engine reproduces the relevant behavior.
