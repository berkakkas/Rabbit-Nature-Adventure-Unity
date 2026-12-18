# Installation and build

## Local Unity project

1. Clone or download this repository.
2. In Unity Hub, install Unity 6000.0.63f1 with Web Build Support.
3. Add the RabbitRun_Forest folder as an existing project (not the repository root).
4. Allow Unity to import assets and resolve packages.
5. Open the main playable scene used by the active Build Profile. Scene files found in this checkout:

- RabbitRun_Forest/Assets/Generated/Platformer.unity

6. Enter Play mode and follow the controls shown in the game and main README.

## Build and deployment

Open File > Build Profiles, select Web, verify the playable scene is included, and build into a separate output folder. Test the build through an HTTP server before replacing the hosted files in docs. Preserve the documentation and media files in docs.

For the desktop release, select the Windows build profile and archive the executable and its accompanying data files together.
