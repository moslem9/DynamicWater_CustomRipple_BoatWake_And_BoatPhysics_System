# Dynamic Water, Custom Ripple, Boat Wake and Boat Physics System

A Unity project featuring a custom dynamic water system, procedural wave simulation, interactive ripple effects, and physics-based boat movement.

The project combines Shader Graph, custom HLSL functions, and C# scripts to create an interactive water environment where waves, ripples, buoyancy, and boat wakes work together.

## Demo

A 1:32-minute gameplay demonstration is available:

https://youtu.be/_Vxwkyymu0g


## Features

### Dynamic Water System
- Custom water shader built with Unity Shader Graph.
- Two combined sine waves for procedural water movement.
- Simple noise-based surface variation.
- Adjustable wave speed, frequency, and amplitude.
- Water depth coloring with shallow and deep water effects.
- Refraction and reflection support.
- Intersection foam effects.

### Custom Ripple System
- Custom HLSL implementation for radial ring-shaped ripples.
- Ripple generation through world-space positions.
- Support for multiple simultaneous ripples.
- Independent ripple lifetime, speed, frequency, strength, and decay.
- Ripple data management through `MaterialPropertyBlock`.
- Click-based ripple generation.
- Ripple effects can be triggered by external gameplay systems.

### Water Surface Height Calculation
- C# water height calculation synchronized with the shader's wave behavior.
- Automatic loading of relevant wave and noise parameters from the water material during `Awake`.
- World-space water height queries.
- Combination of sine waves, procedural noise, and ripple displacement.
- Provides water surface information for physics-based interactions.

### Physics-Based Boat System
- Rigidbody-based boat movement.
- Forward and reverse movement.
- Speed-dependent steering.
- Lateral velocity damping to reduce sideways sliding.
- Configurable center of mass.
- Physics-based buoyancy using multiple floating points.
- Spring-based buoyancy force with vertical velocity damping.
- Configurable underwater drag and angular drag.

### Boat Wake System
- Automatic wake generation based on boat movement.
- Distance-based ripple spawning for consistent wake spacing.
- Configurable movement threshold and wake spacing.
- Wake positions adjusted to match the calculated water surface height.
- Integration with the custom ripple manager.

### Camera System
- Free Orbit Camera with mouse-controlled horizontal rotation.
- Chase Camera that follows the boat's heading.
- Smooth camera following and rotation.
- Adjustable camera height, distance, and sensitivity.
- Runtime camera mode switching.

### Input System
- Unity Input System integration.
- Configurable input actions through `BoatInputActions`.
- Separate actions for boat movement, steering, camera look, and camera switching.

## Technical Implementation

The project uses a modular architecture with separate responsibilities for water rendering, ripple management, water height calculation, buoyancy, boat movement, wake generation, and camera control.

| Component | Responsibility |
|---|---|
| `WaterRippleManager` | Manages and triggers ripple effects. |
| `WaterSurfaceHeightProvider` | Calculates water surface height in world space and loads relevant settings from the water material. |
| `WaterBuoyancy` | Applies buoyancy forces to the boat. |
| `BoatControllerScript` | Handles Rigidbody-based boat movement and steering. |
| `BoatWakeController` | Generates ripples behind the moving boat. |
| `BoatCameraManager` | Switches between camera modes. |
| `FreeOrbitBoatCamera` | Controls the free orbit camera. |
| `BoatChaseCamera` | Controls the boat-following camera. |

## Technologies

- Unity 6
- C#
- Unity Shader Graph
- HLSL
- Unity Input System
- Rigidbody Physics
- MaterialPropertyBlock

## Project Setup

1. Clone or download this repository.
2. Open the project using Unity 6.
3. Make sure the Unity Input System package is installed.
4. Ensure `BoatInputActions` is available in a `Resources` folder.
5. Configure the input bindings for boat movement, steering, camera look, and camera switching.
6. Assign the required references in the Inspector, including the water renderer, ripple manager, water height provider, boat Rigidbody, and camera references.
7. Configure the water material and assign it to the water renderer.
8. Run the scene and test the water and boat interactions.

## Architecture Notes

- The main procedural water waves and noise are calculated in the water shader.
- Ripple effects use world-space positions.
- `WaterSurfaceHeightProvider` reads the relevant wave and noise parameters from the assigned water material during `Awake`, keeping its calculations aligned with the material settings.
- The C# water height provider mirrors the relevant shader calculations to support physics interactions.
- Buoyancy uses multiple sampling points to calculate the boat's response to the water surface.
- Boat wakes are generated according to horizontal movement distance rather than fixed time intervals.
- The ripple calculations in the shader and C# are designed to work together for consistent visual and physics behavior.

## Project Goals

This project explores the integration of real-time water rendering and physics-based gameplay systems in Unity, with particular focus on:

- Custom shader development.
- HLSL integration with Shader Graph.
- Procedural wave and ripple simulation.
- Synchronizing visual water deformation with physics calculations.
- Rigidbody-based buoyancy and boat movement.
- Modular and reusable gameplay systems.


## Author

**Moslem Razyani**

Unity Game Developer / Software Engineer
