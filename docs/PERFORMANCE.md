# Performance observations

The developer reported the following approximate frame-rate ranges during earlier manual testing. They are not automated benchmark results.

| Environment | Reported FPS |
| --- | ---: |
| Unity Editor | 140-150 |
| Chrome WebGL | 80-90 |
| Course WebGL target | 30 or higher |

The reported WebGL range exceeds the target for that observation. Hardware configuration, resolution, build revision, test duration and repeat-run data were not recorded, so the numbers do not establish a general guarantee.

## Repeatable verification
1. Open the public build in a fresh browser session.
2. Record the device, browser, resolution and build revision.
3. Measure FPS at the start, moving platforms, water and finish gate for a fixed interval.
4. Record minimum and typical FPS, load time and any visible stutter.
5. Compare the result with the 30 FPS target.
