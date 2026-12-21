# AccessMap native Android port plan

## Scope and approach

Port the existing Windows desktop AccessMap application to a native Android app with the same Turkish-language interface, visual design language, behavior, and data. Use the desktop application and `AccessMap.Core` as the behavioral references. Do not inspect or reuse the generic `accessmap_android` template as a source of product behavior.

Recommended implementation: Kotlin, Jetpack Compose, and MapLibre Native. Adapt the desktop layout to touch, narrow screens, and Android navigation patterns without adding or removing product features. Changes stay within the Android codebase and this plan document.

## Product behavior to preserve

| Area | Desktop behavior to carry over |
|---|---|
| **Login and registration** | Email/password validation, password visibility on login, automatic sign-in after registration, a locally created demo administrator, and confirmed logout. A fresh app launch starts at login. |
| **Campus map and route planning** | All 28 campus locations, Turkish search that selects the first match, map-marker destination selection, and the four existing route modes. The default trip is **Teknoloji Fakültesi → Kütüphane**; the stair-free profile preference changes the default route mode. Keep route clearing, distance, estimated time, stair status, suitability percentage, and warnings. |
| **Obstacle reporting** | Require a map pin, suggest the nearest campus location, and let the user change that location without moving the pin. Keep all eight obstacle types, three urgency levels, the 10–300 character description, and optional JPG/PNG attachment with preview, removal, and a 5 MiB limit. |
| **Notifications and history** | Keep the unread badge, the **Tümü / Okunmadı / Rota / Engel** filters, and individual or bulk mark-as-read. Successful routes appear here as already-read entries. Obstacle status updates remain local in-app notifications. |
| **Profile** | Keep personal details, optional phone, password changes, and the stair-free preference. Ramp and low-slope preferences remain visible and disabled because the campus data does not support them. |
| **Administration** | Keep the role-gated overview, pending reports, status filters, counts, report details, photo viewing, and read-only user list. Approvals can be permanent or last 1, 3, 7, 14, or 30 days. Keep rejection, manual resolution, and expiry behavior. Reports, users, and administrator actions all belong to the same installation. |

### Routing and obstacle rules

All four route modes first avoid road segments within 25 metres of an active approved obstacle. Only **En Kısa Rota** can fall back to a route near an obstacle, with a warning. The three accessible modes also exclude stairs and unpaved segments. Their route preferences affect which path is chosen; the summary still shows actual distance.

Obstacles affect calculations only while active and not expired. Expired obstacles stop affecting new route calculations immediately, and their expiry notifications are generated at app startup. On approval, the obstacle, report status, and notification must remain consistent if persistence fails or an action is submitted twice.

## Implementation plan

1. **Capture the desktop baseline.** Use the WinForms designers, `.resx` artwork, `Tema.cs`, and `harita.html` to inventory each screen and its loading, empty, error, and confirmation states. Capture Windows screenshots during implementation for visual comparison. Use the C# core to generate reference outputs for routing and service behavior.
2. **Port the core and local storage.** Bundle the original campus data unchanged: **1,377 nodes and 1,515 road segments**, plus the 28 destination records. Port Dijkstra, endpoint snapping, route metrics, and obstacle rules to Kotlin and match their outputs against C#. Keep app-private JSON and local photos, with atomic writes and corrupt-file recovery. Serialize updates so related report, obstacle, and notification changes stay consistent.
3. **Rebuild the UI in the original design language.** Reuse the embedded artwork and match the purple `#5A2FC2`, lavender backgrounds, white rounded cards, thin borders, and text-plus-symbol status indicators. On phones, use a drawer for the desktop sidebar and stack the map and form panels. On wide Android screens, retain side-by-side layouts where they fit. Keep the same navigation destinations and actions.
4. **Render the map natively.** Use MapLibre with the same CARTO Voyager basemap and attribution, and verify tile access from Android early. Reproduce the purple route with white casing, dashed building links, dotted red stair sections, A/B pins, obstacle markers, legend, and camera fitting. Preserve the two map interaction modes: selecting a destination on the home map and placing an exact pin on the report map. Routing and overlays must still work when basemap tiles fail.
5. **Verify parity and performance.** Compare all **3,024 ordered start/destination and route-mode combinations** against the desktop core with no active obstacles, then exercise detours, fallback warnings, no-route cases, and expiry with targeted fixtures. Run the full report → administrator decision → route and notification flow on Android. Check compact and wide layouts, text scaling, and TalkBack. Profile release builds on a physical device for startup, map gestures, route latency, and photo memory use; keep routing, file I/O, and image decoding off the UI thread.

## Completion criteria

The port is complete when the desktop reference behaviors above are reproduced without omissions, routing comparisons pass, a full report and review cycle updates routes and notifications correctly, and the release build is usable with a screen reader and responsive on both phone and wide layouts.
